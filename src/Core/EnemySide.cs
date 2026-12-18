namespace CardDowngrade
{
    public static class EnemySide
    {
        public const int None = 0;
        public const int Left = 1;
        public const int Right = 2;

        public static int Decide(bool selfLeft, bool selfRight)
        {
            if (selfLeft && !selfRight) return Right;
            if (selfRight && !selfLeft) return Left;
            return None;
        }
    }
}
