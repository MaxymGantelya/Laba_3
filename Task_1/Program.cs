using System;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Створюємо екосистему
            Ecosystem forest = new Ecosystem();

            // 2. Створюємо та додаємо організми
            Plant oak = new Plant(100, 5, 10.0, "Дуб");
            Animal wolf = new Animal(80, 2, 15.0, "Вовк");
            Microorganism bacteria = new Microorganism(10, 0, 0.1, "E. coli");

            forest.AddOrganism(oak);
            forest.AddOrganism(wolf);
            forest.AddOrganism(bacteria);

            // 3. Моделюємо кілька днів
            forest.SimulateDay();
            forest.SimulateDay();

            Console.ReadKey();
        }
    }
}