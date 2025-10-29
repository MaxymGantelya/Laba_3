using System;

namespace Task_3
{
    // Спадкоємний клас
    internal class Truck : Vehicle
    {
        public Truck() : base(60, "Вантажівка") { }

        public override void AdjustSpeed(double factor)
        {
            CurrentSpeed = MaxSpeed * factor;
            Console.WriteLine($"{Type} змінює швидкість на {CurrentSpeed} км/год.");
        }
    }
}