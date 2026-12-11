using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidprincipleAssementSession3OOD
{
    public class AnimalGame
    {
        private readonly List<Animal> _animals = new();

        public void AddAnimal(Animal animal)
        {
            _animals.Add(animal);
        }

        public void StartGame()
        {
            foreach (var animal in _animals)
            {
                animal.MakeSound();
                animal.Move();
            }
        }

        public void DisplayAnimals()
        {
            foreach (var animal in _animals)
            {
                Console.WriteLine(animal.Name);
            }
        }
    }
}
