using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Laba1
{
    public static class PCScanner
    {
        public static string MAC { get; set; }
        public static string PCName { get; set; }
       
        static PCScanner() => Update();

        public static void Update() 
        {
            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (var netInterface in networkInterfaces)
            {
                if (netInterface.Name.Contains("Беспроводная сеть"))
                {
                    FindMAC(netInterface);
                }
            }
        }

        static void FindMAC(NetworkInterface networkInterface)
        {
            byte[] bytes = networkInterface.GetPhysicalAddress().GetAddressBytes();
            MAC = string.Join(":", bytes.Select(x => x.ToString("X2")));
        }
    }
}
