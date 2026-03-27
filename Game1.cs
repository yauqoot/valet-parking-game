//Author: Yauqoot Masaud
// File Name: FinalProject
// Project Name: FinalProject
// Creation Date: May 5, 2024
// Modified Date: June 10, 2024
// Description: This game goes along three days of working as a valet driver. select the next customers in line and park their cars.
// then return the cars back to them the next day. make sure to remember which car belongs to who
// - 2D arrays and Lists - I have 2D arrays in the parking lot class for each parking spot and the corresponding surrounding parking spots.
//                          Lists are also throughout to hold parked car information
// - File I/O - file io is used to store all scores (the time used to complete the game)
// - OOP - many classes are implemented such as a parking lot class to keep track of the parking and car classes with inherintence
//         to the different types of cars. same with people and VIP
// - Stacks and/or Queues - I used queues in the Line class which holds the queue of customers, and makes sure that the player is serving the next
//                          customer in line at all times. it also makes sure that vip customers are always at the front followed by van drivers
// - Sorting/Searching - This is used in the Stats class where I go through all the scores and sort them from least amount of time to most,
//                       and take the top 10 scores to display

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
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        //mouse and keyboard states with previous states
        MouseState mouse;
        MouseState prevMouse;
        KeyboardState kb;

        //create int for game states and label states
        int gameState = 0;
        const int MENU = 0;
        const int PRE_GAME = 1;
        const int FIRST_PHASE = 2;
        const int SECOND_PHASE = 3;
        const int THIRD_PHASE = 4;
        const int FOURTH_PHASE = 5;
        const int END_GAME = 6;
        const int STATS = 7;
        const int TRANSITION = 8;

        //ints for screen dimensions
        int screenWidth;
        int screenHeight;

        //ints to keep track of customers and cars
        int dayNum = 0;
        int peopleNums = 0;
        int currentCustomer = 0;
        int currentCars = 0;
        int selectedCarIndex;
        int selectedPersonIndex;
        List<int> usedCars = new List<int>();
     
        //state all background images
        Texture2D titlebgImg;
        Texture2D pregameBgImg;
        Texture2D carSelectBg;
        Texture2D parkingLotBg;
        Texture2D gameOverBgImg;
        Texture2D gameWonBgImg;
        Texture2D transitionBg;

        //texture2ds for all other images
        Texture2D[] peopleImg = new Texture2D[15];
        Texture2D vipBadgeImg;
        Texture2D sedanImg;
        Texture2D vanImg;
        Texture2D convertibleImg;
        Texture2D sedanSideImg;
        Texture2D vanSideImg;
        Texture2D convertibleSideImg;      
        Texture2D passingCarImg;
        Texture2D playBtnImg;
        Texture2D statsBtnImg;
        Texture2D statsBgImg;
        Texture2D statsBoxImg;
        Texture2D topTenImg;
        Texture2D menuBtnImg;
        Texture2D retrieveBtnImg;
        Texture2D buttonImg;
        Texture2D parkCarBtnImg;
        Texture2D textBoxImg;

        //define background rectangle
        Rectangle BgRec;

        //define all other rectangles
        List<Rectangle> parkedCars = new List<Rectangle>();
        Rectangle[] peopleRec = new Rectangle[15];
        Rectangle[] vipBadgeRec = new Rectangle[3];
        Rectangle playBtnRec;
        Rectangle statsBtnRec;
        Rectangle dayNumRec;
        Rectangle selectedCarRec;
        Rectangle textBoxRec;
        Rectangle statsBoxRec;
        Rectangle parkCarBtnRec;
        Rectangle selectedPersonRec;
        Rectangle drivingCarRec;
        Rectangle topTenRec;
        Rectangle[] wallRecs = new Rectangle[7];
        Rectangle menuBtnRec;
        Rectangle carOffsetRec;
        Rectangle passingCarRec;

        //define all positions for texts 
        Vector2 dayNumPos;
        Vector2 instructionsPos;
        Vector2[] namePos = new Vector2[15];
        Vector2 selectedNamePos;
        Vector2 scoresPos;

        //define positions for moving images
        Vector2 carOrigin;
        Vector2 drivingCarPos;
        Vector2 passingCarPos;

        //float values for car movement
        float carAngle = 0f;
        float rotSpeed = 0.02f;
        float carSpeed = 3f;
        float wallAngle = 0;

        //lists to store parked car information
        List<float> parkedCarAngles = new List<float>();
        List<Vector2> parkedCarOrigin = new List<Vector2>();
        List<Rectangle> parkedCarOffsetRec = new List<Rectangle>();

        //pushback variables
        Vector2 pushBack = Vector2.Zero;
        Vector2 pushBackCar = Vector2.Zero;

        //string list to hold all customers names
        List<string> listOfNames;

        //define all fonts
        SpriteFont btnFont;
        SpriteFont nameFont;
        SpriteFont instructionsFont;

        //bools to keep track of car collisions
        bool collision = false;
        bool carCollision = false;

        //variable to hold the selected car
        Car selectedCar;

        //variables for classes
        Line customers;
        ParkingLot parkinglot;
        Person selectedPerson;
        Stats stats = new Stats();

        //strings for outputs
        string instructions = "";
        string dayText = "DAY: ";

        //define all times
        GameUtility.Timer preGameTimer;
        GameUtility.Timer carTimer;
        GameUtility.Timer scoreTimer;

        //define the music
        Song bgMusic;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();

            //make mouse visible
            IsMouseVisible = true;
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            //set screen width and height
            screenWidth = graphics.GraphicsDevice.Viewport.Width;
            screenHeight = graphics.GraphicsDevice.Viewport.Height;

            //load all background images
            titlebgImg = Content.Load<Texture2D>("Images/Backgrounds/TitleBg");
            parkingLotBg = Content.Load<Texture2D>("Images/Backgrounds/parkingLot");
            pregameBgImg = Content.Load<Texture2D>("Images/Backgrounds/pregameBg");
            gameOverBgImg = Content.Load<Texture2D>("Images/Backgrounds/GameOver");
            gameWonBgImg = Content.Load<Texture2D>("Images/Backgrounds/GameWon");
            carSelectBg = Content.Load<Texture2D>("Images/Backgrounds/carSelectBg");
            transitionBg = Content.Load<Texture2D>("Images/Backgrounds/transition");

            //load all fonts
            btnFont = Content.Load<SpriteFont>("Fonts/ButtonFont");
            nameFont = Content.Load<SpriteFont>("Fonts/NameFont");
            instructionsFont = Content.Load<SpriteFont>("Fonts/InstructionsFont");

            //load all other images
            sedanImg = Content.Load<Texture2D>("Images/Sprites/sedan (2)");
            vanImg = Content.Load<Texture2D>("Images/Sprites/van (2)");
            convertibleImg = Content.Load<Texture2D>("Images/Sprites/convertible (2)");
            sedanSideImg = Content.Load<Texture2D>("Images/Sprites/sedanSide");
            vanSideImg = Content.Load<Texture2D>("Images/Sprites/vanSide");
            convertibleSideImg = Content.Load<Texture2D>("Images/Sprites/convertibleSide");
            passingCarImg = Content.Load<Texture2D>("Images/Sprites/passingCar");
            playBtnImg = Content.Load<Texture2D>("Images/Sprites/playButton");
            statsBtnImg = Content.Load<Texture2D>("Images/Sprites/statsButton");
            statsBoxImg = Content.Load<Texture2D>("Images/Sprites/statsBox");
            topTenImg = Content.Load<Texture2D>("Images/Sprites/topTen");
            statsBgImg = Content.Load<Texture2D>("Images/Backgrounds/statsBg");
            buttonImg = Content.Load<Texture2D>("Images/Sprites/Button");
            retrieveBtnImg = Content.Load<Texture2D>("Images/Sprites/retrieveButton");
            menuBtnImg = Content.Load<Texture2D>("Images/Sprites/menuButton");
            vipBadgeImg = Content.Load<Texture2D>("Images/Sprites/VIP");
            parkCarBtnImg = Content.Load<Texture2D>("Images/Sprites/parkCarButton");
            textBoxImg = Content.Load<Texture2D>("Images/Sprites/textbox");

            //load all people images           
            peopleImg[0] = Content.Load<Texture2D>("Images/Sprites/person1");
            peopleImg[1] = Content.Load<Texture2D>("Images/Sprites/person2");
            peopleImg[2] = Content.Load<Texture2D>("Images/Sprites/person3");
            peopleImg[3] = Content.Load<Texture2D>("Images/Sprites/person4");
            peopleImg[4] = Content.Load<Texture2D>("Images/Sprites/person5");
            peopleImg[5] = Content.Load<Texture2D>("Images/Sprites/person6");
            peopleImg[6] = Content.Load<Texture2D>("Images/Sprites/person7");
            peopleImg[7] = Content.Load<Texture2D>("Images/Sprites/person8");
            peopleImg[8] = Content.Load<Texture2D>("Images/Sprites/person9");
            peopleImg[9] = Content.Load<Texture2D>("Images/Sprites/person10");
            peopleImg[10] = Content.Load<Texture2D>("Images/Sprites/person11");
            peopleImg[11] = Content.Load<Texture2D>("Images/Sprites/person12");
            peopleImg[12] = Content.Load<Texture2D>("Images/Sprites/person13");
            peopleImg[13] = Content.Load<Texture2D>("Images/Sprites/person14");
            peopleImg[14] = Content.Load<Texture2D>("Images/Sprites/person15");

            //for all people
            for (int i = 0; i < 15; i++)
            {
                //define the images positioning
                peopleRec[i] = new Rectangle(0 + (i * 55), screenHeight - 80, 55, 55);
                namePos[i] = new Vector2(peopleRec[i].X + 5, screenHeight - 20);
            }

            //for all vip badges
            for (int i = 0; i < 3; i++)
            {
                //defone the positioning
                vipBadgeRec[i] = new Rectangle(peopleRec[i].X, peopleRec[i].Y - 20, 35, 35);
            }

            //set all rectangle's positioning
            BgRec = new Rectangle(0, 0, screenWidth, screenHeight);
            statsBoxRec = new Rectangle(200, 40, 400, 400);
            topTenRec = new Rectangle(screenWidth / 2 - topTenImg.Width / 2, 50, topTenImg.Width, topTenImg.Height);
            playBtnRec = new Rectangle(20, screenHeight - buttonImg.Height / 15 - 25, buttonImg.Width / 15, buttonImg.Height / 15);
            statsBtnRec = new Rectangle(screenWidth - buttonImg.Width / 15 - 20, screenHeight - buttonImg.Height / 15 - 25, buttonImg.Width / 15, buttonImg.Height / 15);
            dayNumRec = new Rectangle(screenWidth / 2 - buttonImg.Width / 30, screenHeight / 2 - buttonImg.Height / 30, buttonImg.Width / 15, buttonImg.Height / 15);
            selectedCarRec = new Rectangle(screenWidth / 4 - 23, screenHeight / 4 + 20, sedanSideImg.Width, sedanSideImg.Height);
            textBoxRec = new Rectangle(20, 20, screenWidth - 40, 70);
            parkCarBtnRec = new Rectangle(screenWidth - parkCarBtnImg.Width - 10, screenHeight - parkCarBtnImg.Height - 70, parkCarBtnImg.Width, parkCarBtnImg.Height);
            selectedPersonRec = new Rectangle(20, screenHeight / 2, 80, 80);
            drivingCarRec = new Rectangle(0, screenHeight / 2, 100, 50);
            carOffsetRec = new Rectangle(drivingCarRec.X - drivingCarRec.Width / 2, drivingCarRec.Y - drivingCarRec.Height / 2, drivingCarRec.Width, drivingCarRec.Height);
            passingCarRec = new Rectangle(80, -100, 40, 100);
            menuBtnRec = new Rectangle(screenWidth - buttonImg.Width / 15 - 20, screenHeight - buttonImg.Height / 15 - 25, (int)(menuBtnImg.Width * 1.5), (int)(menuBtnImg.Height * 1.5));
            wallRecs[0] = new Rectangle(0, 0, 67, 172);
            wallRecs[1] = new Rectangle(135, 0, 94, 170);
            wallRecs[2] = new Rectangle(138, 290, 91, 190);
            wallRecs[3] = new Rectangle(0, -5, 800, 5);
            wallRecs[4] = new Rectangle(800, 0, 5, 480);
            wallRecs[5] = new Rectangle(0, 480, 800, 5);
            wallRecs[6] = new Rectangle(0, 292, 71, 188);

            //set all vector2 positions
            passingCarPos = new Vector2(passingCarRec.X, passingCarRec.Y);
            scoresPos = new Vector2(statsBoxRec.X + 45, statsBoxRec.Y + 80);
            carOrigin = new Vector2(sedanImg.Width / 2, sedanImg.Height / 2);
            drivingCarPos = new Vector2(drivingCarRec.X, drivingCarRec.Y);
            dayNumPos = new Vector2(dayNumRec.X + 5, dayNumRec.Y + 2);
            instructionsPos = new Vector2(screenWidth / 2 - instructions.Length / 2, 40);
            selectedNamePos = new Vector2(selectedPersonRec.X, selectedPersonRec.Y + 90);

            //set all timers
            preGameTimer = new GameUtility.Timer(1000, false);
            carTimer = new GameUtility.Timer(500, false);
            scoreTimer = new GameUtility.Timer(GameUtility.Timer.INFINITE_TIMER, false);

            //set the background music and settings
            bgMusic = Content.Load<Song>("Audio/bgMusic");
            MediaPlayer.Volume = 0.8f;
            MediaPlayer.Play(bgMusic);
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            //get the mouse state and previous mouse states
            prevMouse = mouse;
            mouse = Mouse.GetState();

            //get the key state
            kb = Keyboard.GetState();

            //update all timers
            preGameTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            carTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            scoreTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

            //if the music is not playing
            if (MediaPlayer.State != MediaState.Playing)
            {
                //play the music
                MediaPlayer.Play(bgMusic);
            }

            // TODO: Add your update logic here
            switch (gameState)
            {
                case MENU:
                    //if the play button is clicked
                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed && playBtnRec.Contains(mouse.Position))
                    {
                        //reset all values that may have been used
                        customers = new Line();
                        carAngle = 0f;
                        dayNum = 0;
                        peopleNums = 0;
                        currentCustomer = 0;
                        currentCars = 0;
                        selectedCarIndex = 0;
                        selectedPersonIndex = 0;

                        //add to the day number
                        dayNum++;

                        //set up new customers and parking lot
                        customers.SetUpCustomers(dayNum, peopleNums);
                        parkinglot = new ParkingLot();
                     
                        //set the day number text positioning
                        dayNumPos.X = screenWidth / 2 - (btnFont.MeasureString(dayText + dayNum).X) / 2;

                        //reset the timers
                        preGameTimer = new GameUtility.Timer(1000, false);
                        scoreTimer = new GameUtility.Timer(GameUtility.Timer.INFINITE_TIMER, false);
                        scoreTimer.Activate();

                        //set the gamestate to pregame
                        gameState = PRE_GAME;
                    }

                    //if the stats button is clicked
                    if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed && statsBtnRec.Contains(mouse.Position))
                    {
                        //set the gamestate to stats
                        gameState = STATS;
                    }

                    break;
                case PRE_GAME:

                    //if pregame timer is not active
                    if (preGameTimer.IsInactive())
                    {
                        //activate it
                        preGameTimer.Activate();
                    }

                    //if the pregame timer is complete
                    if (preGameTimer.IsFinished())
                    {
                        //create a new timer
                        preGameTimer = new GameUtility.Timer(1000, false);

                        //add five more people to the number of people
                        peopleNums += 5;

                        //set up a new line of customers
                        customers = new Line();
                        customers.SetUpCustomers(dayNum, peopleNums);
                        listOfNames = customers.ListOfNames();

                        //set the instructions and positioning
                        instructions = "Select the next customer in line. Make sure to take VIPs first";
                        instructionsPos.X = screenWidth / 2 - instructionsFont.MeasureString(instructions).X / 2;

                        //for all possible people                        
                        for (int i = 0; i < 15; i++)
                        {
                            //set the rectangles to the right positioning
                            peopleRec[i] = new Rectangle(0 + (i * 55), screenHeight - 80, 55, 55);
                            namePos[i] = new Vector2(peopleRec[i].X + 5, screenHeight - 20);
                        }
                        
                        //for all possible vip's
                        for (int i = 0; i < 3; i++)
                        {
                            //set the vip badge rectangle to the correct positioning
                            vipBadgeRec[i] = new Rectangle(peopleRec[i].X, peopleRec[i].Y - 20, 35, 35);
                        }

                        //reset the required variables
                        currentCars = 0;
                        usedCars.Clear();
                        currentCustomer = 0;
                        parkedCars.Clear();
                        parkedCarOrigin.Clear();
                        parkedCarAngles.Clear();
                        parkedCarOffsetRec.Clear();
                        parkinglot.RemoveParkedCars();

                        //set the gamestate to the first phase
                        gameState = FIRST_PHASE;
                    }
                    
                    break;
                case FIRST_PHASE:
                    //for all customers
                    for (int i = 0; i < customers.NumOfCustomers(); i++)
                    {
                        //if the person is clicked on
                        if (peopleRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed)
                        {
                            //set them as the selected person
                            selectedPerson = customers.GetAllCustomers()[i];
                            selectedPersonIndex = i;
                        }
                    }

                    //if there is a selected person
                    if (selectedPerson != null)
                    {
                        //if the park button car is clicked
                        if (mouse.LeftButton == ButtonState.Pressed && parkCarBtnRec.Contains(mouse.Position))
                        {
                            //if the next customer is correct
                            if (customers.CorrectNextCustomer(selectedPerson))
                            {
                                //dequeue the next customer
                                customers.DequeueNextCustomer(gameState);

                                //set the gamestate to the second phase
                                gameState = SECOND_PHASE;

                                //reset the driving cars positioing and angle
                                drivingCarPos = new Vector2(0, screenHeight / 2);
                                drivingCarRec.X = (int)drivingCarPos.X;
                                drivingCarRec.Y = (int)drivingCarPos.Y;
                                carAngle = 0;

                                //Set the car's offset position to account for the rotation origin
                                carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                                carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);
                                
                                //if the person drives a van
                                if (selectedPerson.GetCar().GetCarType() == "van")
                                {
                                    //adjust the cars dimensions
                                    drivingCarRec.Width = 150;
                                    drivingCarRec.Height = 75;
                                }
                                else
                                {
                                    //reset the regulars cars dimensions
                                    drivingCarRec.Width = 100;
                                    drivingCarRec.Height = 50;
                                }
                            }
                            else
                            {
                                //set the instructions and positioning
                                instructions = "Incorrect next customer. Select the next customer in line and take VIPs first";
                                instructionsPos.X = screenWidth / 2 - instructionsFont.MeasureString(instructions).X / 2;
                            }
                        }
                    }
                    break;

                case SECOND_PHASE:
                    //if the car timer is inactive
                    if (carTimer.IsInactive())
                    {
                        //add to the cars positioning 
                        passingCarPos.Y = (float)(passingCarPos.Y + 5);
                        passingCarRec.Y = (int)passingCarPos.Y;
                    }

                    //if the car passed the screen
                    if (passingCarRec.Y >= screenHeight && carTimer.IsInactive())
                    {
                        //activate the car timer 
                        carTimer.Activate();
                    }

                    //if the car timer is completed
                    if (carTimer.IsFinished())
                    {
                        //set a new timer
                        carTimer = new GameUtility.Timer(1000, false);

                        //reset the cars positioning
                        passingCarPos.Y = -100;
                        passingCarRec.Y = (int)passingCarPos.Y;
                    }
                   
                    //depending on the car type set the car origin
                    if (selectedPerson.GetCar().GetCarType() == "sedan")
                    {
                        carOrigin = new Vector2(sedanImg.Width / 2, sedanImg.Height / 2);
                    }
                    else if (selectedPerson.GetCar().GetCarType() == "convertible")
                    {
                        carOrigin = new Vector2(convertibleImg.Width / 2, convertibleImg.Height / 2);
                    }
                    else if (selectedPerson.GetCar().GetCarType() == "van")
                    {
                        carOrigin = new Vector2(vanImg.Width / 2, vanImg.Height / 2);
                    }

                    //Rotate the car
                    if (kb.IsKeyDown(Keys.D))
                    {
                        //rotate the car counterclockwise
                        carAngle += rotSpeed;
                    }
                    else if (kb.IsKeyDown(Keys.A))
                    {
                        //rotate the car clockwise
                        carAngle -= rotSpeed;
                    }

                    //Move the car the direction it is facing
                    if (kb.IsKeyDown(Keys.W))
                    {
                        //add to the positions based on the angle
                        drivingCarPos.X += (float)(Math.Cos(carAngle) * carSpeed);
                        drivingCarPos.Y += (float)(Math.Sin(carAngle) * carSpeed);
                    }
                    else if (kb.IsKeyDown(Keys.S))
                    {
                        //subtract to the positions based on the angle
                        drivingCarPos.X -= (float)(Math.Cos(carAngle) * carSpeed);
                        drivingCarPos.Y -= (float)(Math.Sin(carAngle) * carSpeed);
                    }

                    //Set the car's draw position
                    drivingCarRec.X = (int)drivingCarPos.X;
                    drivingCarRec.Y = (int)drivingCarPos.Y;

                    //Set the car's offset position to account for the rotation origin
                    carOffsetRec.X = drivingCarRec.X - drivingCarRec.Width / 2;
                    carOffsetRec.Y = drivingCarRec.Y - drivingCarRec.Height / 2;

                    //set collision bools to false
                    bool curCollision = false;
                    collision = false;

                    //for all walls
                    for (int i = 0; i < wallRecs.Length; i++)
                    {
                        //check for collisions between the walls and driving car
                        CheckCollisions(wallRecs[i], wallAngle, curCollision);
                    }

                    //set collision bools to false
                    curCollision = false;
                    collision = false;

                    //for all parked cars
                    for (int i = 0; i < parkedCars.Count(); i++)
                    {
                        //check for collisions between the parked cars and driving car
                        CheckCollisions(parkedCarOffsetRec[i], parkedCarAngles[i], curCollision);                        
                    }

                    if (parkinglot.CheckIfParked(selectedPerson.GetCar(), drivingCarRec, carOffsetRec, carAngle) == true)
                    {
                        //add the parked cars information to the parked cars lists
                        parkedCars.Add(drivingCarRec);
                        parkedCarAngles.Add(carAngle);
                        parkedCarOrigin.Add(carOrigin);
                        parkedCarOffsetRec.Add(carOffsetRec);

                        //set the gamestate to the first phase
                        gameState = FIRST_PHASE;

                        //set the selected person and car to null
                        selectedPerson = null;
                        selectedCar = null;

                        //add to the current customers
                        currentCustomer++;
                        
                        //if there are no customers left
                        if (customers.NumOfCustomers() == 0)
                        {
                            //set the customers to the finished customers
                            customers.SetCustomersToFinished(dayNum);

                            //reset the timer
                            preGameTimer = new GameUtility.Timer(3000, false);
                            preGameTimer.Activate();

                            //set the gamestate to transition state
                            gameState = TRANSITION;

                            //set the instructions and its positioning
                            instructions = "Select the next customer in line. Make sure to take VIPs first";
                            instructionsPos.X = screenWidth / 2 - instructionsFont.MeasureString(instructions).X / 2;

                            //reset the customers
                            listOfNames = customers.ListOfNames();
                            currentCustomer = 0;

                            for (int i = 0; i < 15; i++)
                            {
                                peopleRec[i] = new Rectangle(0 + (i * 55), screenHeight - 80, 55, 55);
                                namePos[i] = new Vector2(peopleRec[i].X + 5, screenHeight - 20);
                            }
                        }
                    }

                    //Detect collision between the car and the wall and retrieve the vector to push the car back by to avoid collision
                    pushBackCar = GameUtility.Util.RotatedCollisionPush(carOffsetRec, passingCarRec, carAngle, wallAngle);

                    //set collision bools to false
                    bool curCarCollision = false;
                    carCollision = false;

                    //Set the collision variable to false if the pushBack is (0,0), true otherwise
                    curCarCollision = SetCollisionState(pushBackCar);
                    carCollision |= curCollision;

                    //Only change the car's position if there was a collision
                    if (curCarCollision)
                    {
                        drivingCarPos = new Vector2(0, screenHeight / 2);
                        drivingCarRec.X = (int)drivingCarPos.X;
                        drivingCarRec.Y = (int)drivingCarPos.Y;

                        //Set the car's offset position to account for the rotation origin
                        carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                        carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);

                        carAngle = 0;
                    }

                    //if the car is off screen
                    if (drivingCarPos.X > 810 || drivingCarPos.Y < 0 || drivingCarPos.Y > 490)
                    {
                        //set the car back to its original rectangle
                        drivingCarPos = new Vector2(0, screenHeight / 2);
                        drivingCarRec.X = (int)drivingCarPos.X;
                        drivingCarRec.Y = (int)drivingCarPos.Y;

                        //Set the car's offset position to account for the rotation origin
                        carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                        carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);

                        //set the car angle to 0
                        carAngle = 0;
                    }

                    break;

                case TRANSITION:
                   
                    //if the pregame timer is complete
                    if (preGameTimer.IsFinished())
                    {
                        //set the gamestate to the third phase
                        gameState = THIRD_PHASE;
                    }
                    break;
                case THIRD_PHASE:
                    //for all customers
                    for (int i = 0; i < customers.NumOfCustomers(); i++)
                    {
                        //if the persons face is clicked
                        if (mouse.LeftButton == ButtonState.Pressed && peopleRec[i].Contains(mouse.Position))
                        {
                            //set the selected person
                            selectedPerson = customers.GetAllCustomers()[i];
                            selectedPersonIndex = i;
                        }
                    }

                    //if there is no selected person
                    if (selectedPerson != null)
                    {
                        //if the park car button is clicked
                        if (parkCarBtnRec.Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed)
                        {
                            //if the customer is correct
                            if (customers.CorrectNextCustomer(selectedPerson))
                            {
                                //set the gamestate to the fourth phase
                                gameState = FOURTH_PHASE;

                                //set the car back to its original rectangle
                                drivingCarPos = new Vector2(0, screenHeight / 2);
                                drivingCarRec.X = (int)drivingCarPos.X;
                                drivingCarRec.Y = (int)drivingCarPos.Y;

                                //Set the car's offset position to account for the rotation origin
                                carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                                carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);

                                //set the car angle to 0
                                carAngle = 0;
                            }
                            else
                            {
                                //set the instructions and its positioning
                                instructions = "Incorrect next customer. Select the next customer in line and take VIPs first";
                                instructionsPos.X = screenWidth / 2 - instructionsFont.MeasureString(instructions).X / 2;
                            }
                        }
                    }

                    break;
                case FOURTH_PHASE:

                    //set the instructions and instructions positioning
                    instructions = "Click on " + selectedPerson.GetName() + "'s car. Then drive it back to bring it to the customer";
                    instructionsPos.X = screenWidth / 2 - instructionsFont.MeasureString(instructions).X / 2;
                    textBoxRec.Y = 0;
                    instructionsPos.Y = 10;
                    textBoxRec.Height = 40;

                    //for all cars
                    for (int i = 0; i < dayNum * 5; i++)
                    {
                        //if the mouse is clicked
                        if (mouse.LeftButton == ButtonState.Pressed && !(parkedCars[i].Width == 0))
                        {
                            //if the mouse is on the parked car
                            if (parkedCars[i].Contains(mouse.Position) || parkedCarOffsetRec[i].Contains(mouse.Position))
                            {
                                //set the car to the selected car
                                selectedCar = parkinglot.GetParkedCars()[i];
                                
                                //update all driving car values to the new selected car 
                                selectedCarIndex = i;
                                drivingCarRec = parkedCars[i];
                                carAngle = parkedCarAngles[i];
                                carOrigin = parkedCarOrigin[i];
                                drivingCarPos.X = drivingCarRec.X;
                                drivingCarPos.Y = drivingCarRec.Y;
                                carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                                carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);
                            }
                        }
                    }

                    //if the car timer is not active
                    if (carTimer.IsInactive())
                    {
                        //move the car forward
                        passingCarPos.Y = (float)(passingCarPos.Y + 5);
                        passingCarRec.Y = (int)passingCarPos.Y;
                    }

                    //if the passing car has passed the screen
                    if (passingCarRec.Y >= screenHeight && carTimer.IsInactive())
                    {
                        //activate the timer
                        carTimer.Activate();
                    }

                    //if the car timer is completed
                    if (carTimer.IsFinished())
                    {
                        //reset the timer
                        carTimer = new GameUtility.Timer(1000, false);
                        
                        //reset the cars positioning
                        passingCarPos.Y = -100;
                        passingCarRec.Y = (int)passingCarPos.Y;
                    }

                    //if a car is selected
                    if (!(selectedCar == null))
                    {
                        //depending on the car type set the car origin
                        if (selectedCar.GetCarType() == "sedan")
                        {
                            carOrigin = new Vector2(sedanImg.Width / 2, sedanImg.Height / 2);
                        }
                        else if (selectedCar.GetCarType() == "convertible")
                        {
                            carOrigin = new Vector2(convertibleImg.Width / 2, convertibleImg.Height / 2);
                        }
                        else if (selectedCar.GetCarType() == "van")
                        {
                            carOrigin = new Vector2(vanImg.Width / 2, vanImg.Height / 2);
                        }
                    }
             
                    //Rotate the car based on the keys 
                    if (kb.IsKeyDown(Keys.D))
                    {
                        //rotate the car counterclockwise
                        carAngle += rotSpeed;
                    }
                    else if (kb.IsKeyDown(Keys.A))
                    {
                        //rotate the car clockwise
                        carAngle -= rotSpeed;
                    }

                    //Move the car the direction it is facing
                    if (kb.IsKeyDown(Keys.W))
                    {
                        //add to the positions based on the angle
                        drivingCarPos.X += (float)(Math.Cos(carAngle) * carSpeed);
                        drivingCarPos.Y += (float)(Math.Sin(carAngle) * carSpeed);
                    }
                    else if (kb.IsKeyDown(Keys.S))
                    {
                        //subtract from the positions based on the angle
                        drivingCarPos.X -= (float)(Math.Cos(carAngle) * carSpeed);
                        drivingCarPos.Y -= (float)(Math.Sin(carAngle) * carSpeed);
                    }

                    //Set the car's draw position
                    drivingCarRec.X = (int)drivingCarPos.X;
                    drivingCarRec.Y = (int)drivingCarPos.Y;

                    //Set the car's offset position to account for the rotation origin
                    carOffsetRec.X = drivingCarRec.X - drivingCarRec.Width / 2;
                    carOffsetRec.Y = drivingCarRec.Y - drivingCarRec.Height / 2;

                    //set the collision bools to false
                    curCollision = false;
                    collision = false;

                    //for all walls
                    for (int i = 0; i < wallRecs.Length; i++)
                    {
                        //check for collisions between the walls and the driving car
                        CheckCollisions(wallRecs[i], wallAngle, curCollision);                      
                    }

                    //set the collision bools to false
                    curCollision = false;
                    collision = false;

                    //for all parked cars
                    for (int i = 0; i < parkedCars.Count(); i++)
                    {
                        //if the car is not selected or completed
                        if (i != selectedCarIndex && !(parkedCars[i].Width == 0))
                        {
                            //check for collision with the driving car and parked cars
                            CheckCollisions(parkedCarOffsetRec[i], parkedCarAngles[i], curCollision);
                        }
                    }

                    //Detect collision between the car and the wall and retrieve the vector to push the car back by to avoid collision
                    pushBackCar = GameUtility.Util.RotatedCollisionPush(carOffsetRec, passingCarRec, carAngle, wallAngle);

                    curCarCollision = false;
                    carCollision = false;

                    //Set the collision variable to false if the pushBack is (0,0), true otherwise
                    curCarCollision = SetCollisionState(pushBackCar);
                    carCollision |= curCollision;

                    //Only change the car's position if there was a collision
                    if (curCarCollision)
                    {
                        //set the car back to its original rectangle
                        drivingCarRec = parkedCars[selectedCarIndex];
                        drivingCarPos.X = drivingCarRec.X;
                        drivingCarPos.Y = drivingCarRec.Y;

                        //Set the car's offset position to account for the rotation origin
                        carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                        carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);

                        //set the car back to its original angle and origin
                        carAngle = parkedCarAngles[selectedCarIndex];
                        carOrigin = parkedCarOrigin[selectedCarIndex];
                    }

                    //if a car is selected
                    if (!(selectedCar == null))
                    {
                        //if the car is driven to the left
                        if (drivingCarPos.X <= 0)
                        {
                            //if the selected car is correct
                            if (selectedCar.GetCarType() == selectedPerson.GetCar().GetCarType() && selectedCar.GetCarColor() == selectedPerson.GetCar().GetCarColor())
                            {
                                //if the round is complete
                                if (currentCars == dayNum * 5 - 1)
                                {
                                    //change the gamestate to pregame
                                    gameState = PRE_GAME;

                                    //set the day number text positioning
                                    dayNumPos.X = screenWidth / 2 - (btnFont.MeasureString(dayText + dayNum).X) / 2;

                                    //add one to the day number
                                    dayNum++;

                                    //if the game is complete
                                    if (dayNum == 4)
                                    {
                                        //stop the score timer
                                        scoreTimer.Pause();

                                        //set the gamestate to end game
                                        gameState = END_GAME;

                                        //add the score to the stats
                                        stats.AddScore(scoreTimer.GetTimePassedInt());

                                        //reset and activate the timer
                                        preGameTimer = new GameUtility.Timer(1000, false);
                                        preGameTimer.Activate();
                                    }
                                }
                                else
                                {
                                    //change the gamestate to the third phase
                                    gameState = THIRD_PHASE;

                                    //remove the nest customer
                                    customers.DequeueNextCustomer(gameState);

                                    //add the cars to the parked and used cars 
                                    usedCars.Add(selectedCarIndex);
                                    parkedCars[selectedCarIndex] = new Rectangle(0,0,0,0);
                                    
                                    //change the instruction string
                                    instructions = "Select the next customer in line. Make sure to take VIPs first";

                                    //set the selected car and person to null
                                    selectedCar = null;
                                    selectedPerson = null;

                                    //add one to the current cars and customers
                                    currentCars++;
                                    currentCustomer++;
                                }
                            }
                            else
                            {
                                //change the gamestate to endgame
                                gameState = END_GAME;

                                //reset and activate the timer
                                preGameTimer = new GameUtility.Timer(1000, false);
                                preGameTimer.Activate();
                            }
                        }
                    }
                    
                    //if the car is out of screen bounds
                    if (drivingCarPos.X > 810 || drivingCarPos.Y < 0 || drivingCarPos.Y > 490)
                    {
                        //set the car back to its original rectangle
                        drivingCarRec = parkedCars[selectedCarIndex];
                        drivingCarPos.X = drivingCarRec.X;
                        drivingCarPos.Y = drivingCarRec.Y;

                        //Set the car's offset position to account for the rotation origin
                        carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                        carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);

                        //set the car back to its original angle and origin
                        carAngle = parkedCarAngles[selectedCarIndex];
                        carOrigin = parkedCarOrigin[selectedCarIndex];
                    }
                    break;
                case END_GAME:
                    //if the timer is complete
                    if (preGameTimer.IsFinished())
                    {
                        //change the gamestate to menu
                        gameState = MENU;
                    }                    
                    break;
                case STATS:
                    //if the menu button is clicked
                    if (menuBtnRec.Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                    {
                        //change the gamestate to menu
                        gameState = MENU;
                    }
                    break;
            }

            //update the game
            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            base.Draw(gameTime);

            //begin the drawing
            spriteBatch.Begin();

            switch (gameState)
            {
                case MENU:
                    //draw the title background
                    spriteBatch.Draw(titlebgImg, BgRec, Color.White);

                    //draw the play and stats button
                    spriteBatch.Draw(playBtnImg, playBtnRec, Color.White);
                    spriteBatch.Draw(statsBtnImg, statsBtnRec, Color.White);
                    break;
                case PRE_GAME:
                    //draw the pregame image
                    spriteBatch.Draw(pregameBgImg, BgRec, Color.White);

                    //draw the daynumber button
                    spriteBatch.Draw(buttonImg, dayNumRec, Color.White);
                    spriteBatch.DrawString(btnFont, dayText + dayNum, dayNumPos, Color.White);
                    break;
                case FIRST_PHASE:
                    //draw the background image
                    spriteBatch.Draw(carSelectBg, BgRec, Color.White);

                    //draw all customers
                    DrawCustomers();

                    //check if there is a person selected
                    if (selectedPerson != null)
                    {
                        //depending on the type of car draw the display image
                        if (selectedPerson.GetCar().GetCarType() == "sedan")
                        {
                            spriteBatch.Draw(sedanSideImg, selectedCarRec, selectedPerson.GetCar().GetCarColor());
                        }
                        else if (selectedPerson.GetCar().GetCarType() == "convertible")
                        {
                            spriteBatch.Draw(convertibleSideImg, selectedCarRec, selectedPerson.GetCar().GetCarColor());
                        }
                        else if (selectedPerson.GetCar().GetCarType() == "van")
                        {
                            spriteBatch.Draw(vanSideImg, selectedCarRec, selectedPerson.GetCar().GetCarColor());
                        }

                        //draw the selected person and name
                        spriteBatch.Draw(peopleImg[customers.GetFaceIndex()[selectedPersonIndex + currentCustomer]], selectedPersonRec, Color.White);
                        spriteBatch.DrawString(btnFont, selectedPerson.GetName(), selectedNamePos, Color.Black);
                    }
                    spriteBatch.Draw(textBoxImg, textBoxRec, Color.White);
                    spriteBatch.DrawString(instructionsFont, instructions, instructionsPos, Color.Black);
                    spriteBatch.Draw(parkCarBtnImg, parkCarBtnRec, Color.White);
                    break;
                case SECOND_PHASE:
                    //draw the parking lot background
                    spriteBatch.Draw(parkingLotBg, BgRec, Color.White);

                    //draw the passing car 
                    spriteBatch.Draw(passingCarImg, passingCarRec, Color.White);

                    //for all customers
                    for (int i = 0; i < currentCustomer; i++)
                    {
                        //depending on the car type, draw the parked cars
                        if (parkinglot.GetParkedCars()[i].GetCarType() == "sedan")
                        {
                            spriteBatch.Draw(sedanImg, parkedCars[i], null, parkinglot.GetParkedCars()[i].GetCarColor(), parkedCarAngles[i], parkedCarOrigin[i], SpriteEffects.None, 0);
                        }
                        else if (parkinglot.GetParkedCars()[i].GetCarType() == "convertible")
                        {
                            spriteBatch.Draw(convertibleImg, parkedCars[i], null, parkinglot.GetParkedCars()[i].GetCarColor(), parkedCarAngles[i], parkedCarOrigin[i], SpriteEffects.None, 0);
                        }
                        else if (parkinglot.GetParkedCars()[i].GetCarType() == "van")
                        {
                            spriteBatch.Draw(vanImg, parkedCars[i], null, parkinglot.GetParkedCars()[i].GetCarColor(), parkedCarAngles[i], parkedCarOrigin[i], SpriteEffects.None, 0);
                        }
                    }
                    //draw the driving car
                    DrawCar(selectedPerson.GetCar());
                    break;
                case TRANSITION:
                    //draw the transition screen
                    spriteBatch.Draw(transitionBg, BgRec, Color.White);
                    break;
                case THIRD_PHASE:
                    //draw the background
                    spriteBatch.Draw(carSelectBg, BgRec, Color.White);

                    //draw the customers
                    DrawCustomers();
                      
                    //if a person is selected 
                    if (selectedPerson != null)
                    {
                        //draw the person and their name
                        spriteBatch.Draw(peopleImg[customers.GetPersonAtIndex(selectedPersonIndex).GetFaceIndex()], selectedPersonRec, Color.White);
                        spriteBatch.DrawString(btnFont, selectedPerson.GetName(), selectedNamePos, Color.Black);
                    }

                    //draw the instructions
                    spriteBatch.Draw(textBoxImg, textBoxRec, Color.White);
                    spriteBatch.DrawString(instructionsFont, instructions, instructionsPos, Color.Black);

                    //draw the retreieve car button
                    spriteBatch.Draw(retrieveBtnImg, parkCarBtnRec, Color.White);
                    break;
                case FOURTH_PHASE:
                    //draw the parking lot background
                    spriteBatch.Draw(parkingLotBg, BgRec, Color.White);
                    
                    //draw the passing car
                    spriteBatch.Draw(passingCarImg, passingCarRec, Color.White);

                    //for all parked cars 
                    for (int i = 0; i < parkinglot.GetParkedCars().Count(); i++)
                    {
                        //if the index is the selected car, draw nothing
                        if ((i == selectedCarIndex && !(selectedCar == null)) || parkedCars[i].Width == 0 && parkedCars[i].Height == 0 || usedCars.Contains(i)) { }
                        else
                        {
                            //depending on the car type. draw the car
                            if (parkinglot.GetParkedCars()[i].GetCarType() == "sedan")
                            {
                                spriteBatch.Draw(sedanImg, parkedCars[i], null, parkinglot.GetParkedCars()[i].GetCarColor(), parkedCarAngles[i], parkedCarOrigin[i], SpriteEffects.None, 0);
                            }
                            else if (parkinglot.GetParkedCars()[i].GetCarType() == "convertible")
                            {
                                spriteBatch.Draw(convertibleImg, parkedCars[i], null, parkinglot.GetParkedCars()[i].GetCarColor(), parkedCarAngles[i], parkedCarOrigin[i], SpriteEffects.None, 0);
                            }
                            else if (parkinglot.GetParkedCars()[i].GetCarType() == "van")
                            {
                                spriteBatch.Draw(vanImg, parkedCars[i], null, parkinglot.GetParkedCars()[i].GetCarColor(), parkedCarAngles[i], parkedCarOrigin[i], SpriteEffects.None, 0);
                            }
                        }
                    }

                    //draw the instructions
                    spriteBatch.Draw(textBoxImg, textBoxRec, Color.White);
                    spriteBatch.DrawString(instructionsFont, instructions, instructionsPos, Color.Black);

                    //draw the driving car if selected
                    if (!(selectedCar == null))
                    {
                        DrawCar(selectedCar);
                    }

                    break;
                case END_GAME:
                    //if the game is finished draw game won. if not, draw game over
                    if (dayNum == 4)
                    {
                        spriteBatch.Draw(gameWonBgImg, BgRec, Color.White);
                    }
                    else
                    {
                        spriteBatch.Draw(gameOverBgImg, BgRec, Color.White);
                    }

                    break;
                case STATS:
                    //draw the stats box and background
                    spriteBatch.Draw(statsBgImg, BgRec, Color.White);
                    spriteBatch.Draw(statsBoxImg, statsBoxRec, Color.White);
                    spriteBatch.Draw(topTenImg, topTenRec, Color.White);

                    //draw the text with the top ten scores
                    spriteBatch.DrawString(nameFont, stats.TopTenScores(), scoresPos, Color.White);

                    //draw the menu button
                    spriteBatch.Draw(menuBtnImg, menuBtnRec, Color.White);
                    break;

            }

            //end the drawing
            spriteBatch.End();
        }
        private bool SetCollisionState(Vector2 pushBack)
        {
            //Return false if the pushBack is (0,0), true otherwise
            return pushBack.X != 0 || pushBack.Y != 0;
        }

        /// <summary>
        /// check for collisions between the driving car and any obsticals
        /// </summary>
        /// <param name="rec"></param>
        /// <param name="angle"></param>
        /// <param name="curCollision"></param>
        private void CheckCollisions(Rectangle rec, float angle, bool curCollision)
        {
            //Detect collision between the car and the wall and retrieve the vector to push the car back by to avoid collision
            pushBack = GameUtility.Util.RotatedCollisionPush(carOffsetRec, rec, carAngle, angle);

            //Set the collision variable to false if the pushBack is (0,0), true otherwise
            curCollision = SetCollisionState(pushBack);
            collision |= curCollision;

            //Only change the car's position if there was a collision
            if (curCollision)
            {
                //add the pushback to the cars position
                drivingCarPos += pushBack;

                //set the rectangle to the position
                drivingCarRec.X = (int)drivingCarPos.X;
                drivingCarRec.Y = (int)drivingCarPos.Y;

                //Set the car's offset position to account for the rotation origin
                carOffsetRec.X = drivingCarRec.X - (drivingCarRec.Width / 2);
                carOffsetRec.Y = drivingCarRec.Y - (drivingCarRec.Height / 2);
            }
        }

        /// <summary>
        /// draw customers 
        /// </summary>
        private void DrawCustomers()
        {
            //for all customers
            for (int i = 0; i < customers.NumOfCustomers(); i++)
            {
                //draw the customer and their name
                spriteBatch.Draw(peopleImg[customers.GetPersonAtIndex(i).GetFaceIndex()], peopleRec[i], Color.White);
                spriteBatch.DrawString(nameFont, listOfNames[i + currentCustomer], namePos[i], Color.Black);
            }

            //check for any vip customers
            if (customers.VIPCustomersLeft())
            {
                //for all vip customers
                for (int i = 0; i < (dayNum - currentCustomer); i++)
                {
                    //draw the vip badge for the person
                    spriteBatch.Draw(vipBadgeImg, vipBadgeRec[i], Color.White);
                }
            }
        }

        /// <summary>
        /// draw the driving car
        /// </summary>
        /// <param name="car"></param>
        private void DrawCar(Car car)
        {
            //depending on the type of car being driven, draw the car
            if (car.GetCarType() == "sedan")
            {
                spriteBatch.Draw(sedanImg, drivingCarRec, null, car.GetCarColor(), carAngle, carOrigin, SpriteEffects.None, 0);
            }
            else if (car.GetCarType() == "convertible")
            {
                spriteBatch.Draw(convertibleImg, drivingCarRec, null, car.GetCarColor(), carAngle, carOrigin, SpriteEffects.None, 0);
            }
            else if (car.GetCarType() == "van")
            {
                spriteBatch.Draw(vanImg, drivingCarRec, null, car.GetCarColor(), carAngle, carOrigin, SpriteEffects.None, 0);
            }
        }
    } 
}
