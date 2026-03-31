using System.Windows;
using RetroCipherSim.Core;

namespace RetroCipherSim.Themes
{
    public partial class DreamcastWindow : Window
    {
        public DreamcastWindow()
        {
            InitializeComponent();
        }

        private void Run_Click(object sender, RoutedEventArgs e)
        {
            string text = InputBox.Text;
            string key = KeyBox.Text;
            string mode = (CipherMode.SelectedItem as System.Windows.Controls.ComboBoxItem)
                          ?.Content?.ToString() ?? "";

            string result = mode switch
            {
                "Caesar Encode" => new CaesarCipher(ParseKey(key)).Encode(text),
                "Caesar Decode" => new CaesarCipher(ParseKey(key)).Decode(text),
                "Reverse Caesar Encode" => new ReverseCaesarCipher().Encode(text),
                "Reverse Caesar Decode" => new ReverseCaesarCipher().Decode(text),
                "Vigenere Encode" => new VigenereCipher(key).Encode(text),
                "Vigenere Decode" => new VigenereCipher(key).Decode(text),
                _ => ""
            };

            OutputBox.Text = result;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private static int ParseKey(string key)
        {
            return int.TryParse(key, out int k) ? k : 0;
        }
    }
}
