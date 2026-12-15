namespace AocHelper;

public static class TupleExt
{
    extension(ValueTuple<int, int> tuple)
    {
        public (int r, int c) Above()
        {
            tuple.Item1--;
            return tuple;
        }

        public (int r, int c) Below()
        {
            tuple.Item1++;
            return tuple;
        }

        public (int r, int c) Right()
        {
            tuple.Item2++;
            return tuple;
        }

        public (int r, int c) Left()
        {
            tuple.Item2--;
            return tuple;
        }

        public (int r, int c) Add((int dr, int dc) other)
        {
            return (tuple.Item1 + other.dr, tuple.Item2 + other.dc);
        }
    }
}