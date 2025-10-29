using System;

namespace Task_2
{
    // Робоча станція: наслідує Комп'ютер, реалізує IConnectable
    internal class Workstation : Computer, IConnectable
    {
        public string UserName { get; set; } // Унікальна властивість

        public Workstation(string ipAddress, int power, string os, string userName)
            : base(ipAddress, power, os)
        {
            UserName = userName;
        }

        public void Connect(Computer target)
        {
            Console.WriteLine($"Станція {UserName} ({IPAddress}) з'єднується з {target.IPAddress}...");
        }

        public void Disconnect(Computer target)
        {
            Console.WriteLine($"Станція {UserName} ({IPAddress}) від'єднується від {target.IPAddress}.");
        }

        public void SendData(Computer target, string data)
        {
            Console.WriteLine($"Станція {UserName} ({IPAddress}) відправляє дані '{data}' на {target.IPAddress}.");
        }

        public void ReceiveData(string data, Computer source)
        {
            Console.WriteLine($"Станція {UserName} ({IPAddress}) отримала дані '{data}' від {source.IPAddress}.");
        }
    }
}