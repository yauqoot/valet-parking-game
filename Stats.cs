//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: Stats
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This class holds the statistics and finds the top ten scores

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
using System.IO;
using Helper;

namespace FinalProject
{
    class Stats
    {
        //list to hold all scores
        private List<int> allScores = new List<int>();

        //sstate the streamwriter
        private static StreamWriter statsFile;
       
        //bool to check if the file has been read
        private bool fileRead = false;

        //int to hold the number of scores
        private int scoreAmt = 0;

        /// <summary>
        /// constructor that reads the file and adds all scores to the stats list
        /// </summary>
        public Stats()
        {
            //check if the file has been read yet
            if (!fileRead)
            {
                //if not, try the following
                try
                {
                    //open stats file
                    using (StreamReader statsFileReader = File.OpenText("Stats.txt"))
                    {
                        while (!statsFileReader.EndOfStream)
                        {
                            //add a new index to all scores list
                            allScores.Add(0);

                            //set new index to the file data
                            allScores[scoreAmt] = Convert.ToInt32(statsFileReader.ReadLine());

                            //increase the score amount to get the next line of data when loops
                            scoreAmt++;

                            //sort the scores from low to high
                            allScores.Sort();
                        }
                    }
                }
                //check for file not found exception
                catch (FileNotFoundException fnf)
                {
                    //create new file
                    statsFile = File.CreateText("Stats.txt");

                    //close the file
                    statsFile.Close();

                    //clear the all scores data from any previous games
                    allScores.Clear();
                }

                //set file read to true
                fileRead = true;
            }
        }

        /// <summary>
        /// add a score to the list and to the file
        /// </summary>
        /// <param name="score"></param>
        public void AddScore(int score)
        {
            //add the score to the list
            allScores.Add(score);

            //add to the score amount
            scoreAmt++;

            //write the new stats into the file 
            statsFile = File.CreateText("Stats.txt");

            //for all scores
            for (int i = 0; i < allScores.Count; i++)
            {
                //write the score in the file 
                statsFile.WriteLine(allScores[i]);
            }

            //close the file
            statsFile.Close();
        }

        /// <summary>
        /// retrieves the top ten scores
        /// </summary>
        /// <returns>string</returns>
        public string TopTenScores()
        {
            //define the top ten string
            string topTen = "";

            //for the top ten scores
            for (int i = 0; i < Math.Min(scoreAmt, 10); i ++)
            {
                //add the score to the string
                topTen += (i + 1) + ") " + allScores[i] + "\n";
            }

            //if there are no scores
            if (allScores.Count == 0)
            {
                //send an alternate message
                topTen = "Complete the game to get your score here!";
            }

            //return the string
            return topTen;
        }
    }
}
