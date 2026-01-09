using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using static Hito2IPO.VentanaFormulario;

namespace Hito2IPO
{
    public partial class VentanaFormulario : Window
    {
        private VentanaPrincipal _ventanaPrincipal;
        private Festival _festivalOriginal; // Referencia para modo edición
        private List<Artista> artistas;
        private List<Artista> artistasSeleccionados;

        private List<string> organizadores = new List<string>
    {
        "Show Linces Producciones",
        "Live Music",
        "Music Fest Agency",
        "Festival Party"
    };


        // Constructor para edición
        public VentanaFormulario(Festival festival, VentanaPrincipal ventanaPrincipal, List<Artista> todosLosArtistas)
        {
            InitializeComponent();
            _ventanaPrincipal = ventanaPrincipal;
            _festivalOriginal = festival;
            artistas = todosLosArtistas;
            artistasSeleccionados = new List<Artista>();
            LlenarComboBoxCiudades();
            LlenarComboBoxOrganizadores();

            // Rellenar los campos con los datos del festival
            txtNombre.Text = festival.Nombre;
            dpFechaInicio.SelectedDate = festival.Inicio;
            dpFechaFin.SelectedDate = festival.FechaFin;
            cmbCiudad.Text = festival.Lugar;
            txtPrecioEntradas.Text = festival.Precio.ToString();
            cmbOrganizadores.Text = festival.Organizadores;
            txtNormas.Text = festival.txtNormas;
            LlenarListBoxSponsors(festival.Sponsors);
            //txtVideosPromocionales.Text = festival.VideosPromocionales;

            // Mostrar la imagen si existe
            if (!string.IsNullOrEmpty(festival.RutaImagen))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage(new Uri(festival.RutaImagen, UriKind.Absolute));
                    imgFestival.Source = bitmap;
                }
                catch (Exception)
                {
                    MessageBox.Show("No se pudo cargar la imagen.");
                }
            }

            // Seleccionar los artistas en el ListBox
            foreach (var artista in festival.Artistas)
            {
                var artistaSeleccionado = artistas.Find(a => a.Nombre == artista.Nombre);
                if (artistaSeleccionado != null && !artistasSeleccionados.Contains(artistaSeleccionado))
                {
                    artistasSeleccionados.Add(artistaSeleccionado);
                }
            }
        }


        private void LlenarListBoxSponsors(string sponsors)
        {
            var sponsorList = sponsors.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var sponsor in sponsorList)
            {
                var item = listBoxSponsors.Items.Cast<ListBoxItem>().FirstOrDefault(i => i.Content.ToString() == sponsor);
                if (item != null)
                {
                    item.IsSelected = true;
                }
            }
        }
        // Constructor para creación
        public VentanaFormulario(VentanaPrincipal ventanaPrincipal, List<Artista> todosLosArtistas)
        {
            InitializeComponent();
            _ventanaPrincipal = ventanaPrincipal;
            _festivalOriginal = null; // Indica que estamos creando un nuevo festival
            artistas = todosLosArtistas;
            artistasSeleccionados = new List<Artista>();
            LlenarComboBoxCiudades();
            LlenarComboBoxOrganizadores();
        }


        private void listBoxArtistas_Loaded(object sender, RoutedEventArgs e)
        {
            // Cargar datos en el ListBox
            listBoxArtistas.ItemsSource = artistas;

            // Seleccionar los artistas en el ListBox si estamos en modo edición
            if (_festivalOriginal != null)
            {
                foreach (var artista in _festivalOriginal.Artistas)
                {
                    var artistaSeleccionado = artistas.Find(a => a.Nombre == artista.Nombre);
                    if (artistaSeleccionado != null)
                    {
                        listBoxArtistas.SelectedItems.Add(artistaSeleccionado);
                    }
                }
            }
        }

        private void LlenarComboBoxCiudades()
        {
            string[] ciudades = { "Madrid", "Barcelona", "Valencia", "Sevilla", "Zaragoza", "Málaga", "Murcia", "Palma", "Las Palmas", "Bilbao" };
            foreach (string ciudad in ciudades)
            {
                cmbCiudad.Items.Add(ciudad);
            }
        }
        private void listBoxArtistas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Actualizar la lista de artistas seleccionados
            artistasSeleccionados.Clear();
            foreach (var item in listBoxArtistas.SelectedItems)
            {
                artistasSeleccionados.Add((Artista)item);
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validar campos requeridos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(cmbCiudad.Text) ||
                dpFechaInicio.SelectedDate == null || dpFechaFin.SelectedDate == null ||
                string.IsNullOrWhiteSpace(txtPrecioEntradas.Text) || artistasSeleccionados.Count == 0 ||
                string.IsNullOrWhiteSpace(cmbOrganizadores.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos obligatorios.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validar que la fecha de fin sea posterior o igual a la fecha de inicio
            if (dpFechaFin.SelectedDate < dpFechaInicio.SelectedDate)
            {
                MessageBox.Show("La fecha de fin debe ser posterior o igual a la fecha de inicio.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Obtener los sponsors seleccionados
            var sponsorsSeleccionados = listBoxSponsors.SelectedItems.Cast<ListBoxItem>().Select(i => i.Content.ToString()).ToList();
            var sponsorsString = string.Join("/", sponsorsSeleccionados);

            if (_festivalOriginal != null) // Modo edición
            {
                // Actualizar los datos del festival existente
                _festivalOriginal.Nombre = txtNombre.Text;
                _festivalOriginal.Inicio = dpFechaInicio.SelectedDate ?? DateTime.Now;
                _festivalOriginal.FechaFin = dpFechaFin.SelectedDate ?? DateTime.Now;
                //_festivalOriginal.Estado = "Activo"; // Ajustar según la lógica
                _festivalOriginal.Lugar = cmbCiudad.Text;
                //_festivalOriginal.Edicion = edicion.Text; // Cambia si tienes una lógica diferente
                _festivalOriginal.Precio = decimal.TryParse(txtPrecioEntradas.Text, out decimal precio) ? precio : 0;
                _festivalOriginal.Organizadores = cmbOrganizadores.Text;
                _festivalOriginal.txtNormas = txtNormas.Text;


                //_festivalOriginal.Sponsors = listBoxSponsors.Text;
                //_festivalOriginal.VideosPromocionales = txtVideosPromocionales.Text;
                _festivalOriginal.RutaImagen = imgFestival.Source is BitmapImage bitmap ? bitmap.UriSource.LocalPath : null;

                // Guardar los artistas seleccionados
                _festivalOriginal.Artistas = new List<Artista>();
                _festivalOriginal.Artistas.Clear();
                foreach (var artista in artistasSeleccionados)
                {
                    _festivalOriginal.Artistas.Add(artista);
                }
            }
            else // Modo creación
            {

               
                Festival nuevoFestival = new Festival

                {
                    Nombre = txtNombre.Text,
                    Inicio = dpFechaInicio.SelectedDate ?? DateTime.Now,
                    FechaFin = dpFechaFin.SelectedDate ?? DateTime.Now,
                    Estado = "Planificado",
                    Lugar = cmbCiudad.Text,
                    Edicion = 1,
                    Precio = decimal.TryParse(txtPrecioEntradas.Text, out decimal precio) ? precio : 0,
                    Organizadores = cmbOrganizadores.Text,
                    Sponsors = sponsorsString,
                    txtNormas = txtNormas.Text,
                    //VideosPromocionales = txtVideosPromocionales.Text,
                    RutaImagen = imgFestival.Source is BitmapImage bitmap ? bitmap.UriSource.LocalPath : null,
                    Artistas = new List<Artista>()
                    // Actualizar el DataGrid con los artistas seleccionados
                };
                foreach (var artista in artistasSeleccionados)
                {
                    artista.DiaActuacion = dpFechaInicio.SelectedDate ?? DateTime.Now; // Establecer el día de actuación
                    nuevoFestival.Artistas.Add(artista);
                }

                 // Actualizar el DataGrid con los artistas seleccionados
   
                _ventanaPrincipal.AñadirFestival(nuevoFestival);
            }

            

            // Cerrar la ventana
            this.Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            // Cerrar la ventana sin realizar cambios
            this.Close();
        }

        private void btnCargarImagen_Click(object sender, RoutedEventArgs e)
        {
            // Crear un OpenFileDialog para seleccionar la imagen
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == true)
            {
                // Cargar la imagen seleccionada y mostrarla en el control Image
                BitmapImage bitmap = new BitmapImage(new Uri(openFileDialog.FileName));
                imgFestival.Source = bitmap;
            }
        }
        private void MenuItem_Crear_Click(object sender, RoutedEventArgs e)
        {
            // Crear una nueva ventana o cuadro de diálogo para ingresar los detalles del nuevo artista
            Artistas crearArtistaDialog = new Artistas();
            if (crearArtistaDialog.ShowDialog() == true)
            {
                // Obtener los detalles del nuevo artista desde el cuadro de diálogo
                Artista nuevoArtista = crearArtistaDialog.NuevoArtista;
                // Añadir el nuevo artista a la lista de artistas
                artistas.Add(nuevoArtista);
                // Refrescar el ListBox para mostrar el nuevo artista
                listBoxArtistas.Items.Refresh();
            }
        }

        private void MenuItem_Editar_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxArtistas.SelectedItems.Count != 1)
            {
                MessageBox.Show("Por favor, selecciona un único artista para editar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (listBoxArtistas.SelectedItem is Artista artistaSeleccionado)
            {
                // Crear una nueva ventana o cuadro de diálogo para editar los detalles del artista seleccionado
                Artistas editarArtistaDialog = new Artistas(artistaSeleccionado);
                if (editarArtistaDialog.ShowDialog() == true)
                {
                    // Obtener los detalles del artista editado desde el cuadro de diálogo
                    Artista artistaEditado = editarArtistaDialog.NuevoArtista;

                    // Actualizar los detalles del artista en la lista
                    artistaSeleccionado.Nombre = artistaEditado.Nombre;
                    artistaSeleccionado.Genero = artistaEditado.Genero;
                    artistaSeleccionado.Pais = artistaEditado.Pais;
                    artistaSeleccionado.Año = artistaEditado.Año;

                    // Refrescar el ListBox para mostrar los cambios
                    listBoxArtistas.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un artista para editar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }







        private void MenuItem_Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxArtistas.SelectedItem is Artista artistaSeleccionado)
            {
                // Lógica para eliminar el artista seleccionado
                artistas.Remove(artistaSeleccionado);
                listBoxArtistas.Items.Refresh();
                MessageBox.Show($"Artista eliminado: {artistaSeleccionado.Nombre}");
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un artista para eliminar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void txtPrecioEntradas_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Validar que la entrada sea un número o un punto decimal
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtPrecioEntradas_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Validar que el valor completo sea un número con dos decimales
            if (!decimal.TryParse(txtPrecioEntradas.Text, out decimal precio) || precio < 0 || !Regex.IsMatch(txtPrecioEntradas.Text, @"^\d+?(\,\d{1,2})?$"))
            {
                txtPrecioEntradas.Background = System.Windows.Media.Brushes.LightCoral;
            }
            else
            {
                txtPrecioEntradas.Background = System.Windows.Media.Brushes.White;
            }
        }

        private void txtPrecioEntradas_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            // Validar que el valor pegado sea un número o un punto decimal
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!IsTextAllowed(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private static bool IsTextAllowed(string text)
        {
            // Usar una expresión regular para permitir solo números y un punto decimal
            Regex regex = new Regex("[^0-9,]+"); // Solo números y punto decimal
            return !regex.IsMatch(text);
        }
        private void LlenarComboBoxOrganizadores()
        {
            cmbOrganizadores.ItemsSource = organizadores;
        }

        private string ConvertirSeleccionadosAString<T>(IEnumerable<T> seleccionados, Func<T, string> selector)
        {
            return string.Join("/", seleccionados.Select(selector));
        }

    }
}




















