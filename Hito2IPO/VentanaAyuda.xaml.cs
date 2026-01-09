using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace Hito2IPO
{
    public partial class VentanaAyuda : Window
    {
        public VentanaAyuda()
        {
            InitializeComponent();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}


