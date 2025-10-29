using System;
using System.Collections.Generic;

namespace Task_3
{
    // Клас, що імітує рух
    internal class TrafficSimulator
    {
        private Road _road;
        private List<Vehicle> _vehicles = new List<Vehicle>();

        public TrafficSimulator(Road road)
        {
            _road = road;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
            _road.CurrentTraffic = _vehicles.Count; // Оновлюємо трафік
            Console.WriteLine($"На дорогу виїхав: {vehicle.Type}. Авто на дорозі: {_road.CurrentTraffic}");
        }

        // Імітація руху та зміни руху
        public void SimulateMovement()
        {
            Console.WriteLine("\n--- Симуляція руху ---");
            // 1. Отримуємо фактор завантаженості дороги
            double trafficFactor = _road.GetTrafficJamFactor();
            Console.WriteLine($"Поточний фактор завантаженості: {trafficFactor:F2}");

            // 2. Кожен ТЗ змінює швидкість залежно від дороги
            foreach (var vehicle in _vehicles)
            {
                if (trafficFactor < 0.3) // Якщо сильний затор
                {
                    vehicle.Stop();
                }
                else
                {
                    // Якщо ТЗ стоїть, він починає рух
                    if (vehicle.GetCurrentSpeed() == 0)
                    {
                        vehicle.Move();
                    }
                    // Коригуємо швидкість відповідно до трафіку
                    vehicle.AdjustSpeed(trafficFactor);
                }
            }
        }
    }
}