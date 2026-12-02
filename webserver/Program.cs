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
        string[] parts = line?.Split(' ') ?? Array.Empty<string>();
        string filename = parts[1];
        if (filename == "/")
            filename = "/index.html";
        filename = "wwwroot" + filename;
        Console.WriteLine("Received: " + line);
        if (!File.Exists(filename)) {
            writer.WriteLine("HTTP/1.1 404 Not Found\r\nContent-Type: text/html\r\n\r\n<h1>404 Not Found</h1>");
            writer.Flush();
            reader.Close();
            ns.Close();
            client.Close();
            return;
        }
        //string html = File.ReadAllText(filename);
        string mimeType = "text/html";
        if (filename.EndsWith(".webp"))
            mimeType = "image/webp";
        byte[] bytes = File.ReadAllBytes(filename);

        if (mimeType == "text/html") {
            string html = System.Text.Encoding.UTF8.GetString(bytes);
            html = html.Replace("$$", DateTime.Now.ToString());
            bytes = System.Text.Encoding.UTF8.GetBytes(html);
        }

        byte[] header = System.Text.Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: " + mimeType + "\r\n\r\n");
        ns.Write(header, 0, header.Length);
        ns.Write(bytes, 0, bytes.Length);
        ns.Flush();
        reader.Close();
        ns.Close();
        client.Close();
    }).Start();
}
// server.Close();