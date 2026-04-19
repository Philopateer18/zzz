using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_Assignment
{
    public class AnimalHandler<T> where T : Animal
    {
        public void Show(T animal)
        {
            Console.WriteLine(animal.Name);
            animal.Speak();
        }
    }
}
