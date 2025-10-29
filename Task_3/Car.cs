using System;

namespace Task_3
{
    // Спадкоємний клас
    internal class Car : Vehicle
    {
        public Car() : base(90, "Легковий автомобіль") { }

        public override void AdjustSpeed(double factor)
        {
            CurrentSpeed = MaxSpeed * factor;
            Console.WriteLine($"{Type} змінює швидкість на {CurrentSpeed} км/год.");
        }
    }
}