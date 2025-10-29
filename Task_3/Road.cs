namespace Task_3
{
    internal class Road
    {
        public double Length { get; set; }
        public int Lanes { get; set; }
        public int CurrentTraffic { get; set; } // Кількість авто на дорозі

        public Road(double length, int lanes)
        {
            Length = length;
            Lanes = lanes;
            CurrentTraffic = 0;
        }

        
        public double GetTrafficJamFactor()
        {
            // Умовна логіка: 10 авто на 1 смугу = 100% затор
            double capacityPerLane = 10.0;
            double totalCapacity = Lanes * capacityPerLane;
            double jamLevel = CurrentTraffic / totalCapacity;

            if (jamLevel > 1.0) jamLevel = 1.0; // Не може бути більше 100%

            
            return 1.0 - (jamLevel * 0.9);
        }
    }
}