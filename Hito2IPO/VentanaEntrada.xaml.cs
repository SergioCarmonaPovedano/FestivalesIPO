using System.Windows;

namespace Hito2IPO
{
    public partial class VentanaEntrada : Window
    {
        public string NombreArtista { get; private set; }

        public VentanaEntrada()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            NombreArtista = txtNombreArtista.Text;
            DialogResult = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

