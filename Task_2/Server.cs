using System;

namespace Task_2
{
    // Сервер: наслідує Комп'ютер, реалізує IConnectable
    internal class Server : Computer, IConnectable
    {
        public int StorageCapacityTB { get; set; } // Унікальна властивість

        public Server(string ipAddress, int power, string os, int storageCapacityTB)
            : base(ipAddress, power, os)
        {
            StorageCapacityTB = storageCapacityTB;
        }

        public void Connect(Computer target)
        {
            Console.WriteLine($"Сервер {IPAddress} з'єднується з {target.IPAddress}...");
        }

        public void Disconnect(Computer target)
        {
            Console.WriteLine($"Сервер {IPAddress} від'єднується від {target.IPAddress}.");
        }

        public void SendData(Computer target, string data)
        {
            Console.WriteLine($"Сервер {IPAddress} відправляє дані '{data}' на {target.IPAddress}.");
            
        }

        public void ReceiveData(string data, Computer source)
        {
            Console.WriteLine($"Сервер {IPAddress} отримав дані '{data}' від {source.IPAddress}.");
        }
    }
}