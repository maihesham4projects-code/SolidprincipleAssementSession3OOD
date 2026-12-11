using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidprincipleAssementSession3OOD
{
    public class Animal
    {
        public string Name { get; set; }
        public double Age { get; set; }
       

        public Animal(string name,double ago)
        {
            Name = name;
            Age = ago;
        }
        public  void Eat()
        {
            Console.WriteLine("Animal is eating!");
        }
        public void MakeSound()
        {
            if (Name == "Dog")
                Console.WriteLine("Woof!");

            else if (Name == "Cat")
                Console.WriteLine("Meow!");

            else if (Name == "Lion")
                Console.WriteLine("Roar!");

            else if (Name == "Eagle ")
                Console.WriteLine("Tweet!");
        }

        public void Move()
        {
            if (Name == "Dog")
                Console.WriteLine("Dog is running");

            else if (Name == "Eagle ")
                Console.WriteLine("Eagle  is flying");

            else if (Name == "Fish")
                Console.WriteLine("Fish is swimming");
        }
    }
}
