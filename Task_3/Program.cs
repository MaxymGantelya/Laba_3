using System;

namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Створюємо дорогу
            Road mainStreet = new Road(length: 10, lanes: 2);

            // 2. Створюємо симулятор
            TrafficSimulator simulator = new TrafficSimulator(mainStreet);

            // 3. Створюємо та додаємо ТЗ
            Car car1 = new Car();
            Truck truck1 = new Truck();
            Car car2 = new Car();

            simulator.AddVehicle(car1);
            simulator.AddVehicle(truck1);

            // 4. Запускаємо симуляцію (трафік невеликий)
            simulator.SimulateMovement();

            // 5. Додаємо ще авто, створюючи затор
            simulator.AddVehicle(car2);
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car()); // 10 авто
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car());
            simulator.AddVehicle(new Car()); // 20 авто = 100% затор

            // 6. Запускаємо симуляцію (сильний затор)
            simulator.SimulateMovement();

            Console.ReadKey();
        }
    }
}