//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: Person
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This class holds the persons details such as their name and car

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using GameUtility;
using Helper;

namespace FinalProject
{
    class Person
    {
        //string to hold the persons name
        private string name;

        //car that belongs to person
        private Car car;

        //face index that belongs to person
        private int faceIndex;
        
        /// <summary>
        /// constructor to add a new person using a name and car
        /// </summary>
        /// <param name="name"></param>
        /// <param name="car"></param>
        public Person(string name, Car car, int faceIndex)
        {
            //set the name and car to the input
            this.name = name;
            this.car = car;
            this.faceIndex = faceIndex;
        }

        /// <summary>
        /// gets the customers name
        /// </summary>
        /// <returns></returns>
        public string GetName()
        {
            //return the customers name
            return name;
        }

        /// <summary>
        /// gets the customers car
        /// </summary>
        /// <returns></returns>
        public Car GetCar()
        {
            //return customers car
            return car;
        }

        /// <summary>
        /// provides the face index of the person
        /// </summary>
        /// <returns></returns>
        public int GetFaceIndex()
        {
            //return the face index
            return faceIndex;
        }

        /// <summary>
        /// change the face index of the person
        /// </summary>
        /// <param name="faceIndex"></param>
        public void ChangeFaceIndex(int faceIndex)
        {
            //set the face index to the input
            this.faceIndex = faceIndex;
        }
    }
}
