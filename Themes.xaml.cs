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
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdatePreview();
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdatePreview();
        }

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

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
