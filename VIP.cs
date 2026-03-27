//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: VIP
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This is inherited from the person class 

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
    class VIP : Person
    {
        /// <summary>
        /// constructor to make a vip person
        /// </summary>
        /// <param name="name"></param>
        /// <param name="car"></param>
        public VIP(string name, Car car, int faceIndex): base(name, car, faceIndex)
        {

        }
    }
}
