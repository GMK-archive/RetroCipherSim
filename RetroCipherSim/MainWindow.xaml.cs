using System.Windows;

namespace RetroCipherSim
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartApp_Click(object sender, RoutedEventArgs e)
        {
            ThemeSelector selector = new ThemeSelector();
            selector.Show();
            Close();
        }
    }
}
