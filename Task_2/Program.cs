using System;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Створюємо мережу
            Network myNetwork = new Network();

            // 2. Створюємо пристрої
            Server fileServer = new Server("192.168.1.1", 300, "Linux", 50);
            Workstation userPC = new Workstation("192.168.1.10", 150, "Windows 11", "vmalas");
            Router mainRouter = new Router("192.168.1.254", 50, "RouterOS", 8);

            // 3. Додаємо пристрої до мережі
            myNetwork.AddDevice(fileServer);
            myNetwork.AddDevice(userPC);
            myNetwork.AddDevice(mainRouter);

            // 4. Моделюємо взаємодію:
            // Робоча станція надсилає запит на сервер
            myNetwork.SimulateDataTransfer("192.168.1.10", "192.168.1.1", "Get file: report.docx");

            // Сервер надсилає відповідь робочій станції
            myNetwork.SimulateDataTransfer("192.168.1.1", "192.168.1.10", "[вміст файлу report.docx]");

            Console.ReadKey();
        }
    }
}