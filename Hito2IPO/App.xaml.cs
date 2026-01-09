using System.Windows;
using System;

namespace Hito2IPO
{
    public partial class App : Application
    {
        // Cambiar el tema global de la aplicación
        public void ChangeTheme(bool isDarkMode)
        {
            // Crear un nuevo diccionario de recursos
            ResourceDictionary newTheme = new ResourceDictionary();

            if (isDarkMode)
            {
                // Ruta para el tema oscuro
                newTheme.Source = new Uri("pack://application:,,,/DarkTheme.xaml", UriKind.Absolute);
            }
            else
            {
                // Ruta para el tema claro
                newTheme.Source = new Uri("pack://application:,,,/LightTheme.xaml", UriKind.Absolute);
            }

            // Limpiar los diccionarios de recursos existentes
            Resources.MergedDictionaries.Clear();

            // Agregar el nuevo diccionario de recursos al conjunto global
            Resources.MergedDictionaries.Add(newTheme);
        }
    }
}




