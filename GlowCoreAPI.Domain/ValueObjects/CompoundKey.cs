namespace GlowCoreAPI.Domain.ValueObjects
{
    public interface ICompoundKey
    {
        object[] AsObjectArray();

        int Length();

    }

    public class CompoundKey<T1, T2> : Tuple<T1, T2>, ICompoundKey
    {
        public CompoundKey(T1 a, T2 b)
            : base(a, b)
        { }

        public int Length()
        {
            return 2;
        }

        public object[] AsObjectArray() { return new object[] { Item1, Item2 }; }
    }

    public class CompoundKey<T1, T2, T3> : Tuple<T1, T2, T3>, ICompoundKey
    {
        public CompoundKey(T1 a, T2 b, T3 c)
            : base(a, b, c)
        { }

        public int Length()
        {
            return 3;
        }

        public object[] AsObjectArray() { return new object[] { Item1, Item2, Item3 }; }
    }

    public class CompoundKey<T1, T2, T3, T4> : Tuple<T1, T2, T3, T4>, ICompoundKey
    {
        public CompoundKey(T1 a, T2 b, T3 c, T4 d)
            : base(a, b, c, d)
        { }

        public int Length()
        {
            return 4;
        }

        public object[] AsObjectArray() { return new object[] { Item1, Item2, Item3, Item4 }; }
    }

    public class CompoundKey<T1, T2, T3, T4, T5> : Tuple<T1, T2, T3, T4, T5>, ICompoundKey
    {
        public CompoundKey(T1 a, T2 b, T3 c, T4 d, T5 e)
            : base(a, b, c, d, e)
        { }

        public int Length()
        {
            return 5;
        }

        public object[] AsObjectArray() { return new object[] { Item1, Item2, Item3, Item4, Item5 }; }
    }
}
