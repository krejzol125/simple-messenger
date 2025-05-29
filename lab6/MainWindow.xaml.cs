using ProjOb;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace lab6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private ObservableCollection<Message> _messages;
        public ObservableCollection<Message> Messages
        {
            get { return _messages; }
            set { 
                _messages = value;
                OnPropertyChanged(nameof(Messages));
            }
        }
        public bool isConnected { get; set; }
        public bool isDisconnected { get => !isConnected; }
        Connection con = new Connection();
        public MainWindow()
        {
            InitializeComponent();
            isConnected = false;
            DataContext = this;
            Messages = new ObservableCollection<Message>();
            Messages.Add(new Message("Hermant", "Sieeema", DateTime.Now - TimeSpan.FromHours(1)));
            Messages.Add(new Message("ja", "YOOOO", DateTime.Now));
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += timer_Tick;
            timer.Start();
        }

        void timer_Tick(object sender, EventArgs e)
        {
            OnPropertyChanged(nameof(Messages));
            mylist.Items.Refresh();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));

        private void Connect_click(object sender, RoutedEventArgs e)
        {
            isConnected = true;
            var connectWindow = new ConnectWindow();
            if (connectWindow.ShowDialog() == true)
            {
                con = connectWindow.con;
                Messages.Add(new Message("", "connected", DateTime.Now, isSystem: true));
                OnPropertyChanged(nameof(isConnected));
                OnPropertyChanged(nameof(isDisconnected));
                Task.Run(() => {
                    while(true)
                    {
                        try
                        {
                            if (!con.Client.Connected) break;
                            Message msg = NetworkCon.ReceiveJson<Message>(con.Client.GetStream());
                            msg.isMine = msg.Author == con.Username;
                            Debug.WriteLine(msg.Text);
                            if (msg == null) continue;
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Messages.Add(msg);
                            }));
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message);
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Disconnect_click(sender, e);
                            }));
                            break;
                        }
                    }
                });
            }
        }

        private void Disconnect_click(object sender, RoutedEventArgs e)
        {
            isConnected = false;
            Messages.Add(new Message("", "disconnected", DateTime.Now, isSystem: true));
            if (con.Client != null)
            {
                try
                {
                    con.Client.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    //Messages.Add(new Message("", $"Error closing connection: {ex.Message}", DateTime.Now, isSystem: true));
                }
            }
            OnPropertyChanged(nameof(isConnected));
            OnPropertyChanged(nameof(isDisconnected));
        }

        private void Exit_click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void about_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This is simple chat app.", "chat app", MessageBoxButton.OK,MessageBoxImage.Information);
        }

        private void send_click(object sender, RoutedEventArgs e)
        {
            if (txtbox.Text.Length == 0) return;
            Message msg = new Message(con.Username, txtbox.Text, DateTime.Now);
            if (con.Client != null && con.Client.Connected)
            {
                try
                {
                    NetworkCon.SendJson(con.Client.GetStream(), msg);
                    //string json = JsonSerializer.Serialize(msg);
                    //byte[] buffer = Encoding.UTF8.GetBytes(json);
                    //con.Client.GetStream().Write(buffer, 0, buffer.Length);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    //Messages.Add(new Message("", $"Error sending message: {ex.Message}", DateTime.Now, isSystem: true));
                    return;
                }
            }
            txtbox.Text = "";
        }

        private void enter_click(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                int i = txtbox.CaretIndex;
                txtbox.Text = txtbox.Text.Insert(i, "\n");
                txtbox.CaretIndex = i+1;
                return;
            }
            else if (e.Key == Key.Enter && Keyboard.Modifiers != ModifierKeys.Shift)
            {
                send_click(sender, e); 
            }
        }
    }
}