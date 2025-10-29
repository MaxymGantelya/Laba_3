namespace Task_2
{
    // Базовий клас
    internal class Computer
    {
        public string IPAddress { get; set; }
        public int Power { get; set; } // Потужність, Вт
        public string OS { get; set; } // Тип ОС

        public Computer(string ipAddress, int power, string os)
        {
            IPAddress = ipAddress;
            Power = power;
            OS = os;
        }
    }
}