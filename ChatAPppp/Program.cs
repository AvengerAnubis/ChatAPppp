namespace ChatAPppp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IP: ");
            string ip = Console.ReadLine();
            //string ip = "127.0.0.1";

            Console.WriteLine("Port: ");
            int port = int.Parse(Console.ReadLine());
            //int port = 60000;

            bool isConnect = ChatClient.Instance.Connect(ip, port);
            if (isConnect )
            {
                ChatClient.Instance.MessageReceived += OnMessageReceived;

                while(true)
                {
                    ChatClient.Instance.SendMessage(Console.ReadLine());
                }
            }
        }

        private static void OnMessageReceived(string msg)
        {
            Console.WriteLine(msg);
        }
    }
}
