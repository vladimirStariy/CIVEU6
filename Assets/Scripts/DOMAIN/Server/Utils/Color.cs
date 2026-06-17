namespace Assets.Scripts.DOMAIN.Server.Utils
{
    public struct Color
    {
        private float _r;
        private float _g;
        private float _b;
        private float _a;

        public Color(float r, float g, float b, float a)
        {
            _r = r;
            _g = g;
            _b = b;
            _a = a;
        }

        public float r
        {
            get { return _r; }
            set { _r = value; }
        }

        public float g
        {
            get { return _g; }
            set { _g = value; }
        }

        public float b
        {
            get { return _b; }
            set { _b = value; }
        }

        public float a
        {
            get { return _a; }
            set { _a = value; }
        }
    }
}
