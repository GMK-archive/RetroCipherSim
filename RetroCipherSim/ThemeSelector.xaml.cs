using RetroCipherSim.Themes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace RetroCipherSim
{
    public partial class ThemeSelector : Window
    {
        public ThemeSelector()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (SystemList.SelectedItem is not ListBoxItem item)
                return;

            string tag = item.Tag?.ToString() ?? "";

            Window systemWindow = tag switch
            {
                "Z3" => new Z3Window(),
                "ENIAC" => new ENIACWindow(),
                "UNIX" => new UnixWindow(),
                "DOS1" => new Dos1Window(),
                "WIN1" => new Win1Window(),
                "MAC84" => new Mac1984Window(),
                "WIN31" => new Win31Window(),
                "WIN95" => new Win95Window(),
                "WIN98" => new Win98Window(),
                "MAC01" => new Mac2001Window(),
                "WINME" => new WinMEWindow(),
                "WINXP" => new WinXPWindow(),
                "N64DD" => new N64DDWindow(),
                "DREAMCAST" => new DreamcastWindow(),
                "SEGACD" => new SegaCDWindow(),
                "AMIGA" => new AmigaWindow(),
                "IBM5150" => new IBM5150Window(),
                "C64" => new C64Window(),
                "ZXSPEC" => new ZXSpectrumWindow(),
                "ATARIST" => new AtariSTWindow(),
                _ => null
            };

            if (systemWindow == null)
            {
                MessageBox.Show("System not implemented yet.");
                return;
            }

            systemWindow.Show();
            Close();
        }
    }
}
