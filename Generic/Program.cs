using System.Collections.Generic;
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

    #region Q14
    //Q14: Write a SafeList<T> that returns default when the index is invalid
    class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default(T);

            return items[index];
        }
    }

    #endregion

    #region Q15
    //Q15: What is covariance? Explain the 'out' keyword.
    //Covariance allows using a more derived type instead of a less derived type
    //The out keyword is used in generic interfaces and delegates to allow this conversion

    interface IProducer<out T>
    {
        T Get();
    }

    #endregion

    #region Q16
    //Q16: What is contravariance? Explain the 'in' keyword
    //Contravariance allows using a less derived type instead of a more derived type
    //The in keyword is used in generic interfaces and delegates to allow this conversion

    interface IConsumer<in T>
    {
        void Set(T item);
    }
    #endregion

    #region Q17
    //Q17: What is the difference between covariance and contravariance?
    //Covariance uses the out keyword and allows converting from a more derived type to a less derived type.
    //Contravariance uses the in keyword and allows converting from a less derived type to a more derived type
    #endregion

    #region Q18
    //Q18: How do static members work in generic types?
    //Static members in generic classes belong to the type itself, not to objects
    //Each closed generic type has its own separate static members
    class Counter<T>
    {
        public static int Count = 0;
    }
    #endregion


    #region Q19
    //Q19: How can you inherit from a generic class?
    //A class can inherit from a generic class by specifying the type parameter when inheriting
    class BaseClass<T>
    {
        public T Value;
    }

    class DerivedClass : BaseClass<int>
    {
    }
    #endregion
    #region Q20
    //Q20: Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support

    class Cache<TKey, TValue>
    {
        private Dictionary<TKey, (TValue Value, DateTime Expiry)> items
            = new Dictionary<TKey, (TValue, DateTime)>();

        public void Add(TKey key, TValue value, int seconds)
        {
            items[key] = (value, DateTime.Now.AddSeconds(seconds));
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
                return items[key].Value;

            return default(TValue);
        }

        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.ContainsKey(key))
                return false;

            if (DateTime.Now > items[key].Expiry)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
    #endregion
}
