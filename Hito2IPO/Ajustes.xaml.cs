using System;
using System.Windows;

namespace Hito2IPO
{
    public partial class Ajustes : Window
    {
        public Ajustes()
        {
            InitializeComponent();
        }

        private void ModoOscuro_Checked(object sender, RoutedEventArgs e)
        {
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Hito2IPO;component/DarkTheme.xaml") });
            PropagarCambioDeTema();
        }

        private void ModoOscuro_Unchecked(object sender, RoutedEventArgs e)
        {
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Hito2IPO;component/LightTheme.xaml") });
            PropagarCambioDeTema();
        }

        private void PropagarCambioDeTema()
        {
            foreach (Window window in Application.Current.Windows)
            {
                window.Resources.MergedDictionaries.Clear();
                foreach (ResourceDictionary dict in Application.Current.Resources.MergedDictionaries)
                {
                    window.Resources.MergedDictionaries.Add(dict);
                }
            }
        }
    }
}








