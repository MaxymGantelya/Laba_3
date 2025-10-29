using System;
using System.Collections.Generic;
using System.Linq; // Потрібно для .First

namespace Task_2
{
    // Клас для моделювання мережі
    internal class Network
    {
        // Мережа містить список пристроїв, що можуть підключатися
        private List<IConnectable> devices = new List<IConnectable>();

        public void AddDevice(IConnectable device)
        {
            devices.Add(device);
            // Оскільки device - це також Computer, ми можемо привести тип
            Computer comp = device as Computer;
            if (comp != null)
            {
                Console.WriteLine($"До мережі додано пристрій: {comp.GetType().Name} з IP: {comp.IPAddress}");
            }
        }

        // Моделювання передачі даних
        public void SimulateDataTransfer(string sourceIP, string targetIP, string data)
        {
            // Знаходимо відправника і отримувача за їх IP
            IConnectable sourceDevice = devices.FirstOrDefault(d => (d as Computer).IPAddress == sourceIP);
            IConnectable targetDevice = devices.FirstOrDefault(d => (d as Computer).IPAddress == targetIP);

            if (sourceDevice != null && targetDevice != null)
            {
                Console.WriteLine("\n--- Моделювання передачі даних ---");
                // Приводимо типи назад до Computer, щоб отримати IP для логування
                Computer sourceComp = sourceDevice as Computer;
                Computer targetComp = targetDevice as Computer;

                sourceDevice.Connect(targetComp); // 1. Підключення
                sourceDevice.SendData(targetComp, data); // 2. Відправка
                targetDevice.ReceiveData(data, sourceComp); // 3. Отримання
                sourceDevice.Disconnect(targetComp); // 4. Відключення
            }
            else
            {
                Console.WriteLine("Помилка: Відправника або Отримувача не знайдено в мережі.");
            }
        }
    }
}