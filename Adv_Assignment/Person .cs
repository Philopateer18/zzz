using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_Assignment
{
    internal class Person : IParsable
    {
        public string Name { get; set; }

        public Person() { }

        public void Print()
        {
            Console.WriteLine(Name);
        }
    }


}
