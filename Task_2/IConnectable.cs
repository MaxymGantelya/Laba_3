namespace Task_2
{
    internal interface IConnectable
    {
        void Connect(Computer target);
        void Disconnect(Computer target);
        void SendData(Computer target, string data);
        void ReceiveData(string data, Computer source);
    }
}