using System;

namespace Task_2
{
    // Маршрутизатор: наслідує Комп'ютер, реалізує IConnectable
    internal class Router : Computer, IConnectable
    {
        public int PortCount { get; set; } // Унікальна властивість

        public Router(string ipAddress, int power, string os, int portCount)
            : base(ipAddress, power, os)
        {
            PortCount = portCount;
        }

        // (Методи інтерфейсу реалізовані, але роутер зазвичай не є
        // кінцевою точкою відправки, а перенаправляє дані.
        // Для спрощення, він діє як звичайний вузол.)

        public void Connect(Computer target)
        {
            Console.WriteLine($"Маршрутизатор {IPAddress} встановлює з'єднання з {target.IPAddress}...");
        }

        public void Disconnect(Computer target)
        {
            Console.WriteLine($"Маршрутизатор {IPAddress} розриває з'єднання з {target.IPAddress}.");
        }

        public void SendData(Computer target, string data)
        {
            Console.WriteLine($"Маршрутизатор {IPAddress} перенаправляє дані '{data}' до {target.IPAddress}.");
        }

        public void ReceiveData(string data, Computer source)
        {
            Console.WriteLine($"Маршрутизатор {IPAddress} отримав дані '{data}' від {source.IPAddress} для подальшої маршрутизації.");
        }
    }
}