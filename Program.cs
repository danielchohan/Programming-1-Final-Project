namespace P1FishingGame
{
    internal class Program
    {
        // Global area
        static Fish[] fishArray = new Fish[18];   // Array of fish
        static Player Boat;                       // Player instance
        static Water waterline;                   // Water line

        static int SYNC_FPS = 0;
        static int score = 0;
        static int timer = 60;
        static int lasttick = Environment.TickCount; //figures out what the last tick was to determine when to change the timer.
        static int fishcaught = 0;

        // random for spawning / respawning
        static Random rand = new Random();

        static void Main(string[] args)
        {
            //Console related declarations (UTF8 for emojis and make cursor invisible cuz ew who wants that...)
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;


            MainMenu();
            Console.Clear();

            waterline = new Water(5);
            InitializeFish();
            Boat = new Player();

            int i = 0;
            int Now;

            while (!GameOver())
            {
                SYNC_FPS++;
                ConsoleKey key = GetKeystroke();
                Now = Environment.TickCount;

                if (Now - lasttick >= 1000) //Every 1000ms (1 second) the timer will go down.
                {
                    timer--;
                    lasttick = Now;
                }

                if (Boat.IsFishing)
                {

                    // Only check for fish when the net actually moved this frame
                    if (Boat.UpdateFishing(SYNC_FPS))
                    {
                        CheckCaughtFish(Boat.NetY); //basically since the net moved this frame it will check and see if it hit any fish on its descent.
                    }
                }
                else
                {
                    // Move the boat only when not fishing
                    Boat.MoveChar(key);

                    // Move one fish per frame for dispersion
                    i = (i + 1) % fishArray.Length;
                    fishArray[i].MoveFish(SYNC_FPS, waterline.WaterLineY);
                }

                Draw();
            }

            // Win screen when score >= 240
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" TIMES UP!! YOU CAUGHT " + fishcaught + " FISH!!");
            Console.ResetColor();
            Console.WriteLine("Final Score: " + score);
            Console.WriteLine("Press any key to exit, thank you for playing...");
            Console.ReadKey();
        }

        static void MainMenu() //basic main menu system to start the game featuring controls and the objective.
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("WELCOME TO DANIEL'S FISHING GAME 🎣");
            Console.ResetColor();
            Console.WriteLine("Controls:");
            Console.WriteLine("A / ← : Move left");
            Console.WriteLine("D / → : Move right");
            Console.WriteLine("SPACE : Drop net");
            Console.WriteLine("Goal: Catch as many fish as you can in 60 seconds!");
            Console.WriteLine("Press any key to start...");
            Console.ReadKey();
        }

        static void InitializeFish()
        {
            int Fx, Fy; //fx and fy standing for fishx and fishy

            for (int i = 0; i < fishArray.Length; i++)
            {
                Fx = rand.Next(0, Console.WindowWidth);
                Fy = rand.Next(waterline.WaterLineY + 1, Console.WindowHeight - 2);
                fishArray[i] = new Fish(Fx, Fy, Fish.FishSymbols[i % Fish.FishSymbols.Length]);
            }
        }

        static void CheckCaughtFish(int currentNetY) //checks to see if the fish were caught (shocker...)
        {
            for (int i = 0; i < fishArray.Length; i++)
            {
                Fish f = fishArray[i];

                // Hit if fish is alive and at same X as boat and same Y as the net
                if (f.IsAlive && f.FishX == Boat.BoatX && f.FishY == currentNetY)
                {
                    // Increase score and caughtfish counter
                    fishcaught++;
                    score += 10;

                    // Clear fish at old position
                    Console.SetCursorPosition(f.FishX, f.FishY);
                    Console.Write(" ");

                    // Respawn fish at a new random location below the waterline
                    int newX = rand.Next(0, Console.WindowWidth);
                    int newY = rand.Next(waterline.WaterLineY + 1, Console.WindowHeight - 2);
                    f.Respawn(newX, newY);
                }
            }
        }

        static void Draw()
        {
            // Draw Timer
            Console.SetCursorPosition(0, 1);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Time Remaining: " + timer + "  "); //Spaces after the variable to eliminate the leftover digits when the timer goes <10
            Console.ResetColor();

            //Draw Score
            Console.SetCursorPosition(0, 2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Score: " + score);
            Console.ResetColor();

            //Draw Fish counter
            Console.SetCursorPosition(0, 3);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Fish Caught: " + fishcaught);
            Console.ResetColor();

            // Draw the waterline across the screen
            Console.SetCursorPosition(0, waterline.WaterLineY);
            Console.ForegroundColor = ConsoleColor.Blue;
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                Console.Write(Water.WaterSymbol);
            }
            Console.ResetColor();

            // Clear old boat position
            if (Boat.OldBoatX >= 0 && Boat.OldBoatX < Console.WindowWidth && Boat.OldBoatY >= 0 && Boat.OldBoatY < Console.WindowHeight)
            {
                Console.SetCursorPosition(Boat.OldBoatX, Boat.OldBoatY);

                if (Boat.OldBoatY == waterline.WaterLineY)
                {
                    // Restore waterline where the boat used to be
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(Water.WaterSymbol);
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(" ");
                }
            }

            // Draw Boat
            Console.SetCursorPosition(Boat.BoatX, Boat.BoatY);
            Console.Write(Boat.BoatSymbol);

            // Clear the column under the boat (removes old net pieces (the extra chains), but not the waterline)
            for (int i = Boat.BoatY + 1; i < Console.WindowHeight - 1; i++)
            {
                if (i == waterline.WaterLineY)
                    continue; // don't erase the waterline here

                Console.SetCursorPosition(Boat.BoatX, i);
                Console.Write(" ");
            }

            // Draw net (only while fishing)
            if (Boat.IsFishing)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                for (int i = Boat.BoatY + 1; i <= Boat.NetY && i < Console.WindowHeight - 1; i++)
                {
                    Console.SetCursorPosition(Boat.BoatX, i);
                    Console.Write("🔗");      //chain represents a massive fishing net
                }
                Console.ResetColor();
            }

            // Draw fish
            for (int i = 0; i < fishArray.Length; i++)
            {
                Fish f = fishArray[i];

                if (!f.IsAlive)
                    continue;

                // Clear old position if changed
                if (f.OldFishX != f.FishX || f.OldFishY != f.FishY)
                {
                    if (f.OldFishX >= 0 && f.OldFishX < Console.WindowWidth && f.OldFishY >= 0 && f.OldFishY < Console.WindowHeight)
                    {
                        Console.SetCursorPosition(f.OldFishX, f.OldFishY);
                        Console.Write(" ");
                    }
                }

                // Draw new position
                if (f.FishX >= 0 && f.FishX < Console.WindowWidth && f.FishY >= 0 && f.FishY < Console.WindowHeight)
                {
                    Console.SetCursorPosition(f.FishX, f.FishY);
                    Console.Write(f.FishSymbol);
                }
            }
        }

        static ConsoleKey GetKeystroke()
        {
            if (Console.KeyAvailable)
            {
                return Console.ReadKey(true).Key;
            }
            return ConsoleKey.NoName;
        }

        static bool GameOver()
        {
            // Game Finishes when timer hits 0.
            if (timer == 0)
            {
                return true;
            }
            return false;
        }
    }
}