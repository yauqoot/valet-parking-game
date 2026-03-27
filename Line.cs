//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: Line
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This class holds the line information and sets each customer to a car. it also ensures that the next customer is always taken first

using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using GameUtility;
using Helper;

namespace FinalProject
{
    class Line
    {
        //define a random number generator
        private Random rng = new Random();

        //int to hold the index number
        private int index;

        //list to hold all used index numbers for the colors
        private List<int> usedColors = new List<int>();

        //lists to hold the customers and the customers once they have parked the car
        private List<Person> customers;
        private List<Person> finishedCustomers;

        //arrays that hold customer information car color and name
        private Color[] colors = new Color[] { Color.Red, Color.DeepSkyBlue, Color.DarkOliveGreen, Color.Yellow, Color.Gray, Color.White, Color.Purple, Color.Orange, Color.Pink, Color.Brown };
        private string[] names = new string[] {"Ethan", "Jack", "Mia", "Ryan", "Lily", "Alex", "Zara", "Luke", "Nina", "Owen", "Mason", "Ivy", "Ava", "Ella", "Liam" };
        private List<int> faceIndex = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

        /// <summary>
        /// constructer resets the customers lists
        /// </summary>
        public Line()
        {
            //reset both lists
            customers = new List<Person>();
            finishedCustomers = new List<Person>();
        }

        /// <summary>
        /// sets up the customers with names and car types and colors
        /// </summary>
        /// <param name="dayNum"></param>
        /// <param name="peopleNum"></param>
        public void SetUpCustomers(int dayNum, int peopleNum)
        {
            //clear the customers
            customers.Clear();
                        
            //for all vip customers
            for (int i = 0; i < dayNum; i++)
            {
                //add a new customer
                customers.Add(null);

                //randomize a color index
                index = rng.Next(0, 10);

                //check if the color has been used 
                while (usedColors.Contains(index))
                {
                    //rerandomize the color index
                    index = rng.Next(0, 10);
                }

                //add the color index to the used colors list
                usedColors.Add(index);
                
                //define the customer
                customers[i] = new VIP(names[i], new Convertible(colors[index]), i);
            }

            //clear the used colors list
            usedColors.Clear();

            //for all van customers
            for (int i = dayNum; i < dayNum * 2; i++)
            {
                //add a new customer
                customers.Add(null);

                //randomize a color index
                index = rng.Next(0, 10);

                //check if the color has been used 
                while (usedColors.Contains(index))
                {
                    //rerandomize the color index
                    index = rng.Next(0, 10);
                }

                //add the color index to the used colors list
                usedColors.Add(index);

                //define the customer
                customers[i] = new Person(names[i], new Van(colors[index]), i);
            }

            //clear the used colors list
            usedColors.Clear();

            //for all other customers 
            for (int i = dayNum * 2; i < peopleNum; i++)
            {
                //add a new customer
                customers.Add(null);

                //randomize a color index
                index = rng.Next(0, 10);

                //check if the color has been used 
                while (usedColors.Contains(index))
                {
                    //rerandomize the color index
                    index = rng.Next(0, 10);
                }

                //add the color index to the used colors list
                usedColors.Add(index);

                //define the customer
                customers[i] = new Person(names[i], new Car(colors[index]), i);
            }
        }

        /// <summary>
        /// dequeues a customer from the line
        /// </summary>
        /// <returns></returns>
        public Person DequeueNextCustomer(int gameState)
        {
            //if there are no customers 
            if (customers.Count == 0)
            {
                //return nothing
                return null;
            }

            //create a new person and set to the next customer
            Person nextCustomer = customers[0]; 

            //remove the next customer
            customers.RemoveAt(0);
        
            if (gameState == 2)
            {
                //add the removed customer to the finished customer list
                finishedCustomers.Add(nextCustomer);
            }
            

            //return the next customer
            return nextCustomer;
        }

        /// <summary>
        /// checks to see who the next customer is 
        /// </summary>
        /// <returns></returns>
        public Person PeekNextCustomer()
        {
            //if there are no customers
            if (customers.Count == 0)
            {
                //return nothing
                return null;
            }
            
            //return the next customer
            return customers[0];
        }

        /// <summary>
        /// checks if the next customer is correct when given a person
        /// </summary>
        /// <param name="selectedCustomer"></param>
        /// <returns></returns>
        public bool CorrectNextCustomer(Person selectedCustomer)
        {
            //return the value of whether the next customer is the selected customer
            return PeekNextCustomer() == selectedCustomer;
        }

        /// <summary>
        /// gets a list of all the customers
        /// </summary>
        /// <returns></returns>
        public List<Person> GetAllCustomers()
        {
            //return a copy of the customers list 
            return new List<Person>(customers);
        }

        /// <summary>
        /// sets all finished customers back to the regular customers list
        /// </summary>
        public void SetCustomersToFinished(int dayNum)
        {
            //set customers to the finished customers list
            customers = finishedCustomers;

            //define a random number generator
            Random rng = new Random();

            //for all customers
            for (int i = customers.Count - 1; i > dayNum - 1; i--)
            {
                //get a random temperary index j 
                int j = rng.Next(dayNum, customers.Count);

                //Swap customers[i] with customers[j]
                Person temp = customers[i];
                int index = faceIndex[i];
                customers[i] = customers[j];
                faceIndex[i] = faceIndex[j];
                customers[i].ChangeFaceIndex(faceIndex[j]);
                customers[j] = temp;
                faceIndex[j] = index;
                customers[j].ChangeFaceIndex(index);
            }
        }

        /// <summary>
        /// returns a list of all the customers names 
        /// </summary>
        /// <returns></returns>
        public List<string> ListOfNames()
        {
            //make a new list of names
            List<string> names = new List<string>();

            //for each customer
            for (int i = 0; i < customers.Count; i++)
            {
                //add the name to the list
                names.Add(customers[i].GetName());
            }

            //return the list of names
            return names;
        }

        /// <summary>
        /// returns the amount of customers left
        /// </summary>
        /// <returns></returns>
        public int NumOfCustomers()
        {
            //return the count of the customers in the list
            return customers.Count();
        }

        /// <summary>
        /// checks if there are any VIp customers left
        /// </summary>
        /// <returns></returns>
        public bool VIPCustomersLeft()
        {
            if (customers.Count() > 0)
            {
                //if the next customer is a vip
                if (customers[0] is VIP)
                {
                    //return true
                    return true;
                }

            }

            //otherwise return false
            return false;
        }

        /// <summary>
        /// gets the list of face indexs
        /// </summary>
        /// <returns></returns>
        public List<int> GetFaceIndex()
        {
            //returns the face index list
            return faceIndex;
        }

        /// <summary>
        /// gets the person at a given index
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Person GetPersonAtIndex(int index)
        {
            //returns the person at the given index
            return customers[index];
        }
    }
}

  