using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace wpfserwer
{
    public class User
    {
        public TcpClient TcpClient { get; set; }
        public string Name { get; set; }

        public User(TcpClient tcpClient, string name)
        {
            TcpClient = tcpClient;
            Name = name;
        }
    }
}
