using System;
using System.Collections.Generic;

namespace Task_1
{
    // Клас для моделювання взаємодії
    internal class Ecosystem
    {
        // Екосистема містить список всіх організмів
        private List<LivingOrganism> organisms = new List<LivingOrganism>();

        public void AddOrganism(LivingOrganism organism)
        {
            organisms.Add(organism);
            Console.WriteLine($"До екосистеми додано: {organism.GetType().Name}");
        }

        // Імітація одного "дня" в екосистемі
        public void SimulateDay()
        {
            Console.WriteLine("\n--- Починається новий день в екосистемі ---");
            Animal predator = null;
            Plant plant = null;

            // Шукаємо першого хижака і першу рослину для взаємодії
            foreach (var org in organisms)
            {
                if (org is Animal ani && predator == null)
                {
                    predator = ani; // Знайшли хижака
                }
                if (org is Plant pl && plant == null)
                {
                    plant = pl; // Знайшли рослину
                }
            }

            // Моделюємо взаємодію: хижак полює на рослину (травоїдний)
            if (predator != null && plant != null)
            {
                predator.Hunt(plant); // Тварина "полює" на рослину (їсть її)
            }

            // Всі організми ростуть і розмножуються
            foreach (var org in organisms)
            {
                if (org.IsAlive)
                {
                    org.Grow(); // Всі ростуть

                    // Якщо організм може розмножуватись, він це робить
                    if (org is IReproducible reproducibleOrg)
                    {
                        reproducibleOrg.Reproduce();
                    }
                }
            }
        }
    }
}