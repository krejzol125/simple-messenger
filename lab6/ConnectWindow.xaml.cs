using ProjOb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab6
{
    /// <summary>
    /// Interaction logic for ConnectWindow.xaml
    /// </summary>
    public partial class ConnectWindow : Window
    {
        public Connection con { get; set; } = new Connection();
        public ConnectWindow()
        {
            DataContext = con;
            InitializeComponent();
        }

        private void conn_click(object sender, RoutedEventArgs e)
        {
            pgrbar.Visibility = Visibility.Visible;
            Task.Run(() => { 
                var client = new TcpClient();
                try
                {
                    //IPAddress add;
                    int port;
                    //if (!IPAddress.TryParse(con.Address, out add))
                    //{
                    //    MessageBox.Show($"Connection failed: Invalid address ", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    //    Close();
                    //    return;
                    //}
                    if(!Int32.TryParse(con.Port, out port))
                    {
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MessageBox.Show($"Connection failed: Invalid port", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            Close();
                        }));
                        return;
                    }
                    client.Connect(con.Address, port);
                    con.Password = pwdBox.Password;
                    NetworkCon.SendJson(client.GetStream(), new Message(con.Username, con.Password, DateTime.Now));
                    Message msg = NetworkCon.ReceiveJson<Message>(client.GetStream());
                    if (msg == null || !msg.isSystem)
                    {
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MessageBox.Show($"Connection failed: {msg?.Text ?? "Unknown error"}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            DialogResult = false;
                            Close();
                        }));
                        return;
                    }
                    con.Client = client;
                }
                catch (SocketException ex)
                {
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show($"Connection failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        DialogResult = false;
                        Close();
                    }));
                    return;
                }
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    MessageBox.Show($"Connection Successful", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }));
            });
        }
    }
}
