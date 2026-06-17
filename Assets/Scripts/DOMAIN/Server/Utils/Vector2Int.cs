namespace Assets.Scripts.DOMAIN.Server.Utils
{
    public struct Vector2Int
    {
        private int _x;
        private int _y;

        public int x 
        { 
            get { return _x; } 
            set { _x = value; }
        }

        public int y
        {
            get { return _y; }
            set { _y = value; }
        }

        public Vector2Int(int x, int y)
        {
            _x = x;
            _y = y;
        }
    }
}
