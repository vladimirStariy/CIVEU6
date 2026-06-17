namespace Assets.Scripts.DOMAIN.Server.Utils
{
    public struct Vector3
    {
        private float _x;
        private float _y;
        private float _z;

        public float x
        {
            get { return _x; }
            set { _x = value; }
        }

        public float y
        {
            get { return _y; }
            set { _y = value; }
        }

        public float z
        {
            get { return _z; }
            set { _z = value; }
        }

        public Vector3(float x, float z, float y)
        {
            _x = x;
            _y = y;
            _z = z;
        }
    }
}
