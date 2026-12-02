using System.Net.Sockets;

const int Port = 12345;
Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
server.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Any, Port));
server.Listen(1);
Console.WriteLine("Server is listening on port " + Port);
while (true) {
    Socket client = server.Accept();
    new Thread(() => {
        Console.WriteLine("Client connected.");
        NetworkStream ns = new NetworkStream(client);
        StreamReader reader = new StreamReader(ns);
        StreamWriter writer = new StreamWriter(ns);
        string? line = reader.ReadLine();
        Console.WriteLine("Received: " + line);
        string html = File.ReadAllText("wwwroot/index.html");
        writer.WriteLine("HTTP/1.1 200 OK\r\nContent-Type: text/html\r\n\r\n" + html);
        writer.Flush();
        reader.Close();
        ns.Close();
        client.Close();
    }).Start();
}
// server.Close();