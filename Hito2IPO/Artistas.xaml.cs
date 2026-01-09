using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Hito2IPO
{
    public partial class Artistas : Window
    {
        public Artista NuevoArtista { get; private set; }
        private string rutaFoto;

        public Artistas()
        {
            InitializeComponent();
            LlenarComboBoxAños();
            LlenarComboBoxPaises();
        }

        public Artistas(Artista artistaSeleccionado) : this()
        {
            // Rellenar los campos con los datos del artista
            txtNombre.Text = artistaSeleccionado.Nombre;
            cmbGenero.Text = artistaSeleccionado.Genero;
            cmbPais.Text = artistaSeleccionado.Pais;
            cmbAño.SelectedItem = artistaSeleccionado.Año;
            txtPaginaWeb.Text = artistaSeleccionado.PaginaWeb;
            rutaFoto = artistaSeleccionado.Foto;
            // Mostrar la foto si existe
            if (!string.IsNullOrEmpty(rutaFoto))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage(new Uri(rutaFoto, UriKind.Absolute));
                    imgFoto.Source = bitmap;
                }
                catch (Exception)
                {
                    MessageBox.Show("No se pudo cargar la foto.");
                }
            }
        }

        private void LlenarComboBoxAños()
        {
            int añoActual = DateTime.Now.Year;
            for (int i = 0; i < 50; i++)
            {
                cmbAño.Items.Add(añoActual - i);
            }
        }

        private void LlenarComboBoxPaises()
        {
            string[] paises = { "España", "Argentina", "México", "Colombia", "Chile", "Perú", "Venezuela", "Estados Unidos", "Reino Unido", "Francia", "Alemania", "Italia", "Brasil", "Canadá", "Australia" };
            foreach (string pais in paises)
            {
                cmbPais.Items.Add(pais);
            }
        }

        private void btnCargarFoto_Click(object sender, RoutedEventArgs e)
        {
            // Crear un OpenFileDialog para seleccionar la foto del artista
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == true)
            {
                // Cargar la foto seleccionada y mostrarla en el control Image
                rutaFoto = openFileDialog.FileName;
                BitmapImage bitmap = new BitmapImage(new Uri(rutaFoto, UriKind.Absolute));
                imgFoto.Source = bitmap;
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validar los campos de entrada
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(cmbGenero.Text) ||
                string.IsNullOrWhiteSpace(cmbPais.Text) || !int.TryParse(cmbAño.Text, out int año))
            {
                MessageBox.Show("Por favor, completa todos los campos correctamente.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Crear un nuevo artista con los detalles ingresados
            NuevoArtista = new Artista
            {
                Nombre = txtNombre.Text,
                Genero = cmbGenero.Text,
                Pais = cmbPais.Text,
                Año = año,
                Foto = rutaFoto, // Asignar la ruta de la foto
                PaginaWeb = txtPaginaWeb.Text // Asignar la página web
            };

            // Cerrar el cuadro de diálogo y establecer el resultado como verdadero
            DialogResult = true;
            Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            // Cerrar el cuadro de diálogo sin hacer nada
            DialogResult = false;
            Close();
        }
    }
}

