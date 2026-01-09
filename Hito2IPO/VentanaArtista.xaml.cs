using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Hito2IPO
{
    public partial class VentanaArtista : Window
    {
        public VentanaArtista(string fotoRuta, string paginaWebUrl)
        {
            InitializeComponent();
            try
            {
                if (!string.IsNullOrEmpty(fotoRuta))
                {
                    if (File.Exists(fotoRuta))
                    {
                        try
                        {
                            imgFoto.Source = new BitmapImage(new Uri(fotoRuta, UriKind.Absolute));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("La ruta de la foto no es válida o el archivo no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

                if (!string.IsNullOrEmpty(paginaWebUrl))
                {
                    Uri paginaWebUri;
                    if (!paginaWebUrl.StartsWith("http://") && !paginaWebUrl.StartsWith("https://"))
                    {
                        paginaWebUrl = "http://" + paginaWebUrl;
                    }
                    if (Uri.TryCreate(paginaWebUrl, UriKind.Absolute, out paginaWebUri))
                    {
                        hyperlinkPaginaWeb.NavigateUri = paginaWebUri;
                    }
                    else
                    {
                        MessageBox.Show("La URL de la página web no es válida.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

                // Ajustar la posición de la ventana un poco más abajo y a la izquierda
                this.Loaded += (s, e) =>
                {
                    var desktopWorkingArea = SystemParameters.WorkArea;
                    this.Left = desktopWorkingArea.Right - this.Width - 50; // Ajustar a la izquierda
                    this.Top = desktopWorkingArea.Top + 50; // Ajustar hacia abajo
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar los datos del artista: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}




