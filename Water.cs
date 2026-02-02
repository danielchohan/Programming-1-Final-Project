using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1FishingGame
{
    internal class Water
    {
        //Backing Fields
        private int _WaterLineY;
        
        //properties
        public int WaterLineY 
        {
            get 
            {
                return _WaterLineY; 
            } 
        }
        public readonly static char WaterSymbol = '~';

        //Constructor
        public Water(int y)
        {
            _WaterLineY = y;
        }
    }
}
