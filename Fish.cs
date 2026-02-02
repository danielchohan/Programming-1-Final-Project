namespace P1FishingGame
{
    internal class Fish
    {
        //backing fields 
        private int _FishX;
        private int _FishY;
        private int _SYNC_FISH = 50;
        // Random for movement
        private static readonly Random rand = new Random();

        public static readonly string[] FishSymbols =
        {
        "🐟",
        "🐠",
        "🐡",
        "🦈",
        "🐬",
        "🐳",
        "🦑",
        "🐙",
        "🦐",
        "🦀",
        "🐋",
        "🐚"
        };

        //Properties
        public int FishX => _FishX;
        public int FishY => _FishY;

        public int OldFishX
        {
            get; private set; 
        }
        public int OldFishY
        {
            get; private set; 
        }

        public bool IsAlive 
        {
            get; set; 
        } = true;
        public string FishSymbol 
        {
            get; private set; 
        }



        //Constructor
        public Fish(int dFishX, int dFishY, string dSymbol)
        {
            _FishX = dFishX;
            _FishY = dFishY;
            IsAlive = true;
            FishSymbol = dSymbol;
            OldFishX = _FishX;
            OldFishY = _FishY;
        }

        public void MoveFish(int SYNC_FPS, int WaterLineY)
        {
            if (!IsAlive) //if the fish isn't alive it will skip this fish instance otherwise it will continue on in the method and move
            {
                return;
            }

            if (SYNC_FPS % _SYNC_FISH != 0)
            {
                return;
            }

            int FishOffsetX, FishOffsetY;

            OldFishX = _FishX;
            OldFishY = _FishY;

            FishOffsetX = rand.Next(-1, 2);
            FishOffsetY = rand.Next(-1, 2);

            _FishX += FishOffsetX;
            _FishY += FishOffsetY;

            // Boundary checking to keep fish on screen
            if (_FishX < 0) _FishX = 0;
            if (_FishX >= Console.WindowWidth) _FishX = Console.WindowWidth - 1;

            // Keep fish below waterline and above bottom of screen
            if (_FishY <= WaterLineY) _FishY = WaterLineY + 1;
            if (_FishY >= Console.WindowHeight - 1) _FishY = Console.WindowHeight - 2;
        }

        public void Respawn(int x, int y) // To get the fish to respawn as you catch them
        {
            _FishX = x;
            _FishY = y;
            OldFishX = x;
            OldFishY = y;
            IsAlive = true;
        }
    }
}