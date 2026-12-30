namespace Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Q1: What is a generic class? Why use generics?
            //A generic class is a class that can work with different data types using a type parameter like T
            // Reuse the same code and to avoid code duplication and to provide type safety

            #endregion

            
        }
        #region Q4
        //Q4: What is a generic method? Write Swap<T> method
        // generic method is a method that can work with different data types using a type parameter.
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }


        #endregion

        #region Q5
        //Q5: Write a generic method FindMax<T> that finds maximum value
        static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            if (a.CompareTo(b) > 0)
                return a;
            else
                return b;
        }


        #endregion


    }


    #region Q2
    //Q2: Write a generic class Container<T> with Add and Get methods.
    class Container<T>
    {
        private T item;

        public void Add(T value)
        {
            item = value;
        }

        public T Get()
        {
            return item;
        }



    }
    #endregion

    #region Q3
    //Q3:What are multiple type parameters? Write Pair<TKey,TValue>
    //Multiple type parameters mean using more than one type parameter in a generic class.
    class Pair<TKey, TValue>
    {
        public TKey Key;
        public TValue Value;

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
    #endregion

    #region Q6
    //Q6: What is a generic interface? Write IRepository<T>.
    interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
    }
    #endregion





}
