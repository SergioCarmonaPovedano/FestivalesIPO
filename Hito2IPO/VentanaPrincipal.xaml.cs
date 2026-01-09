using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Hito2IPO
{
    public partial class VentanaPrincipal : Window
    {
        public ObservableCollection<Festival> Festivales { get; set; }
        public ObservableCollection<Artista> Artistas { get; set; }
        private List<Festival> todosLosFestivales;

        public VentanaPrincipal()
        {
            InitializeComponent();
            Festivales = new ObservableCollection<Festival>();
            Artistas = new ObservableCollection<Artista>();
            todosLosFestivales = new List<Festival>();
            dataGrid.ItemsSource = Festivales;
            dataGridArtistas.ItemsSource = Artistas;

            // Configurar la agrupación por año
            CollectionView view = (CollectionView)CollectionViewSource.GetDefaultView(dataGrid.ItemsSource);
            PropertyGroupDescription groupDescription = new PropertyGroupDescription("Inicio.Year");
            view.GroupDescriptions.Add(groupDescription);
        }

        public void AñadirFestival(Festival festival)
        {
            // Verificar si ya existe un festival con el mismo nombre
            var festivalExistente = todosLosFestivales.FirstOrDefault(f => f.Nombre.Equals(festival.Nombre, StringComparison.OrdinalIgnoreCase));
            if (festivalExistente != null)
            {
                // Incrementar la edición del nuevo festival
                festival.Edicion = festivalExistente.Edicion + 1;
            }
            else
            {
                // Si no existe, es la primera edición
                festival.Edicion = 1;
            }
            Festivales.Add(festival);
            todosLosFestivales.Add(festival); // Añadir a la lista original
            ActualizarArtistas(festival.Artistas);
            ActualizarImagenFestivalSeleccionado(festival.RutaImagen);
            // Seleccionar el festival recién añadido
            dataGrid.SelectedItem = festival;
            dataGrid.ScrollIntoView(festival);
        }

        public void ActualizarArtistas(List<Artista> artistas)
        {
            Artistas.Clear();
            foreach (var artista in artistas)
            {
                Artistas.Add(artista);
            }
        }

        private void btnAñadirFestival_Click(object sender, RoutedEventArgs e)
        {
            // Obtener la lista de todos los artistas únicos
            var todosLosArtistas = todosLosFestivales.SelectMany(f => f.Artistas).Distinct().ToList();

            VentanaFormulario ventanaFormulario = new VentanaFormulario(this, todosLosArtistas);
            ventanaFormulario.ShowDialog(); // Mostrar como modal
        }


        private void btnModificarFestival_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                // Obtener la lista de todos los artistas únicos
                var todosLosArtistas = todosLosFestivales.SelectMany(f => f.Artistas).Distinct().ToList();

                // Crear una instancia del formulario con los datos existentes
                VentanaFormulario ventanaFormulario = new VentanaFormulario(festivalSeleccionado, this, todosLosArtistas);
                ventanaFormulario.ShowDialog();
                // Refrescar la colección de festivales para reflejar los cambios
                dataGrid.Items.Refresh();
                ActualizarArtistas(festivalSeleccionado.Artistas);
                dataGridArtistas.Items.Refresh();
                ActualizarImagenFestivalSeleccionado(festivalSeleccionado.RutaImagen);
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un festival para modificar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void MenuItem_Visualizar_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridArtistas.SelectedItem is Artista artistaSeleccionado)
            {
                VentanaArtista ventanaArtista = new VentanaArtista(artistaSeleccionado.Foto, artistaSeleccionado.PaginaWeb);
                ventanaArtista.ShowDialog();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un artista para visualizar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void btnEliminarFestival_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"¿Estás seguro de que deseas eliminar el festival \"{festivalSeleccionado.Nombre}\"?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    Festivales.Remove(festivalSeleccionado);
                    todosLosFestivales.Remove(festivalSeleccionado); // Eliminar de la lista original
                    MessageBox.Show("Festival eliminado correctamente.", "Eliminación exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un festival para eliminar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                txtOrganizadores.Text = festivalSeleccionado.Organizadores;
                txtSponsors.Text = festivalSeleccionado.Sponsors;
                txtNormas.Text = festivalSeleccionado.txtNormas;
                //txtVideosPromocionales.Text = festivalSeleccionado.VideosPromocionales;

                if (!string.IsNullOrEmpty(festivalSeleccionado.RutaImagen))
                {
                    try
                    {
                        BitmapImage bitmap = new BitmapImage(new Uri(festivalSeleccionado.RutaImagen, UriKind.Absolute));
                        imgFestivalSeleccionado.Source = bitmap;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"No se pudo cargar la imagen: {ex.Message}");
                    }
                }

                // Actualizar el DataGrid de artistas
                ActualizarArtistas(festivalSeleccionado.Artistas);
            }
            else
            {
                // Limpiar los controles cuando no hay selección
                txtOrganizadores.Text = string.Empty;
                txtSponsors.Text = string.Empty;
                //(txtVideosPromocionales.Text = string.Empty;
                imgFestivalSeleccionado.Source = null;
                // Limpiar el DataGrid de artistas
                Artistas.Clear();
            }
        }

        private void btnPerfil_Click(object sender, RoutedEventArgs e)
        {
            Perfil ventanaPerfil = new Perfil();
            ventanaPerfil.Show();
        }

        private void btnAjustes_Click(object sender, RoutedEventArgs e)
        {
            Ajustes ventanaAjustes = new Ajustes();
            ventanaAjustes.Show();
        }

        private void btnAyuda_Click(object sender, RoutedEventArgs e)
        {
            VentanaAyuda ventanaAyuda = new VentanaAyuda();
            ventanaAyuda.Show();
        }


        private void ActualizarImagenFestivalSeleccionado(string rutaImagen)
        {
            if (!string.IsNullOrEmpty(rutaImagen))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage(new Uri(rutaImagen, UriKind.Absolute));
                    imgFestivalSeleccionado.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo cargar la imagen: {ex.Message}");
                }
            }
            else
            {
                imgFestivalSeleccionado.Source = null;
            }
        }

        private void MenuItem_Cancelar_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Cancelado";
                dataGrid.Items.Refresh();
            }
        }

        private void MenuItem_Finalizar_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Finalizado";
                dataGrid.Items.Refresh();
            }
        }

        private void MenuItem_Reactivar_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Activo";
                dataGrid.Items.Refresh();
            }
        }
        private void MenuItem_Confirmado_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridArtistas.SelectedItem is Artista artistaSeleccionado)
            {
                artistaSeleccionado.Estado = "Confirmado";
                dataGridArtistas.Items.Refresh();
            }
        }

        private void MenuItem_Cancelado_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridArtistas.SelectedItem is Artista artistaSeleccionado)
            {
                artistaSeleccionado.Estado = "Cancelado";
                dataGridArtistas.Items.Refresh();
            }
        }
        private void MenuItem_Planificado_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Planificado";
                dataGrid.Items.Refresh();
            }
        }

        private void MenuItem_Pasado_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Pasado";
                dataGrid.Items.Refresh();
            }
        }

        private void MenuItem_CanceladoFestival_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Cancelado";
                dataGrid.Items.Refresh();
            }
        }

        private void MenuItem_Aplazado_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                festivalSeleccionado.Estado = "Aplazado";
                dataGrid.Items.Refresh();
            }
        }
        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Festival festivalSeleccionado)
            {
                var datePicker = sender as DatePicker;
                if (datePicker != null)
                {
                    DateTime? nuevaFecha = datePicker.SelectedDate;
                    if (nuevaFecha.HasValue)
                    {
                        if (nuevaFecha.Value < festivalSeleccionado.Inicio || nuevaFecha.Value > festivalSeleccionado.FechaFin)
                        {
                            MessageBox.Show("La fecha de actuación debe estar entre la fecha de inicio y la fecha de fin del festival.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            // Revertir el valor del DatePicker
                            datePicker.SelectedDate = (DateTime?)e.RemovedItems[0];
                        }
                    }
                }
            }
        }




    }

    public class Artista
    {
        public string Nombre { get; set; }
        public string Genero { get; set; }
        public string Pais { get; set; }
        public int Año { get; set; }
        public string Foto { get; set; } // Nueva propiedad para la foto del artista
        public string PaginaWeb { get; set; } // Nueva propiedad para la página web del artista
        public string Estado { get; set; } // Nueva propiedad para el estado del artista
        public DateTime DiaActuacion { get; set; } // Nueva propiedad para el día de actuación
    }



    public class Festival
    {
        public string Nombre { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public string Lugar { get; set; }
        public int Edicion { get; set; }
        public decimal Precio { get; set; }
        public string Organizadores { get; set; }
        public string Sponsors { get; set; }
        public string VideosPromocionales { get; set; }
        public string RutaImagen { get; set; }
        public string txtNormas { get; set; }
        public List<Artista> Artistas { get; set; }
    }


}

