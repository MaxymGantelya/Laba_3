using System;

namespace Task_1
{
    // Мікроорганізм: наслідує організм, реалізує розмноження
    internal class Microorganism : LivingOrganism, IReproducible
    {
        public string MicrobeType { get; set; } // Унікальна характеристика

        public Microorganism(int energy, int age, double size, string microbeType)
            : base(energy, age, size)
        {
            MicrobeType = microbeType;
        }

        public override void Grow()
        {
            Size += 0.1;
            Energy -= 1;
            // Console.WriteLine($"Мікроб {MicrobeType} росте.");
        }

        public void Reproduce()
        {
            if (Energy > 5)
            {
                Energy -= 2;
                Console.WriteLine($"Мікроб {MicrobeType} розмножився (поділ).");
            }
        }
    }
}