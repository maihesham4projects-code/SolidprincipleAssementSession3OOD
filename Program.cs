namespace SolidprincipleAssementSession3OOD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var game = new AnimalGame();

            game.AddAnimal(new Animal("Dog",15));
            game.AddAnimal(new Animal("Cat", 1));
            game.AddAnimal(new Animal("Lion", 1));
            game.AddAnimal(new Animal("Eagle", 1));
            game.AddAnimal(new Animal("Fish", 1));

            game.DisplayAnimals();
            game.StartGame();
        }
    }
}
