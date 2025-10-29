namespace Task_1
{
    // Базовий (абстрактний) клас
    internal abstract class LivingOrganism
    {
        public int Energy { get; set; }
        public int Age { get; set; }
        public double Size { get; set; }
        public bool IsAlive { get; protected set; } = true;

        public LivingOrganism(int energy, int age, double size)
        {
            Energy = energy;
            Age = age;
            Size = size;
        }

        public abstract void Grow(); // Абстрактний метод, який мають реалізувати спадкоємці
    }
}