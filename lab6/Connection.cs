using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    public class Connection
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Port { get; set; }
        public TcpClient Client { get; set; }
        public Connection(string username, string password, string address, string port, TcpClient client)
        {
            Username = username;
            Password = password;
            Address = address;
            Port = port;
            Client = client;
        }
        public Connection()
        {
            Username = string.Empty;
            Password = string.Empty;
            Address = string.Empty;
            Port = string.Empty;
            Client = null;
        }
    }
}
