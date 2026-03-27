//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: Van
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This is inherited from the car class and returns van as the car type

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
    class Van : Car 
    {
        /// <summary>
        /// constructor to create a van
        /// </summary>
        /// <param name="color"></param>
        public Van(Color color) : base(color)
        {

        }

        /// <summary>
        /// returns van as the car type
        /// </summary>
        /// <returns></returns>
        public override string GetCarType()
        {
            return "van";
        }
    }
}
