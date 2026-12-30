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


        #region Q13
        //Q13: What does the 'default' keyword do in generics?
        //The default keyword returns the default value of a type. For example, 0 for int and null for reference types
        static T GetDefault<T>()
        {
            return default(T);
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


    #region Q7
    //Q7: What is the 'struct' constraint? Write an example.
    //The struct constraint specifies that the type parameter must be a value type, such as int, double, or bool.
    class MyClass<T> where T : struct
    {
        public T Value;
    }

    #endregion

    #region Q8
    //Q8: What is the 'class' constraint? Write an example.
    //The class constraint specifies that the type parameter must be a reference type, such as string or a class

    class MyClass2<T> where T : class
    {
        public T Value;
    }
    #endregion

    #region Q9
    //Q9: What is the 'new()' constraint? Write an example.
    //The new() constraint specifies that the type parameter must have a public parameterless constructor.
    class MyClass3<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }


    #endregion

    #region Q10
    //Q10: What is the interface constraint? Write an example.
    //An interface constraint specifies that the type parameter must implement a specific interface.

    interface ITest
    {
        void Display();
    }

    class MyClass4<T> where T : ITest
    {
        public T Value;
    }
    #endregion


    #region Q11
    //Q11: What is the base class constraint? Write an example
    //base class constraint specifies that the type parameter must inherit from a specific base class

    class Animal
    {
    }

    class MyClass5<T> where T : Animal
    {
        public T Value;
    }
    #endregion

    #region Q12
    //Q12: How do you apply multiple constraints? Write an example
    //Multiple constraints mean applying more than one condition to a generic type parameter
    class MyClass6<T> where T : class, ITest, new()
    {
        public T Value;
    }

    #endregion



    }
