using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PB95_Worm
{
    /// <summary>
    /// Interaction logic for Themes.xaml
    /// </summary>

    public partial class Themes : Window
    {
        public Themes()
        {
            InitializeComponent();

            switch(Images.CurrentTheme)
            {
                case 1:
                    ChkDefault.IsChecked = true;
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EBEBEB"));
                    break;
                case 2:
                    Noir.IsChecked = true;
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#323232"));
                    break;
                case 3:
                    Blue.IsChecked = true;
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#009ADD"));
                    break;
                case 4:
                    Light.IsChecked = true;
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0EFF6"));
                    break;
                case 5:
                    Classic.IsChecked = true;
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D9D5CC"));
                    break;
            }

            UpdatePreview();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdatePreview();
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdatePreview();
        }

        // Prévisualisation des thèmes

        private void UpdatePreview()
        {
            string? imageName = null;

            if (ChkDefault.IsChecked == true)
                imageName = "PreDefault.png";
            else if (Noir.IsChecked == true)
                imageName = "PreNoir.png";
            else if (Blue.IsChecked == true)
                imageName = "PreBlue.png";
            else if (Light.IsChecked == true)
                imageName = "PreLight.png";
            else if (Classic.IsChecked == true)
                imageName = "PreClassic.png";

            if (imageName == null)
            {
                ThemesPreview.Source = null;
                return;
            }

            var uri = new Uri(
                $"pack://application:,,,/assets/themes/{imageName}",
                UriKind.Absolute
            );

            ThemesPreview.Source = new BitmapImage(uri);
        }

        // Appliquer le thème 

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            int selectedTheme = 1;

            Color? targetColor = null;

            if (ChkDefault.IsChecked == true)
            {
                selectedTheme = 1;
                targetColor = (Color)ColorConverter.ConvertFromString("#FFFFFF");
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EBEBEB"));
                Application.Current.Resources["GridBackground"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EBEBEB"));
            }

            else if (Noir.IsChecked == true)
            {
                selectedTheme = 2;
                targetColor = (Color)ColorConverter.ConvertFromString("#323232");
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#323232"));
                Application.Current.Resources["GridBackground"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8A8A8A"));
            }
            else if (Blue.IsChecked == true)
            {
                selectedTheme = 3;
                targetColor = (Color)ColorConverter.ConvertFromString("#009ADD");
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#009ADD")); 
                Application.Current.Resources["GridBackground"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4D4D4"));

            }
            else if (Light.IsChecked == true)
            {
                selectedTheme = 4;
                targetColor = (Color)ColorConverter.ConvertFromString("#E0EFF6");
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0EFF6"));
                Application.Current.Resources["GridBackground"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
            }
            else if (Classic.IsChecked == true) 
            {
                selectedTheme = 5;
                targetColor = (Color)ColorConverter.ConvertFromString("#D9D5CC");
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D9D5CC"));
                Application.Current.Resources["GridBackground"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D9D5CC"));
            }

            Images.CurrentTheme = selectedTheme;

            // Conversion vers MainWindow.xaml

            if (targetColor.HasValue && Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Background = new SolidColorBrush(targetColor.Value);
            }
        }
    }
}
