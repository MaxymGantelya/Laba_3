using System;

namespace Task_1
{
    // Рослина: наслідує організм, реалізує розмноження
    internal class Plant : LivingOrganism, IReproducible
    {
        public string PlantType { get; set; } // Унікальна характеристика

        public Plant(int energy, int age, double size, string plantType)
            : base(energy, age, size)
        {
            PlantType = plantType;
        }

        public override void Grow()
        {
            Size += 0.5; // Рослини ростуть
            Energy += 5; //... і отримують енергію (фотосинтез)
            Console.WriteLine($"Рослина {PlantType} росте. Розмір: {Size}, Енергія: {Energy}");
        }

        public void Reproduce()
        {
            if (Energy > 20)
            {
                Energy -= 10;
                Console.WriteLine($"Рослина {PlantType} розмножилась!");
            }
        }
    }
}