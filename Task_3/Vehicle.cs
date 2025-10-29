using System;

namespace Task_3
{
    // Базовий абстрактний клас для всіх ТЗ
    internal abstract class Vehicle : IDriveable
    {
        public double MaxSpeed { get; protected set; }
        public double CurrentSpeed { get; protected set; }
        public string Type { get; protected set; }

        public Vehicle(double maxSpeed, string type)
        {
            MaxSpeed = maxSpeed;
            Type = type;
            CurrentSpeed = 0; // Початково стоїть
        }

        public virtual void Move()
        {
            CurrentSpeed = MaxSpeed;
            Console.WriteLine($"{Type} починає рух зі швидкістю {CurrentSpeed} км/год.");
        }

        public void Stop()
        {
            CurrentSpeed = 0;
            Console.WriteLine($"{Type} зупиняється.");
        }

        public double GetCurrentSpeed()
        {
            return CurrentSpeed;
        }

        // Унікальний метод для цього класу
        public abstract void AdjustSpeed(double factor); 
    }
}