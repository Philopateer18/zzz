using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_Assignment
{
    internal class Utilities
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }



        public static T FindMaxValue<T>(T[] arr) where T : IComparable<T>
        {
            T max = arr[0];

            foreach (var item in arr)
            {
                //if (item > max)
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;

        }

        public interface IRepository<T>
        {
            T Get(int id);
            List<T> GetAll();

            void Add(T item);
            void Update(T item);
            void Delete(T item);
        }


        public class ValueContainer<T> where T : struct
        {
            public T Value { get; set; }

            public ValueContainer(T value)
            {
                Value = value;
            }

            public void Print()
            {
                Console.WriteLine(Value);
            }
        }


        public class ReferenceContainer<T> where T : class
        {
            public T Value { get; set; }

            public ReferenceContainer(T value)
            {
                Value = value;
            }

            public void Print()
            {
                if (Value != null)
                    Console.WriteLine(Value.ToString());
                else
                    Console.WriteLine("Value is null");
            }
        }
    }
}
