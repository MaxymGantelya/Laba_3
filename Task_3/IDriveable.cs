namespace Task_3
{
    internal interface IDriveable
    {
        void Move();
        void Stop();
        double GetCurrentSpeed(); // Додамо метод для отримання поточної швидкості
    }
}