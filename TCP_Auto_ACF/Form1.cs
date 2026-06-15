using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NIniFile;

namespace TCP_Auto_ACF
{
    public partial class Form1 : Form
    {
        IniFile ConfigProgram;
        private Dictionary<int, TcpClient> connectedClients = new Dictionary<int, TcpClient>();
        private TcpListener tcpListenerPLC1, tcpListenerPLC2, tcpListenerPLC3, tcpListenerPLC4, tcpListenerRobotGlue, tcpListenerRobotAOI, tcpListenerRobotACF1, tcpListenerRobotACF2;
        private Thread listenThreadPLC1, listenThreadPLC2, listenThreadPLC3, listenThreadPLC4, listenThreadRobotGlue, listenThreadRobotAOI, listenThreadRobotACF1, listenThreadRobotACF2;
        private bool isServerRunning;
        static string Port_PLC1, Port_PLC2, Port_PLC3, Port_PLC4, Port_RobotGlue, Port_RobotAOI, Port_RobotACF1, Port_RobotACF2, Enable_PLC1, Enable_PLC2, Enable_PLC3, Enable_PLC4, Enable_RobotGlue, Enable_RobotAOI, Enable_RobotACF1, Enable_RobotACF2;
        static string DataFromPLC, DataFromRobot, ipPLC, ipRobot;
        static int portPLC, portRobot;
        static bool Robot1NotWorking, Robot2NotWorking, Robot3NotWorking, Robot4NotWorking;

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
            Environment.Exit(1);
        }

        static int chkPortPLC1, chkPortPLC2, chkPortPLC3, chkPortPLC4, chkPortRobotGlue, chkPortRobotAOI, chkPortRobotACF1, chkPortRobotACF2;
        static int SelectPortSend, SelectPortFrom;
        static string RealDataSN, RealDataBoard, ReadlDataTray;
        static string[] dataRobotGlue = new string[10];
        static string[] dataRobotAOI = new string[10];
        static string[] dataRobotACF1 = new string[10];
        static string[] dataRobotACF2 = new string[10];
        static string[] snRobotGlue = new string[10];
        static string[] snRobotAOI = new string[10];
        static string[] snRobotACF1 = new string[10];
        static string[] snRobotACF2 = new string[10];

        public Form1()
        {
            InitializeComponent();
            if (!Directory.Exists("C:\\RobotLOG\\ConfigLog"))
            {
                Directory.CreateDirectory("C:\\RobotLOG\\ConfigLog");
            }

            ConfigProgram = new IniFile("C:\\RobotLOG\\ConfigLog\\config.ini");

            if (!File.Exists("C:\\RobotLOG\\ConfigLog\\config.ini"))
            {
                //ConfigProgram = new IniFile("C:\\RobotLOG\\ConfigLog\\config.ini");
                ConfigProgram.WriteValue("Configuration Client", "Port_PLC1", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_PLC2", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_PLC3", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_PLC4", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_RobotGlue", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_RobotAOI", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_RobotACF1", "");
                ConfigProgram.WriteValue("Configuration Client", "Port_RobotACF2", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_PLC1", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_PLC2", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_PLC3", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_PLC4", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_RobotGlue", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_RobotAOI", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_RobotACF1", "");
                ConfigProgram.WriteValue("Configuration Client", "Enable_RobotACF2", "");
            }
            btnStart.Cursor = Cursors.Hand;
            //btnStop.Cursor = Cursors.No;
            for (int i = 0; i < 10; i++)
            {
                dataRobotGlue[i] = "";
                dataRobotAOI[i] = "";
                dataRobotACF1[i] = "";
                dataRobotACF2[i] = "";
            }
            Robot1NotWorking = true;
            Robot2NotWorking = true;
            Robot3NotWorking = true;
            Robot4NotWorking = true;
            lbStatusServer.Text = "SERVER NOT READY";
            lbStatusServer.ForeColor = Color.Red;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Port_PLC1 = ConfigProgram.GetString("Configuration Client", "Port_PLC1", "");
            Port_PLC2 = ConfigProgram.GetString("Configuration Client", "Port_PLC2", "");
            Port_PLC3 = ConfigProgram.GetString("Configuration Client", "Port_PLC3", "");
            Port_PLC4 = ConfigProgram.GetString("Configuration Client", "Port_PLC4", "");

            Port_RobotGlue = ConfigProgram.GetString("Configuration Client", "Port_RobotGlue", "");
            Port_RobotAOI = ConfigProgram.GetString("Configuration Client", "Port_RobotAOI", "");
            Port_RobotACF1 = ConfigProgram.GetString("Configuration Client", "Port_RobotACF1", "");
            Port_RobotACF2 = ConfigProgram.GetString("Configuration Client", "Port_RobotACF2", "");

            Enable_PLC1 = ConfigProgram.GetString("Configuration Client", "Enable_PLC1", "");
            Enable_PLC2 = ConfigProgram.GetString("Configuration Client", "Enable_PLC2", "");
            Enable_PLC3 = ConfigProgram.GetString("Configuration Client", "Enable_PLC3", "");
            Enable_PLC4 = ConfigProgram.GetString("Configuration Client", "Enable_PLC4", "");

            Enable_RobotGlue = ConfigProgram.GetString("Configuration Client", "Enable_RobotGlue", "");
            Enable_RobotAOI = ConfigProgram.GetString("Configuration Client", "Enable_RobotAOI", "");
            Enable_RobotACF1 = ConfigProgram.GetString("Configuration Client", "Enable_RobotACF1", "");
            Enable_RobotACF2 = ConfigProgram.GetString("Configuration Client", "Enable_RobotACF2", "");

            isServerRunning = true;

            if (Convert.ToInt32(Enable_PLC1) == 1)
            {
                // Initialize the listeners for both ports
                tcpListenerPLC1 = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_PLC1));

                // Start threads to listen for clients on each port
                listenThreadPLC1 = new Thread(new ThreadStart(ListenForClientsPLC1));
                listenThreadPLC1.Start();
                LogMessagePLC1("Server started...");
            }

            if (Convert.ToInt32(Enable_PLC2) == 1)
            {
                tcpListenerPLC2 = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_PLC2));
                listenThreadPLC2 = new Thread(new ThreadStart(ListenForClientsPLC2));
                listenThreadPLC2.Start();
                LogMessagePLC2("Server started...");
            }

            if (Convert.ToInt32(Enable_PLC3) == 1)
            {
                tcpListenerPLC3 = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_PLC3));
                listenThreadPLC3 = new Thread(new ThreadStart(ListenForClientsPLC3));
                listenThreadPLC3.Start();
                LogMessagePLC3("Server started...");
            }

            if (Convert.ToInt32(Enable_PLC4) == 1)
            {
                tcpListenerPLC4 = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_PLC4));
                listenThreadPLC4 = new Thread(new ThreadStart(ListenForClientsPLC4));
                listenThreadPLC4.Start();
                LogMessagePLC4("Server started...");
            }

            if (Convert.ToInt32(Enable_RobotGlue) == 1)
            {
                tcpListenerRobotGlue = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_RobotGlue));
                listenThreadRobotGlue = new Thread(new ThreadStart(ListenForClientsRobotGlue));
                listenThreadRobotGlue.Start();
                LogMessageRobot1("Server started...");
            }

            if (Convert.ToInt32(Enable_RobotAOI) == 1)
            {
                tcpListenerRobotAOI = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_RobotAOI));
                listenThreadRobotAOI = new Thread(new ThreadStart(ListenForClientsRobotAOI));
                listenThreadRobotAOI.Start();
                LogMessageRobot2("Server started...");
            }

            if (Convert.ToInt32(Enable_RobotACF1) == 1)
            {
                tcpListenerRobotACF1 = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_RobotACF1));
                listenThreadRobotACF1 = new Thread(new ThreadStart(ListenForClientsRobotACF1));
                listenThreadRobotACF1.Start();
                LogMessageRobot3("Server started...");
            }

            if (Convert.ToInt32(Enable_RobotACF2) == 1)
            {
                tcpListenerRobotACF2 = new TcpListener(IPAddress.Any, Convert.ToInt32(Port_RobotACF2));
                listenThreadRobotACF2 = new Thread(new ThreadStart(ListenForClientsRobotACF2));
                listenThreadRobotACF2.Start();
                LogMessageRobot4("Server started...");
            }

            btnStart.Enabled = false;
            btnStart.Cursor = Cursors.No;
            btnExit.Cursor = Cursors.Hand;
            lbStatusServer.Text = "SERVER READY";
            lbStatusServer.ForeColor = Color.GreenYellow;
        }

        private void ListenForClientsPLC1()
        {
            try
            {
                tcpListenerPLC1.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerPLC1.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortPLC1 = clientPort;

                        LogMessagePLC1 ($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_PLC1)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusPLC1.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessagePLC1("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessagePLC1("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerPLC1.Stop(); // Ensure listener is stopped
                LogMessagePLC1("Listener for PLC1 stopped.");
                StatusPLC1.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsPLC2()
        {
            try
            {
                tcpListenerPLC2.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerPLC2.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortPLC2 = clientPort;

                        LogMessagePLC2($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_PLC2)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusPLC2.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessagePLC2("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessagePLC2("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerPLC2.Stop(); // Ensure listener is stopped
                LogMessagePLC2("Listener for PLC2 stopped.");
                StatusPLC2.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsPLC3()
        {
            try
            {
                tcpListenerPLC3.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerPLC3.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortPLC3 = clientPort;

                        LogMessagePLC3($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_PLC3)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusPLC3.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessagePLC3("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessagePLC3("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerPLC3.Stop(); // Ensure listener is stopped
                LogMessagePLC3("Listener for PLC3 stopped.");
                StatusPLC3.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsPLC4()
        {
            try
            {
                tcpListenerPLC4.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerPLC4.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortPLC4 = clientPort;

                        LogMessagePLC4($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_PLC4)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusPLC4.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessagePLC4("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessagePLC4("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerPLC4.Stop(); // Ensure listener is stopped
                LogMessagePLC4("Listener for PLC4 stopped.");
                StatusPLC4.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsRobotGlue()
        {
            try
            {
                tcpListenerRobotGlue.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerRobotGlue.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortRobotGlue = clientPort;

                        LogMessageRobot1($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_RobotGlue)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusRobot1.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot1("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessageRobot1("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerRobotGlue.Stop(); // Ensure listener is stopped
                LogMessageRobot1("Listener for RobotGlue stopped.");
                StatusRobot1.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsRobotAOI()
        {
            try
            {
                tcpListenerRobotAOI.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerRobotAOI.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortRobotAOI = clientPort;

                        LogMessageRobot2($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_RobotAOI)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusRobot2.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot2("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessageRobot2("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerRobotAOI.Stop(); // Ensure listener is stopped
                LogMessageRobot2("Listener for RobotAOI stopped.");
                StatusRobot2.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsRobotACF1()
        {
            try
            {
                tcpListenerRobotACF1.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerRobotACF1.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortRobotACF1 = clientPort;

                        LogMessageRobot3($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_RobotACF1)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusRobot3.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot3("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessageRobot3("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerRobotACF1.Stop(); // Ensure listener is stopped
                LogMessageRobot3("Listener for RobotACF1 stopped.");
                StatusRobot3.Image = Properties.Resources.TWRed_1;
            }
        }

        private void ListenForClientsRobotACF2()
        {
            try
            {
                tcpListenerRobotACF2.Start();

                while (isServerRunning)
                {
                    try
                    {
                        // Accept a client connection
                        TcpClient client = tcpListenerRobotACF2.AcceptTcpClient();

                        // Get client's IP address and port
                        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        string clientIP = clientEndPoint.Address.ToString();
                        int clientPort = clientEndPoint.Port;
                        chkPortRobotACF2 = clientPort;

                        LogMessageRobot4($"Client connected: IP {clientIP}, Port {clientPort}");

                        // Add client to the dictionary
                        connectedClients[Convert.ToInt32(Port_RobotACF2)] = client;

                        // Start a thread to handle communication with this client
                        Thread clientThread = new Thread(() => HandleClientComm(client, clientIP, clientPort));
                        clientThread.Start();
                        StatusRobot4.Image = Properties.Resources.TWGreen_1;
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot4("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessageRobot4("Listener exception: " + ex.Message);
            }
            finally
            {
                tcpListenerRobotACF2.Stop(); // Ensure listener is stopped
                LogMessageRobot4("Listener for RobotACF2 stopped.");
                StatusRobot4.Image = Properties.Resources.TWRed_1;
            }
        }

        private void HandleClientComm(TcpClient client, string clientIP, int clientPort)
        {
            NetworkStream clientStream = client.GetStream();
            byte[] message = new byte[4096];
            int bytesRead;

            while (isServerRunning)
            {
                try
                {
                    // Read incoming data
                    bytesRead = clientStream.Read(message, 0, 4096);

                    if (bytesRead == 0)
                    {
                        // The client has disconnected
                        //LogMessage($"Client disconnected: IP {clientIP}, Port {clientPort}");
                        if (clientPort == chkPortPLC1)
                        {
                            LogMessagePLC1($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusPLC1.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortPLC2)
                        {
                            LogMessagePLC2($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusPLC2.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortPLC3)
                        {
                            LogMessagePLC3($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusPLC3.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortPLC4)
                        {
                            LogMessagePLC4($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusPLC4.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortRobotGlue)
                        {
                            LogMessageRobot1($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusRobot1.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortRobotAOI)
                        {
                            LogMessageRobot2($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusRobot2.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortRobotACF1)
                        {
                            LogMessageRobot3($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusRobot3.Image = Properties.Resources.TWRed_1;
                        }
                        if (clientPort == chkPortRobotACF2)
                        {
                            LogMessageRobot4($"Client disconnected: IP {clientIP}, Port {clientPort}");
                            StatusRobot4.Image = Properties.Resources.TWRed_1;
                        }
                        break;
                    }

                    // Convert the data received into a string and log it
                    string receivedMessage = Encoding.ASCII.GetString(message, 0, bytesRead);
                    //LogMessage($"Received from {clientIP}:{clientPort} - {receivedMessage}");

                    if ((clientPort == chkPortPLC1) || (clientPort == chkPortPLC2) || (clientPort == chkPortPLC3) || (clientPort == chkPortPLC4))
                    {
                        ipPLC = clientIP;
                        portPLC = clientPort;
                        DataFromPLC = receivedMessage;
                        ManageDataFromPLC();
                    }
                    else if ((clientPort == chkPortRobotGlue) || (clientPort == chkPortRobotAOI) || (clientPort == chkPortRobotACF1) || (clientPort == chkPortRobotACF2))
                    {
                        ipRobot = clientIP;
                        portRobot = clientPort;
                        DataFromRobot = receivedMessage;
                        ManageDataFromRobot();
                    }
                }
                catch (Exception ex)
                {
                    LogMessagePLC1("Error: " + ex.Message);
                    LogMessagePLC2("Error: " + ex.Message);
                    LogMessagePLC3("Error: " + ex.Message);
                    LogMessagePLC4("Error: " + ex.Message);
                    LogMessageRobot1("Error: " + ex.Message);
                    LogMessageRobot2("Error: " + ex.Message);
                    LogMessageRobot3("Error: " + ex.Message);
                    LogMessageRobot4("Error: " + ex.Message);
                    break;
                }
            }

            client.Close();
        }

        private void ManageDataFromPLC()
        {
            string receivedMessage;
            bool HaveDataInArray = false;

            receivedMessage = DataFromPLC.Replace("\r", "").Replace("\n", "");
            string[] splitText = receivedMessage.Split(',');
            ReadlDataTray = splitText[0];
            if (portPLC == chkPortPLC1)
            {
                LogMessagePLC1($"Received from {ipPLC}:{portPLC} - {receivedMessage}");
                SelectPortSend = Convert.ToInt32(Port_RobotGlue);
                //SelectPortFrom = Convert.ToInt32(Port_PLC1);

                RealDataSN = splitText[1];
                RealDataBoard = "1,1,1,1,1,1";
            }
            else if (portPLC == chkPortPLC2)
            {
                LogMessagePLC2($"Received from {ipPLC}:{portPLC} - {receivedMessage}");
                SelectPortSend = Convert.ToInt32(Port_RobotAOI);
                //SelectPortFrom = Convert.ToInt32(Port_PLC2);
                while (!Robot2NotWorking)
                {
                    // Wait or sleep for a short period to prevent a busy-wait (avoid high CPU usage)
                    System.Threading.Thread.Sleep(100);  // Sleep for 100 milliseconds
                }
                for (int i = 0; i < 10; i++)
                {
                    if (snRobotAOI[i] == splitText[1])
                    {
                        RealDataSN = snRobotAOI[i];
                        RealDataBoard = dataRobotAOI[i];
                        //snRobotAOI[i] = "";
                        //dataRobotAOI[i] = "";
                        HaveDataInArray = true;
                        break;
                    }
                    /*else
                    {
                        RealDataSN = splitText[1];
                        RealDataBoard = "0,0,0,0,0,0";
                        break;
                    }*/
                }
                if (HaveDataInArray == false)
                {
                    RealDataSN = splitText[1];
                    RealDataBoard = "0,0,0,0,0,0";
                }
            }
            else if (portPLC == chkPortPLC3)
            {
                LogMessagePLC3($"Received from {ipPLC}:{portPLC} - {receivedMessage}");
                SelectPortSend = Convert.ToInt32(Port_RobotACF1);
                //SelectPortFrom = Convert.ToInt32(Port_PLC3);
                while (!Robot3NotWorking)
                {
                    // Wait or sleep for a short period to prevent a busy-wait (avoid high CPU usage)
                    System.Threading.Thread.Sleep(100);  // Sleep for 100 milliseconds
                }
                for (int i = 0; i < 10; i++)
                {
                    if (snRobotACF1[i] == splitText[1])
                    {
                        RealDataSN = snRobotACF1[i];
                        RealDataBoard = dataRobotACF1[i];
                        //snRobotACF1[i] = "";
                        //dataRobotACF1[i] = "";
                        HaveDataInArray = true;
                        break;
                    }
                    /*else
                    {
                        RealDataSN = splitText[1];
                        RealDataBoard = "0,0,0,0,0,0";
                        break;
                    }*/
                }
                if (HaveDataInArray == false)
                {
                    RealDataSN = splitText[1];
                    RealDataBoard = "0,0,0,0,0,0";
                }
            }
            else if (portPLC == chkPortPLC4)
            {
                while (!Robot4NotWorking)
                {
                    // Wait or sleep for a short period to prevent a busy-wait (avoid high CPU usage)
                    System.Threading.Thread.Sleep(100);  // Sleep for 100 milliseconds
                }
                LogMessagePLC4($"Received from {ipPLC}:{portPLC} - {receivedMessage}");
                SelectPortSend = Convert.ToInt32(Port_RobotACF2);
                //SelectPortFrom = Convert.ToInt32(Port_PLC4);
                for (int i = 0; i < 10; i++)
                {
                    if (snRobotACF2[i] == splitText[1])
                    {
                        RealDataSN = snRobotACF2[i];
                        RealDataBoard = dataRobotACF2[i];
                        //snRobotACF2[i] = "";
                        //dataRobotACF2[i] = "";
                        HaveDataInArray = true;
                        break;
                    }
                   /* else
                    {
                        RealDataSN = splitText[1];
                        RealDataBoard = "0,0,0,0,0,0";
                        break;
                    }*/
                }
                if (HaveDataInArray == false)
                {
                    RealDataSN = splitText[1];
                    RealDataBoard = "0,0,0,0,0,0";
                }
            }
            //SendDataToClientFromPLC(SelectPortSend, ReadlDataTray, RealDataSN, RealDataBoard, SelectPortFrom);
            SendDataToClientFromPLC(SelectPortSend, ReadlDataTray, RealDataSN, RealDataBoard);
        }

        public void ManageDataFromRobot()
        {
            string[] splitText = DataFromRobot.Split(',');
            //SendDataToClientFromRobot(Convert.ToInt32(splitText[0]), splitText[1], splitText[2], splitText[3], splitText[4], splitText[5], splitText[6], splitText[7], splitText[8]);
            if (Convert.ToInt32(splitText[0]) == Convert.ToInt32(Port_RobotGlue))
            {
                Robot1NotWorking = false;
                LogMessageRobot1($"Received from {ipRobot}:{portRobot} - {DataFromRobot}");
                bool duplicateSN;
                duplicateSN = false;
                for (int i = 0; i < 10; i++)
                {
                    if (snRobotGlue[i] == splitText[1])
                    {
                        duplicateSN = true;
                        snRobotGlue[i] = splitText[1];
                        dataRobotGlue[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                        break;
                    }
                }
                if (duplicateSN == false)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (dataRobotGlue[i] == "")
                        {
                            snRobotGlue[i] = splitText[1];
                            dataRobotGlue[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                            break;
                        }
                    }
                }
                Robot1NotWorking = true;
            }
            else if (Convert.ToInt32(splitText[0]) == Convert.ToInt32(Port_RobotAOI))
            {
                Robot2NotWorking = false;
                LogMessageRobot2($"Received from {ipRobot}:{portRobot} - {DataFromRobot}");
                bool duplicateSN;
                duplicateSN = false;
                for (int i = 0; i < 10; i++)
                {
                    if (snRobotAOI[i] == splitText[1])
                    {
                        duplicateSN = true;
                        snRobotAOI[i] = splitText[1];
                        dataRobotAOI[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                        break;
                    }
                }
                if (duplicateSN == false)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (dataRobotAOI[i] == "")
                        {
                            snRobotAOI[i] = splitText[1];
                            dataRobotAOI[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                            break;
                        }
                    }
                }
                Robot2NotWorking = true;
            }
            else if (Convert.ToInt32(splitText[0]) == Convert.ToInt32(Port_RobotACF1))
            {
                Robot3NotWorking = false;
                LogMessageRobot3($"Received from {ipRobot}:{portRobot} - {DataFromRobot}");
                bool duplicateSN;
                duplicateSN = false;
                for (int i = 0; i < 10; i++)
                {
                    if (dataRobotACF1[i] == "")
                    {
                        duplicateSN = true;
                        snRobotACF1[i] = splitText[1];
                        dataRobotACF1[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                        break;
                    }
                }
                if (duplicateSN == false)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (dataRobotACF1[i] == "")
                        {
                            snRobotACF1[i] = splitText[1];
                            dataRobotACF1[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                            break;
                        }
                    }
                }
                Robot3NotWorking = true;
            }
            else if (Convert.ToInt32(splitText[0]) == Convert.ToInt32(Port_RobotACF2))
            {
                Robot4NotWorking = false;
                LogMessageRobot4($"Received from {ipRobot}:{portRobot} - {DataFromRobot}");
                bool duplicateSN;
                duplicateSN = false;
                for (int i = 0; i < 10; i++)
                {
                    if (snRobotACF2[i] == splitText[1])
                    {
                        duplicateSN = true;
                        snRobotACF2[i] = splitText[1];
                        dataRobotACF2[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                        break;
                    }
                }
                if (duplicateSN == false)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (dataRobotACF2[i] == "")
                        {
                            snRobotACF2[i] = splitText[1];
                            dataRobotACF2[i] = splitText[2] + "," + splitText[3] + "," + splitText[4] + "," + splitText[5] + "," + splitText[6] + "," + splitText[7];
                            break;
                        }
                    }
                }
                Robot4NotWorking = true;
            }
        }
        
        private void LogMessagePLC1(string message)
        {
            if (txtLogPLC1.InvokeRequired)
            {
                txtLogPLC1.Invoke(new Action(() => txtLogPLC1.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogPLC1.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessagePLC2(string message)
        {
            if (txtLogPLC2.InvokeRequired)
            {
                txtLogPLC2.Invoke(new Action(() => txtLogPLC2.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogPLC2.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessagePLC3(string message)
        {
            if (txtLogPLC3.InvokeRequired)
            {
                txtLogPLC3.Invoke(new Action(() => txtLogPLC3.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogPLC3.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessagePLC4(string message)
        {
            if (txtLogPLC4.InvokeRequired)
            {
                txtLogPLC4.Invoke(new Action(() => txtLogPLC4.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogPLC4.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessageRobot1(string message)
        {
            if (txtLogRobot1.InvokeRequired)
            {
                txtLogRobot1.Invoke(new Action(() => txtLogRobot1.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogRobot1.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessageRobot2(string message)
        {
            if (txtLogRobot2.InvokeRequired)
            {
                txtLogRobot2.Invoke(new Action(() => txtLogRobot2.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogRobot2.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessageRobot3(string message)
        {
            if (txtLogRobot3.InvokeRequired)
            {
                txtLogRobot3.Invoke(new Action(() => txtLogRobot3.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogRobot3.AppendText(message + Environment.NewLine);
            }
        }

        private void LogMessageRobot4(string message)
        {
            if (txtLogRobot4.InvokeRequired)
            {
                txtLogRobot4.Invoke(new Action(() => txtLogRobot4.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLogRobot4.AppendText(message + Environment.NewLine);
            }
        }

        private void SendDataToClientFromPLC(int port, string tray, string sn, string board)
        {
            if (connectedClients.ContainsKey(port))
            {
                TcpClient client = connectedClients[port];
                NetworkStream clientStream = client.GetStream();

                // Combine all the strings into a single message
                string fullMessage = $"{port},{tray},{sn},{board}\r\n";

                // Convert the combined message to bytes
                byte[] buffer = Encoding.ASCII.GetBytes(fullMessage);
                
                if (port == Convert.ToInt32(Port_RobotGlue))
                {
                    try
                    {
                        // Send the message to the client
                        clientStream.Write(buffer, 0, buffer.Length);
                        LogMessageRobot1($"Data sent to client on port {port}: {fullMessage}");
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot1("Error sending data: " + ex.Message);
                    }
                }
                else if (port == Convert.ToInt32(Port_RobotAOI))
                {
                    try
                    {
                        // Send the message to the client
                        clientStream.Write(buffer, 0, buffer.Length);
                        LogMessageRobot2($"Data sent to client on port {port}: {fullMessage}");
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot2("Error sending data: " + ex.Message);
                    }
                }
                else if (port == Convert.ToInt32(Port_RobotACF1))
                {
                    try
                    {
                        // Send the message to the client
                        clientStream.Write(buffer, 0, buffer.Length);
                        LogMessageRobot3($"Data sent to client on port {port}: {fullMessage}");
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot3("Error sending data: " + ex.Message);
                    }
                }
                else if (port == Convert.ToInt32(Port_RobotACF2))
                {
                    try
                    {
                        // Send the message to the client
                        clientStream.Write(buffer, 0, buffer.Length);
                        LogMessageRobot4($"Data sent to client on port {port}: {fullMessage}");
                    }
                    catch (Exception ex)
                    {
                        LogMessageRobot4("Error sending data: " + ex.Message);
                    }
                }
            }
            else
            {
                if (port == Convert.ToInt32(Port_RobotGlue))
                {
                    LogMessageRobot1($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_RobotAOI))
                {
                    LogMessageRobot2($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_RobotACF1))
                {
                    LogMessageRobot3($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_RobotACF2))
                {
                    LogMessageRobot4($"No client connected on port {port}");
                }
            }
        }
        private void SendResponsToClientFromPLC(int port, string DataRes)
        {
            if (connectedClients.ContainsKey(port))
            {
                TcpClient client = connectedClients[port];
                NetworkStream clientStream = client.GetStream();

                // Combine all the strings into a single message
                string fullMessage = $"{DataRes}"; // \r\n hall skip

                // Convert the combined message to bytes
                byte[] buffer = Encoding.ASCII.GetBytes(fullMessage);

                try
                {
                    // Send the message to the client
                    clientStream.Write(buffer, 0, buffer.Length);
                    if (port == Convert.ToInt32(Port_RobotGlue))
                    {
                        LogMessageRobot1($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_RobotAOI))
                    {
                        LogMessageRobot2($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_RobotACF1))
                    {
                        LogMessageRobot3($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_RobotACF2))
                    {
                        LogMessageRobot4($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_PLC1))
                    {
                        LogMessagePLC1($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_PLC2))
                    {
                        LogMessagePLC2($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_PLC3))
                    {
                        LogMessagePLC3($"Data sent to client on port {port}: {fullMessage}");
                    }
                    else if (port == Convert.ToInt32(Port_PLC4))
                    {
                        LogMessagePLC4($"Data sent to client on port {port}: {fullMessage}");
                    }
                }
                catch (Exception ex)
                {
                    if (port == Convert.ToInt32(Port_RobotGlue))
                    {
                        LogMessageRobot1("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_RobotAOI))
                    {
                        LogMessageRobot2("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_RobotACF1))
                    {
                        LogMessageRobot3("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_RobotACF2))
                    {
                        LogMessageRobot4("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_PLC1))
                    {
                        LogMessagePLC1("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_PLC2))
                    {
                        LogMessagePLC2("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_PLC3))
                    {
                        LogMessagePLC3("Error sending data: " + ex.Message);
                    }
                    else if (port == Convert.ToInt32(Port_PLC4))
                    {
                        LogMessagePLC4("Error sending data: " + ex.Message);
                    }
                }
            }
            else
            {
                if (port == Convert.ToInt32(Port_RobotGlue))
                {
                    LogMessageRobot1($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_RobotAOI))
                {
                    LogMessageRobot2($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_RobotACF1))
                {
                    LogMessageRobot3($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_RobotACF2))
                {
                    LogMessageRobot4($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_PLC1))
                {
                    LogMessagePLC1($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_PLC2))
                {
                    LogMessagePLC2($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_PLC3))
                {
                    LogMessagePLC3($"No client connected on port {port}");
                }
                else if (port == Convert.ToInt32(Port_PLC4))
                {
                    LogMessagePLC4($"No client connected on port {port}");
                }
            }
        }
    }
}
