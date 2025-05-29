using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Diagnostics;
using System.Text.Json;
using lab6;
using ProjOb;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Interop;
using System.Runtime.Intrinsics.X86;

namespace wpfserwer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public bool isRunning = false;
        public ConnInfo connInfo = new ConnInfo();
        private ObservableCollection<User> _users = new ObservableCollection<User>();
        public ObservableCollection<User> Users
        {
            get { return _users; }
            set
            {
                _users = value;
                OnPropertyChanged(nameof(_users));
            }
        }
        private ObservableCollection<string> _logs = new ObservableCollection<string>();
        public ObservableCollection<string> Logs
        {
            get { return _logs; }
            set
            {
                _logs = value;
                OnPropertyChanged(nameof(_logs));
            }
        }
        public MainWindow()
        {
            DataContext = this;
            InitializeComponent();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));

        private void Conn_Click(object sender, RoutedEventArgs e)
        {
            if (!isRunning)
            {
                int port;
                if (!Int32.TryParse(portTB.Text, out port))
                {
                    Logs.Add($"Invalid Port");
                    return;
                }
                IPAddress iPAddress;
                try
                {

                    iPAddress = Dns.GetHostEntry(addressTB.Text)
                       .AddressList
                       .First(addr => addr.AddressFamily == AddressFamily.InterNetwork); ;
                }
                catch (Exception ex)
                {
                    Logs.Add($"Failed to resolve IP address: {ex.Message}");
                    return;
                }
                //if(string.IsNullOrEmpty(addressTB.Text) || string.IsNullOrWhiteSpace(addressTB.Text))
                //{
                //    iPAddress = IPAddress.Any;
                //}
                //else if (!IPAddress.TryParse(addressTB.Text, out iPAddress))
                //{
                //    Logs.Add($"[{DateTime.Now.ToShortTimeString()}] Failed to parse the IP address");
                //    return;
                //}
                connInfo.Server = new TcpListener(iPAddress, port);
                connInfo.Password = passwordTB.Password;
                connInfo.Port = port;
                connInfo.Address = addressTB.Text;
                connInfo.Username = usernameTB.Text;
                isRunning = true;
                conButt.Text = "Stop";
                Logs.Add($"[{DateTime.Now.ToShortTimeString()}] Server started on {iPAddress}:{port}");
                //Debug.WriteLine($"Starting server on {iPAddress.ToString()} {port}");
                connInfo.Server.Start();
                Task.Run(() =>
                {
                    while (true)
                    {
                        TcpClient client = connInfo.Server.AcceptTcpClient();
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Logs.Add($"[{DateTime.Now.ToShortTimeString()}] User connected");
                        }));
                        Message resp = NetworkCon.ReceiveJson<Message>(client.GetStream());
                        if (resp == null || string.IsNullOrEmpty(resp.Author))
                        {
                            Debug.WriteLine("Invalid username");
                            NetworkCon.SendJson(client.GetStream(), new Message("System", $"Invalid username", DateTime.Now, false));
                            client.Close();
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Logs.Add($"[{DateTime.Now.ToShortTimeString()}] User failed to authenticate");
                            }));
                            continue;
                        }
                        if (connInfo.Username == resp.Author)
                        {
                            Debug.WriteLine("Username already taken");
                            NetworkCon.SendJson(client.GetStream(), new Message("System", $"Username already taken", DateTime.Now, false));
                            client.Close();
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Logs.Add($"[{DateTime.Now.ToShortTimeString()}] User failed to authenticate");
                            }));
                            continue;
                        }
                        foreach (User user1 in Users)
                        {
                            if (user1.Name == resp.Author)
                            {
                                Debug.WriteLine("Username already taken");
                                NetworkCon.SendJson(client.GetStream(), new Message("System", $"Username already taken", DateTime.Now, false));
                                client.Close();
                                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Logs.Add($"[{DateTime.Now.ToShortTimeString()}] User failed to authenticate");
                                }));
                                continue;
                            }
                        }
                        if (resp.Text != connInfo.Password)
                        {
                            Debug.WriteLine("Invalid password");
                            NetworkCon.SendJson(client.GetStream(), new Message("System", $"Wrong Password", DateTime.Now, false));
                            client.Close();
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Logs.Add($"[{DateTime.Now.ToShortTimeString()}] User failed to authenticate");
                            }));
                            continue;
                        }

                        User user = new User(client, resp.Author);
                        Message numsg = new Message("System", $"{resp.Author} joined the server", DateTime.Now, true);
                        foreach (User user1 in Users)
                        {
                            if (user1.TcpClient.Connected && user1.TcpClient != null && user1.TcpClient.GetStream() != null)
                            {
                                NetworkCon.SendJson(user1.TcpClient.GetStream(), numsg);
                            }
                        }
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Users.Add(user);
                        }));    
                        NetworkCon.SendJson(client.GetStream(), new Message("System", $"System", DateTime.Now, true));
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Logs.Add($"[{DateTime.Now.ToShortTimeString()}] {user.Name} authenticated");
                        }));
                        Task.Run(() =>
                        {
                            NetworkStream stream = client.GetStream();
                            while (true)
                            {
                                try
                                {
                                    Message msg = NetworkCon.ReceiveJson<Message>(stream);
                                    //Debug.WriteLine(msg.Text);
                                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        Logs.Add($"[{DateTime.Now.ToShortTimeString()}] {msg.Author} sent: {msg.Text}");
                                    }));
                                    foreach (User user2 in Users)
                                    {
                                        if (user2.TcpClient.Connected && user2.TcpClient != null && user2.TcpClient.GetStream() != null)
                                        {
                                            NetworkCon.SendJson(user2.TcpClient.GetStream(), msg);
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //Debug.WriteLine($"User {user.Name} disconnected");
                                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        Logs.Add($"[{DateTime.Now.ToShortTimeString()}] {user.Name} disconnected");
                                    }));
                                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        Users.Remove(user);
                                    }));
                                    Message numsg = new Message("System", $"{resp.Author} left the server", DateTime.Now, true);
                                    foreach (User user1 in Users)
                                    {
                                        if (user1.TcpClient.Connected && user1.TcpClient != null && user1.TcpClient.GetStream() != null)
                                        {
                                            NetworkCon.SendJson(user1.TcpClient.GetStream(), numsg);
                                        }
                                    }
                                    Debug.WriteLine($"Error: {ex.Message}");
                                    break;
                                }
                                }
                        });
                    }
                });
            } else
            {
                isRunning = false;
                conButt.Text = "Start";
                if (connInfo.Server != null)
                {
                    connInfo.Server.Stop();
                }
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Logs.Add($"[{DateTime.Now.ToShortTimeString()}] Server shutting down");
                }));
                foreach (User user in Users)
                {
                    try
                    {
                        if (user.TcpClient != null && user.TcpClient.Connected)
                        {
                            NetworkCon.SendJson(user.TcpClient.GetStream(), new Message("System", "Server is shutting down", DateTime.Now, true));
                            user.TcpClient.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error closing connection for user {user.Name}: {ex.Message}");
                    }
                }
            }
        }

        private void kick_click(object sender, RoutedEventArgs e)
        {
            foreach(object obj in userList.SelectedItems)
            {
                User user = (User)obj;
                if (user != null)
                {
                    Logs.Add($"[{DateTime.Now.ToShortTimeString()}] Kicking {user.Name}");
                    Task.Run(() =>
                    {
                        kick(user);
                    });
                }

            }
        }

        private void kick(User user)
        {
            try
            {
                if (user.TcpClient != null && user.TcpClient.Connected)
                {
                    NetworkCon.SendJson(user.TcpClient.GetStream(), new Message("System", "You have been kicked from the server", DateTime.Now, true));
                    user.TcpClient.Close();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error kicking user {user.Name}: {ex.Message}");
            }
        }

        private void send_click(object sender, RoutedEventArgs e)
        {
            if (txtbox.Text.Length == 0) return;
            Message msg = new Message(connInfo.Username, txtbox.Text, DateTime.Now, false);
            foreach (User user in Users)
            {
                if (user.TcpClient.Connected && user.TcpClient != null && user.TcpClient.GetStream() != null)
                {
                    try
                    {
                        NetworkCon.SendJson(user.TcpClient.GetStream(), msg);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error sending message to user {user.Name}: {ex.Message}");
                    }
                }
            }
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                Logs.Add($"[{DateTime.Now.ToShortTimeString()}] {msg.Author} sent: {msg.Text}");
            }));
            txtbox.Text = "";
        }

        private void enter_click(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                int i = txtbox.CaretIndex;
                txtbox.Text = txtbox.Text.Insert(i, "\n");
                txtbox.CaretIndex = i + 1;
                return;
            }
            else if (e.Key == Key.Enter && Keyboard.Modifiers != ModifierKeys.Shift)
            {
                send_click(sender, e);
            }
        }
    }
}