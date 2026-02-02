using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace P1FishingGame
{
    internal class Player
    {
        //Backing Fields
        private int _BoatX;
        private int _BoatY;
        public readonly string BoatSymbol = "⛵";

        private int _NetY;
        private int _Net_Speed = 3;   // Bigger = slower drop
        private int _NetCounter = 0;

        // Properties
        public int BoatX => _BoatX;
        public int BoatY => _BoatY;
        public int OldBoatX 
        { 
            get; private set; 
        }
        public int OldBoatY 
        {
            get; private set; 
        }
        public int NetY => _NetY;
        public bool IsFishing
        { 
            get; private set; 
        }

        //Constructor 
        public Player()
        {
            _BoatX = Console.WindowWidth / 2;
            _BoatY = 4;
            IsFishing = false;
            _NetY = 0;
            OldBoatX = _BoatX;
            OldBoatY = _BoatY;
        }

        //Methods 
        public void MoveChar(ConsoleKey key)
        {
            OldBoatX = _BoatX;
            OldBoatY = _BoatY;

            switch (key)
            {
                case ConsoleKey.A:
                case ConsoleKey.LeftArrow:
                    _BoatX--;
                    if (_BoatX < 0)
                    {
                        _BoatX = Console.WindowWidth - 1;
                    }
                    break;

                case ConsoleKey.D:
                case ConsoleKey.RightArrow:
                    _BoatX++;
                    if (_BoatX >= Console.WindowWidth)
                    {
                        _BoatX = 0;
                    }
                    break;

                case ConsoleKey.Spacebar:
                    StartFishing();
                    break;
            }
        }

        public void StartFishing()
        {
            if (!IsFishing)
            {
                IsFishing = true;
                _NetY = _BoatY + 1;
                _NetCounter = 0; // reset for this cast
            }
        }

     
        public bool UpdateFishing(int syncFps) //updates and checks if still fishing in the frame, returns true if yes still fishing and false if not fishing.
        {
            if (!IsFishing)
                return false;
            // return -1 means not fishing
            _NetCounter++;

            // Only move the net every _Net_Speed "ticks"
            if (_NetCounter % _Net_Speed != 0)
                return false;

            // Move net down until just above bottom
            if (_NetY < Console.WindowHeight - 2)
            {
                _NetY++;
                return true;
            }

            // if reel reaches bottom then stop fishing
            IsFishing = false;
            _NetCounter = 0;
            return false;
        }
    }
}