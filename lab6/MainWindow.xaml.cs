using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;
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
                OnPropertyChanged();
            }
        }
        public bool isConnected { get; set; }
        public bool isDisconnected { get => !isConnected; }
        public MainWindow()
        {
            InitializeComponent();
            isConnected = false;
            DataContext = this;
            Messages = new ObservableCollection<Message>();
            Messages.Add(new Message("Hermant", "Sieeema", DateTime.Now));
            Messages.Add(new Message("ja", "YOOOO", DateTime.Now - TimeSpan.FromMinutes(2)));
            InitializeComponent();
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += timer_Tick;
            timer.Start();
        }

        void timer_Tick(object sender, EventArgs e)
        {
            OnPropertyChanged();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));

        private void Connect_click(object sender, RoutedEventArgs e)
        {
            isConnected = true;
            OnPropertyChanged(nameof(isConnected));
            OnPropertyChanged(nameof(isDisconnected));
        }

        private void Disconnect_click(object sender, RoutedEventArgs e)
        {
            isConnected = false;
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
            Message msg = new Message("ja", txtbox.Text, DateTime.Now);
            Messages.Add(msg);
            txtbox.Text = "";
        }

        private void enter_click(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                txtbox.Text = txtbox.Text + "\n";
                return;
            }
            else if (e.Key == Key.Enter)
            {
                Message msg = new Message("ja", txtbox.Text, DateTime.Now);
                Messages.Add(msg);
                txtbox.Text = "";
                return;
            }
        }
    }
}