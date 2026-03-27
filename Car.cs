//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: Car
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This class holds the cars information and returns the car type and color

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
    class Car
    {
        //stores the color of the car
        protected string colorTxt;
        protected Color color;

        /// <summary>
        /// constructor to create a new car with the color
        /// </summary>
        /// <param name="color"></param>
        public Car(Color color)
        {
            //set the color variables to the input
            this.color = color;
        }

        /// <summary>
        /// gets the car type
        /// </summary>
        /// <returns></returns>
        public virtual string GetCarType()
        {
            //return sedan unless overridden
            return "sedan";
        }

        /// <summary>
        /// gets the car color
        /// </summary>
        /// <returns></returns>
        public Color GetCarColor()
        {
            //return the color
            return color;
        }
    }
}
