// using System.Net;
//__________________ // Аналіз веб адреса
// string uriString = "https://lb.itstep.org/attendance";
// Uri myUri = new(uriString);
// Console.WriteLine($"Absol Path {myUri.AbsolutePath}");
// Console.WriteLine($"Absol uri {myUri.AbsoluteUri}");
// Console.WriteLine($"Absol Fragment {myUri.Fragment}");
// Console.WriteLine($"Host {myUri.Host}");
// Console.WriteLine($"IsAbsoluteUri {myUri.IsAbsoluteUri}");
// Console.WriteLine($"IsDefaultPort {myUri.IsDefaultPort}");
// Console.WriteLine($"IsFile {myUri.IsFile}");
// Console.WriteLine($"IsLoopback {myUri.IsLoopback}");
// Console.WriteLine($"OriginalString {myUri.OriginalString}");
// Console.WriteLine($"Scheme {myUri.Scheme}");
// Console.WriteLine($"Port {myUri.Port}");
// Console.WriteLine($"UserInfo {myUri.UserInfo}");



//________Отримання IP адреса для домена Гугл______________
// var google = await Dns.GetHostEntryAsync("google.com");
// Console.WriteLine(google.HostName);
// foreach (var ip in google.AddressList)
// {
//     Console.WriteLine(ip);
// }
//__Отримання інформації про всі мережеві адаптири на ПК_____
// using System.Net;
// using System.Net.NetworkInformation;
//
// var adapters = NetworkInterface.GetAllNetworkInterfaces();
// foreach (var adapter in adapters)
// {
//     Console.WriteLine($"ID = {adapter.Id}");
//     Console.WriteLine($"Name = {adapter.Name}");
//     Console.WriteLine($"Description = {adapter.Description}");
//     Console.WriteLine($"NetworkInterfaceType = {adapter.NetworkInterfaceType}");
//     Console.WriteLine($"GetPhysicalAddress = {adapter.GetPhysicalAddress()}");
//     Console.WriteLine($"OperationalStatus = {adapter.OperationalStatus}");
//     Console.WriteLine($"OperationalStatus = {adapter.OperationalStatus}");
//     Console.WriteLine($"Speed = {adapter.Speed}");
//
//     IPInterfaceStatistics stats = adapter.GetIPStatistics();
//     Console.WriteLine($"Get: {stats.BytesReceived}");
//     Console.WriteLine($"sent: {stats.BytesSent}");
// }

//Використовується IPGlobalProperties і TcpConnectionInformation, щоб отримати всі активні TCP-з'єднання на комп’ютері

// using System.Net;
// using System.Net.NetworkInformation;
//
// var ipProps = IPGlobalProperties.GetIPGlobalProperties();
// var tcpConnection = ipProps.GetActiveTcpConnections();
//
// Console.WriteLine($"Total active tcp connection = {tcpConnection.Length}");
// Console.WriteLine();
// foreach (var con in tcpConnection)
// {
//     Console.WriteLine("===============================================");
//     Console.WriteLine($"Local addess: {con.LocalEndPoint.Address}:{con.LocalEndPoint.Port}");
//     Console.WriteLine($"Remote Address: {con.RemoteEndPoint.Address}:{con.RemoteEndPoint.Port}");
//     Console.WriteLine($"State: {con.State}");
// }

//Створення TCP - сервера який слухає порт 8888
//
// using System.Net;
// using System.Net.Sockets;
//
// IPEndPoint ipPoint = new IPEndPoint(IPAddress.Any, 8888);
// using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
// socket.Bind(ipPoint);

//Це буде HTTP-відповідь від Google:

// using System.Net.Sockets;
// using System.Text;
//
// using TcpClient tcpClient = new TcpClient();
// var server = "www.google.com";
// await tcpClient.ConnectAsync(server, 80);
// var stream = tcpClient.GetStream();
//
// var requestMessage = $"GET / HTTP/1.1\r\nHost: {server}\r\nConnection: Close\r\n\r\n";
// var requestData = Encoding.UTF8.GetBytes(requestMessage);
// await stream.WriteAsync(requestData);
//
// var responseData = new byte[512];
// var response = new StringBuilder();
// int bytes;
//
// do
// {
//     bytes = await stream.ReadAsync(responseData);
//     response.Append(Encoding.UTF8.GetString(responseData, 0, bytes));
// }
// while (bytes > 0);
//
// Console.WriteLine(response.ToString());

// //Цей код створює простий TCP-сервер на C#, який слухає порт 8888 і приймає вхідні підключення. 
// using System.Net;
// using System.Net.Sockets;
// using System.Text;
//
// var tcpListener = new TcpListener(IPAddress.Any, 8888);
// try
// {
//     tcpListener.Start();
//     Console.WriteLine("Server running...");
//     while (true)
//     {
//         using var tcpClient = await tcpListener.AcceptTcpClientAsync();
//         Console.WriteLine($"Вхідне підключення: {tcpClient.Client.RemoteEndPoint}");
//     }
// }
// finally
// {
//     tcpListener.Stop();
// }


//Цей код — простий TCP-клієнт на C#, який підключається до сервера на 127.0.0.1:8888.
// using System.Net.Sockets;
//
// using TcpClient tcpClient = new TcpClient();
// Console.WriteLine("Client run");
// await tcpClient.ConnectAsync("127.0.0.1", 8888);
//
// if (tcpClient.Connected)
// {
//     Console.WriteLine($"Connection set with {tcpClient.Client.RemoteEndPoint}");
// }
// else
// {
//     Console.WriteLine("404");
// }


//_____________________Home_work__________________
// using System.Net;
// using System.Net.Sockets;

//1
// Console.Write("Введіть URL: ");
// string url = Console.ReadLine();
//
// try
// {
//     Uri uri = new Uri(url);
//
//     Console.WriteLine($"Схема: {uri.Scheme}");
//     Console.WriteLine($"Хост: {uri.Host}");
//     Console.WriteLine($"Шлях: {uri.AbsolutePath}");
//     Console.WriteLine($"Параметри: {uri.Query.TrimStart('?')}");
// }
// catch (UriFormatException)
// {
//     Console.WriteLine("Неправильний формат URL. Спробуйте ще раз.");
// }

//2
//
// Console.Write("Введіть домен: ");
// string domain = Console.ReadLine();
//
// try
// {
//     IPAddress[] addresses = Dns.GetHostAddresses(domain);
//
//     Console.WriteLine("IP адреси:");
//     foreach (IPAddress ip in addresses)
//     {
//         Console.WriteLine($"- {ip}");
//     }
// }
// catch (Exception ex)
// {
//     Console.WriteLine($"Помилка: {ex.Message}");
// }
//3

// string hostName = Dns.GetHostName();
// Console.WriteLine($"Hostname: {hostName}");
//
// IPAddress[] addresses = Dns.GetHostAddresses(hostName);
// Console.WriteLine($"Ip addres: ");
// foreach (var a in addresses)
// {
//     Console.WriteLine(a);
// }
// Console.WriteLine($"Час первірки: {DateTime.Now}");
//4

// Console.WriteLine("Enter Ip: ");
// string ip = Console.ReadLine();
// Console.WriteLine("Enter Port: ");
// string port = Console.ReadLine();
// try
// {
//     IPAddress ipAddress = IPAddress.Parse(ip);
//     IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, int.Parse(port));
//     Console.WriteLine($"Endpoint: {ipEndPoint}");
//     Console.WriteLine($"Тип фдреси : {ipAddress.AddressFamily}");
// }
// catch (Exception ex)
// {
//     Console.WriteLine(ex.Message);
// }
//5
Console.Write("Введіть сайт: ");
string domain = Console.ReadLine();
try
{
    IPAddress[] addresses = Dns.GetHostAddresses(domain);
    IPAddress ip = addresses[0];
    Console.WriteLine($"Ip: {ip}");
    
    int[] ports = { 80, 443 };
    bool connected = false;

    foreach (int port in ports)
    {
        Console.WriteLine($"ЗАгрузка порту {port}");
        using (TcpClient client = new TcpClient())
        {
            try
            {
                client.Connect(ip, port);
                connected = true;
                break;
            }
            catch
            {
                
            }
        }
    }

    if (connected)
    {
        Console.WriteLine("Connection!");
    }
    else
    {
        Console.WriteLine("Error!");
    }
    
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}





