using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Hito2IPO
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
   
    public partial class MainWindow : Window
    {
        private string usuario = "admin";
        private string password = "ipo1";
        private bool isOpeningNewWindow = false;
        private BitmapImage imagCheck = new BitmapImage(new Uri("/imagenes/check.png", UriKind.Relative)); 
        private BitmapImage imagCross = new BitmapImage(new Uri("/imagenes/cross.png", UriKind.Relative));
        public MainWindow()
        {
            InitializeComponent();
        }
        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)

        { 

            // se hará la comprobación al pulsar el "Enter"
            if (e.Key == Key.Return)
            {
                lblEstado.Content = "Se pulsó el enter ";
                if (ComprobarEntrada(txtUsuario.Text, usuario,txtUsuario, imgCheckUsuario))
                {
                    // habilitar entrada de contraseña y pasarle el foco
                    passContrasena.IsEnabled = true;
                    passContrasena.Focus();
                    // deshabilitar entrada de login
                    txtUsuario.IsEnabled = false;                            
                }
            }
        }
        private void passContrasena_KeyUp(object sender, KeyEventArgs e)
        {
            lblEstado.Content = "Has pulsado la tecla <<" + e.Key.ToString() + ">>";
            if (e.Key == Key.Return)
            {
                if (ComprobarEntrada(passContrasena.Password, password, passContrasena, imgCheckContrasena))
                    btnLogin.Focus();
            }


        }

        
        private void VentanaPrincipal_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!isOpeningNewWindow)
            {
                MessageBox.Show("Cerrando aplicación...", "Cierre");
            }
        }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Si no se ha introducido el login
            if (String.IsNullOrEmpty(txtUsuario.Text) || String.IsNullOrEmpty(passContrasena.Password))
            {
                // feedback al usuario
                lblEstado.Foreground = Brushes.Red;
                lblEstado.Content = "Introduzca el usuario y la contraseña";
            }
            else
                    if (ComprobarEntrada(txtUsuario.Text, usuario,txtUsuario, imgCheckUsuario) && ComprobarEntrada(passContrasena.Password, password,passContrasena, imgCheckContrasena))
                    { 

                        isOpeningNewWindow = true;
                     VentanaPrincipal ventanaPrincipal = new VentanaPrincipal();
                        ventanaPrincipal.Show();
                        this.Close();
                    }
     
            }
                


        private void txtUsuario_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private Boolean ComprobarEntrada(string valorIntroducido, string valorValido,Control componenteEntrada, Image imagenFeedBack)
        {
            Boolean valido = false;
            if (valorIntroducido.Equals(valorValido))
            {
                // borde y background en verde
                componenteEntrada.BorderBrush = Brushes.Green;
                componenteEntrada.Background = Brushes.LightGreen;
                // imagen al lado de la entrada de usuario --> check
                imagenFeedBack.Source = imagCheck;
                valido = true;
            }
            else
            {
                // marcamos borde en rojo
                componenteEntrada.BorderBrush = Brushes.Red;
                componenteEntrada.Background = Brushes.LightCoral;
                // imagen al lado de la entrada de usuario --> cross
                imagenFeedBack.Source = imagCross;
                valido = false;
            }
            return valido;
        }
    }
}
