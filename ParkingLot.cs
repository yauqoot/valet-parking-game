//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: ParkingLot
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This class holds all the parking lot information including parked cars and checks to see if a car is parked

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
    class ParkingLot
    {
        //lists holding the different types of parked cars
        private List<Car> parkedCars;

        //rectangles for the regular parking spaces and their surrounding four sides
        private Rectangle[] parkingSpots = new Rectangle[9];
        private Rectangle[,] surroundingParkingSpots = new Rectangle[9, 4];

        //rectangles for the VIP parking spaces and their surrounding four sides
        private Rectangle[] VIPparkingSpots = new Rectangle[3];
        private Rectangle[,] vipSurroundingParkingSpots = new Rectangle[3, 4];

        //rectangles for the van parking spaces and their surrounding four sides
        private Rectangle[] vanParkingSpots = new Rectangle[3];
        private Rectangle[,] vanSurroundingParkingSpots = new Rectangle[3, 4];

        //bool to check for collision
        private bool collision = false;

        //vector2 for the pushback
        private Vector2 pushBack = Vector2.Zero;

        //float holding the angle of the parking spaces
        private float parkingSpotAngle = 0f;

        /// <summary>
        /// constructor to create a parking lot making 9 regular spaces and 3 vip and 3 van
        /// </summary>
        public ParkingLot()
        {
            //reset the lists of parked cars
            parkedCars = new List<Car>();

            //sets all parking spot rectangles to their spots
            parkingSpots[0] = new Rectangle(230, 0, 60, 115);
            parkingSpots[1] = new Rectangle(295, 0, 55, 115);
            parkingSpots[2] = new Rectangle(355, 0, 60, 115);
            parkingSpots[3] = new Rectangle(420, 0, 60, 115);
            parkingSpots[4] = new Rectangle(488, 0, 57, 115);
            parkingSpots[5] = new Rectangle(550, 0, 57, 115);
            parkingSpots[6] = new Rectangle(613, 0, 60, 115);
            parkingSpots[7] = new Rectangle(678, 0, 67, 115);
            parkingSpots[8] = new Rectangle(740, 0, 60, 115);

            //sets all surrounding parking spaces to the correct values
            surroundingParkingSpots[0, 0] = new Rectangle(220, 0, 10, 115);
            surroundingParkingSpots[0, 1] = new Rectangle(230, 115, 60, 10);
            surroundingParkingSpots[0, 2] = new Rectangle(290, 0, 10, 115);
            surroundingParkingSpots[0, 3] = new Rectangle(230, -10, 60, 10);

            surroundingParkingSpots[1, 0] = new Rectangle(285, 0, 10, 115);
            surroundingParkingSpots[1, 1] = new Rectangle(295, 115, 60, 10);
            surroundingParkingSpots[1, 2] = new Rectangle(355, 0, 10, 115);
            surroundingParkingSpots[1, 3] = new Rectangle(295, -10, 60, 10);

            surroundingParkingSpots[2, 0] = new Rectangle(345, 0, 10, 115);
            surroundingParkingSpots[2, 1] = new Rectangle(355, 115, 60, 10);
            surroundingParkingSpots[2, 2] = new Rectangle(418, 0, 10, 115);
            surroundingParkingSpots[2, 3] = new Rectangle(355, -10, 60, 10);

            surroundingParkingSpots[3, 0] = new Rectangle(410, 0, 10, 115);
            surroundingParkingSpots[3, 1] = new Rectangle(420, 115, 60, 10);
            surroundingParkingSpots[3, 2] = new Rectangle(485, 0, 10, 115);
            surroundingParkingSpots[3, 3] = new Rectangle(420, -10, 60, 10);

            surroundingParkingSpots[4, 0] = new Rectangle(475, 0, 10, 115);
            surroundingParkingSpots[4, 1] = new Rectangle(485, 115, 60, 10);
            surroundingParkingSpots[4, 2] = new Rectangle(545, 0, 10, 115);
            surroundingParkingSpots[4, 3] = new Rectangle(485, -10, 60, 10);

            surroundingParkingSpots[5, 0] = new Rectangle(540, 0, 10, 115);
            surroundingParkingSpots[5, 1] = new Rectangle(550, 115, 60, 10);
            surroundingParkingSpots[5, 2] = new Rectangle(610, 0, 10, 115);
            surroundingParkingSpots[5, 3] = new Rectangle(550, -10, 60, 10);

            surroundingParkingSpots[6, 0] = new Rectangle(600, 0, 10, 115);
            surroundingParkingSpots[6, 1] = new Rectangle(610, 115, 60, 10);
            surroundingParkingSpots[6, 2] = new Rectangle(675, 0, 10, 115);
            surroundingParkingSpots[6, 3] = new Rectangle(610, -10, 60, 10);

            surroundingParkingSpots[7, 0] = new Rectangle(665, 0, 10, 115);
            surroundingParkingSpots[7, 1] = new Rectangle(675, 115, 60, 10);
            surroundingParkingSpots[7, 2] = new Rectangle(735, 0, 10, 115);
            surroundingParkingSpots[7, 3] = new Rectangle(675, -10, 60, 10);

            surroundingParkingSpots[8, 0] = new Rectangle(730, 0, 10, 115);
            surroundingParkingSpots[8, 1] = new Rectangle(740, 115, 60, 10);
            surroundingParkingSpots[8, 2] = new Rectangle(800, 0, 10, 115);
            surroundingParkingSpots[8, 3] = new Rectangle(740, -10, 60, 10);

            //sets all vip parking spots to their position
            VIPparkingSpots[0] = new Rectangle(230, 340, 80, 140);
            VIPparkingSpots[1] = new Rectangle(315, 340, 85, 140);
            VIPparkingSpots[2] = new Rectangle(403, 340, 77, 140);

            //sets all surrounding parking spots to each vip parking spot
            vipSurroundingParkingSpots[0, 0] = new Rectangle(220, 340, 10, 140);
            vipSurroundingParkingSpots[0, 1] = new Rectangle(230, 480, 80, 10);
            vipSurroundingParkingSpots[0, 2] = new Rectangle(310, 340, 10, 140);
            vipSurroundingParkingSpots[0, 3] = new Rectangle(230, 330, 80, 10);

            vipSurroundingParkingSpots[1, 0] = new Rectangle(305, 340, 10, 140);
            vipSurroundingParkingSpots[1, 1] = new Rectangle(315, 480, 80, 10);
            vipSurroundingParkingSpots[1, 2] = new Rectangle(400, 340, 10, 140);
            vipSurroundingParkingSpots[1, 3] = new Rectangle(315, 330, 80, 10);

            vipSurroundingParkingSpots[2, 0] = new Rectangle(390, 340, 10, 140);
            vipSurroundingParkingSpots[2, 1] = new Rectangle(400, 480, 80, 10);
            vipSurroundingParkingSpots[2, 2] = new Rectangle(480, 340, 10, 140);
            vipSurroundingParkingSpots[2, 3] = new Rectangle(400, 330, 80, 10);
                        
            //sets all van parking spots
            vanParkingSpots[0] = new Rectangle(486, 290, 93, 190);
            vanParkingSpots[1] = new Rectangle(585, 290, 100, 190);
            vanParkingSpots[2] = new Rectangle(693, 290, 107, 190);

            //sets all surrounding parking spots for each van parking spot
            vanSurroundingParkingSpots[0, 0] = new Rectangle(480, 300, 5, 180);
            vanSurroundingParkingSpots[0, 1] = new Rectangle(485, 480, 95, 10);
            vanSurroundingParkingSpots[0, 2] = new Rectangle(580, 300, 10, 180);
            vanSurroundingParkingSpots[0, 3] = new Rectangle(485, 290, 95, 10);

            vanSurroundingParkingSpots[1, 0] = new Rectangle(575, 300, 10, 180);
            vanSurroundingParkingSpots[1, 1] = new Rectangle(580, 480, 95, 10);
            vanSurroundingParkingSpots[1, 2] = new Rectangle(690, 300, 10, 180);
            vanSurroundingParkingSpots[1, 3] = new Rectangle(580, 290, 95, 10);

            vanSurroundingParkingSpots[2, 0] = new Rectangle(680, 300, 10, 180);
            vanSurroundingParkingSpots[2, 1] = new Rectangle(690, 480, 95, 10);
            vanSurroundingParkingSpots[2, 2] = new Rectangle(800, 300, 10, 180);
            vanSurroundingParkingSpots[2, 3] = new Rectangle(690, 290, 95, 10);
        }

        /// <summary>
        /// parks a car 
        /// </summary>
        /// <param name="car"></param>
        public void ParkCar(Car car)
        { 
            //add the car to the parked cars list
            parkedCars.Add(car);
        }

        /// <summary>
        /// resets the parked cars
        /// </summary>
        public void RemoveParkedCars()
        {
            //clear the parked cars list
            parkedCars.Clear();
        }

        /// <summary>
        /// returns a copy of the parked cars list
        /// </summary>
        /// <returns></returns>
        public List<Car> GetParkedCars()
        {
            //return a copy of the parked cars list
            return new List<Car>(parkedCars); 
        }

        /// <summary>
        /// checks if the car given is parked or not
        /// </summary>
        /// <param name="car"></param>
        /// <param name="carRec"></param>
        /// <param name="carOffsetRec"></param>
        /// <param name="carAngle"></param>
        /// <returns></returns>
        public bool CheckIfParked(Car car, Rectangle carRec, Rectangle carOffsetRec, float carAngle)
        {
            //depending on the car type
            if (car is Convertible)
            {
                //for all vip parking spots
                for (int i = 0; i < VIPparkingSpots.Count(); i++)
                {
                    //set the collisions to false
                    bool curCollision = false;
                    collision = false;

                    //Detect collision between the car and the wall and retrieve the vector to push the car back by to avoid collision
                    pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, VIPparkingSpots[i], carAngle, parkingSpotAngle);

                    //Set the collision variable to false if the pushBack is (0,0), true otherwise
                    curCollision = SetCollisionState(pushBack);
                    collision |= curCollision;

                    //Only check the surrounding if there was a collision
                    if (curCollision)
                    {
                        //set a bool array for surrounding spots
                        bool[] output = new bool[4];

                        //for all surrounding sides
                        for (int j = 0; j < 4; j++)
                        {
                            //set the collision to false
                            bool collisionSurrounding = false;

                            //check for collision 
                            pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, vipSurroundingParkingSpots[i, j], carAngle, parkingSpotAngle);
                            
                            //set the collision bool to the collision state
                            collisionSurrounding = SetCollisionState(pushBack);

                            //set the output for that side to the collision state
                            output[j] = collisionSurrounding;
                        }

                        //if all collisions are false
                        if (!output[0] && !output[1] && !output[2] && !output[3])
                        {
                            //park the car
                            ParkCar(car);

                            //return true
                            return true;                   
                        }
                    }
                }
            }
            //if the car is a van
            else if (car is Van)
            {
                //for all van parking spots
                for (int i = 0; i < vanParkingSpots.Count(); i++)
                {
                    //set the collisions to false
                    bool curCollision = false;
                    collision = false;

                    //Detect collision between the car and the wall and retrieve the vector to push the car back by to avoid collision
                    pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, vanParkingSpots[i], carAngle, parkingSpotAngle);

                    //Set the collision variable to false if the pushBack is (0,0), true otherwise
                    curCollision = SetCollisionState(pushBack);
                    collision |= curCollision;

                    //Only check the surrounding if there was a collision
                    if (curCollision)
                    {
                        //for all surrounding sides
                        bool[] output = new bool[4];

                        for (int j = 0; j < 4; j++)
                        {
                            //set the collision to false
                            bool collisionSurrounding = false;

                            //check for collision 
                            pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, vanSurroundingParkingSpots[i, j], carAngle, parkingSpotAngle);

                            //set the collision bool to the collision state
                            collisionSurrounding = SetCollisionState(pushBack);

                            //set the output for that side to the collision state
                            output[j] = collisionSurrounding;
                        }

                        //if all collisions are false
                        if (!output[0] && !output[1] && !output[2] && !output[3])
                        {
                            //park the car
                            ParkCar(car);

                            //return true
                            return true;
                        }
                    }
                }
            }
            
            else 
            {
                //for all regular parking spots
                for (int i = 0; i < parkingSpots.Count(); i++)
                {
                    //set the collisions to false
                    bool curCollision = false;
                    collision = false;

                    //Detect collision between the car and the wall and retrieve the vector to push the car back by to avoid collision
                    pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, parkingSpots[i], carAngle, parkingSpotAngle);

                    //Set the collision variable to false if the pushBack is (0,0), true otherwise
                    curCollision = SetCollisionState(pushBack);
                    collision |= curCollision;

                    //Only check the surrounding if there was a collision
                    if (curCollision)
                    {
                        //for all surrounding sides
                        bool[] output = new bool[4];

                        for (int j = 0; j < 4; j++)
                        {
                            //set the collision to false
                            bool collisionSurrounding = false;

                            //check for collision 
                            pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, surroundingParkingSpots[i, j], carAngle, parkingSpotAngle);
                            
                            //set the collision bool to the collision state
                            collisionSurrounding = SetCollisionState(pushBack);

                            //set the output for that side to the collision state
                            output[j] = collisionSurrounding;
                        }

                        //if all collisions are false
                        if (!output[0] && !output[1] && !output[2] && !output[3])
                        {
                            //park the car
                            ParkCar(car);

                            //return true
                            return true;
                        }
                    }
                }
            }
            
            //otherwise return false
            return false;
        }

        /// <summary>
        /// checks if there is a collision by seeing the pushback value
        /// </summary>
        /// <param name="pushBack"></param>
        /// <returns></returns>
        private bool SetCollisionState(Vector2 pushBack)
        {
            //Return false if the pushBack is (0,0), true otherwise
            return pushBack.X != 0 || pushBack.Y != 0;
        }
    }
}
