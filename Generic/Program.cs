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

}
