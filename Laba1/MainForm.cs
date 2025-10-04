using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Laba1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            StatusBox.Text = "Состояние: Не сделано.";
            SetStatusColor(Color.Red);

            InfoListView.View = View.Details;
            InfoListView.Columns.Add("IP-адрес", 200);
            InfoListView.Columns.Add("MAC-адрес", 200);
        }

        private async void ScanBtn_Click(object sender, EventArgs e)
        {
            StatusBox.Text = "Состояние: В ожидании.";
            SetStatusColor(Color.Orange);

            SetWaitingState(true);
            await ScanNetwork();
            SetWaitingState(false); 
            StatusBox.Text = "Состояние: Сделано.";
            SetStatusColor(Color.Green);
            DisplayPCInfo();
        }

        private void SetStatusColor(Color color)
        {
            StatusBox.SelectionStart = 11;
            StatusBox.SelectionLength = 11;
            StatusBox.SelectionColor = color;
        }

        private async Task ScanNetwork()
        {
            InfoListView.Items.Clear();
            string localIp = GetLocalIPAddress(out string subnetMask);
            if (string.IsNullOrEmpty(localIp) || string.IsNullOrEmpty(subnetMask))
            {
                MessageBox.Show("Не удалось определить локальный IP-адрес или маску подсети.");
                return;
            }

            List<string> addresses = GetSubnetIPs(localIp, subnetMask);
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };
            if (Parallel.ForEach(addresses, parallelOptions, ip => PingHost(ip)).IsCompleted) {
                ParseARPTable(localIp);
            }
        }


        private string GetLocalIPAddress(out string subnetMask)
        {
            subnetMask = "";

            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
            foreach (var netInterface in networkInterfaces)
            {
                if (netInterface.OperationalStatus == OperationalStatus.Up && netInterface.Name.Contains("Беспроводная сеть"))
                {
                    var ipProperties = netInterface.GetIPProperties();
                    foreach (var address in ipProperties.UnicastAddresses)
                    {
                        if (address.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            subnetMask = address.IPv4Mask.ToString();
                            return address.Address.ToString();
                        }
                    }
                }
            }
            return "";
        }

        private List<string> GetSubnetIPs(string ip, string mask)
        {
            var ipBytes = ip.Split('.').Select(byte.Parse).ToArray();
            var maskBytes = mask.Split('.').Select(byte.Parse).ToArray();
            var networkBytes = ipBytes.Zip(maskBytes, (ipPart, maskPart) => (byte)(ipPart & maskPart)).ToArray();

            int hostBits = maskBytes.Count(b => b == 255);
            int maxHosts = (int)Math.Pow(2, (4 - hostBits) * 8) - 2;
            
            List<string> addresses = new List<string>();
            for (int i = 1; i <= maxHosts; i++)
            {
                var newIp = string.Join(".", networkBytes.Take(3)) + "." + (networkBytes[3] + i);
                addresses.Add(newIp);
            }
            return addresses;
        }

        private async void PingHost(string ipAddress)
        {
            using (Ping ping = new Ping())
            {
                PingReply reply = await ping.SendPingAsync(ipAddress, 1000);    
            }
        }

        private void ParseARPTable(string baseIpAddress)
        {
            string output = RunCommand("arp", "-a");
            MatchCollection matches = Regex.Matches(output, @"([0-9.]+)[ ]+([0-9A-Fa-f-]{17})");

            string[] baseIpParts = baseIpAddress.Split('.').Take(3).ToArray();

            foreach (Match match in matches)
            {
                string arpIp = match.Groups[1].Value;
                string macAddress = match.Groups[2].Value.ToUpper().Replace("-", ":");

                if (macAddress == "FF:FF:FF:FF:FF:FF")
                {
                    continue;
                }

                string[] arpIpParts = arpIp.Split('.').Take(3).ToArray();

                if (baseIpParts.SequenceEqual(arpIpParts))
                {
                    Invoke(new Action(() =>
                    {
                        var item = new ListViewItem(new[] { arpIp, macAddress });
                        InfoListView.Items.Add(item);
                    }));
                }
            }
        }

        private string RunCommand(string command, string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process process = Process.Start(psi);
            return process.StandardOutput.ReadToEnd();
        }

        private void SetWaitingState(bool isWaiting)
        {
            if (isWaiting)
            {
                loadPictureBox.Visible = true;
                StatusBox.Text = "Состояние: В ожидании.";
                SetStatusColor(Color.Orange);
            }
            else
            {
                loadPictureBox.Visible = false;
                StatusBox.Text = "Состояние: Завершено.";
                SetStatusColor(Color.Green);
            }
        }

        private void DisplayPCInfo()
        {
            MACLabel.Text = $"MAC-адрес: {PCScanner.MAC}";
            string localIp = GetLocalIPAddress(out string subnetMask);
            IPLabel.Text = $"IP-адрес: {localIp}";
            SubnetLabel.Text = $"Маска подсети: {subnetMask}";
        }
    }
}
