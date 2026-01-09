using System.Windows;

namespace Hito2IPO
{
    public partial class Perfil : Window
    {
        public Perfil()
        {
            InitializeComponent();
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            // Cerrar todas las ventanas abiertas excepto la ventana de login
            foreach (Window window in Application.Current.Windows)
            {
                if (window != this)
                {
                    window.Close();
                }
            }

            // Abrir la ventana de login
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();

            // Cerrar la ventana de perfil
            this.Close();
        }
    }
}




