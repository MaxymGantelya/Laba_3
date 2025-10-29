using System;

namespace Task_1
{
    // Тварина: наслідує організм, реалізує розмноження І полювання
    internal class Animal : LivingOrganism, IReproducible, IPredator
    {
        public string Species { get; set; } // Унікальна характеристика

        public Animal(int energy, int age, double size, string species)
            : base(energy, age, size)
        {
            Species = species;
        }

        public override void Grow()
        {
            Size += 1.0;
            Energy -= 5; // Тварини витрачають енергію на ріст
            Console.WriteLine($"Тварина {Species} росте. Розмір: {Size}, Енергія: {Energy}");
        }

        public void Reproduce()
        {
            if (Energy > 50)
            {
                Energy -= 25;
                Console.WriteLine($"Тварина {Species} розмножилась!");
            }
        }

        public void Hunt(LivingOrganism prey)
        {
            // Хижак може полювати лише якщо жертва жива
            if (prey.IsAlive)
            {
                Console.WriteLine($"Тварина {Species} полює на {prey.GetType().Name}...");
                // (Спрощена логіка: полювання завжди успішне)
                this.Energy += prey.Energy; // Хижак отримує енергію
                // prey.IsAlive = false; // Жертва гине (ускладнення логіки)
                Console.WriteLine($"{Species} з'їв жертву і отримав {prey.Energy} енергії.");
            }
        }
    }
}