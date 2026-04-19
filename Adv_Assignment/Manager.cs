using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_Assignment
{
    public class Manager<T>
     where T : class, IPrintable, new()
    {
        public T CreateAndPrint()
        {
            T obj = new T(); // بسبب new()
            obj.Print();     // بسبب IPrintable
            return obj;
        }
    }
}
