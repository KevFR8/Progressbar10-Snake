using System;
using System.Windows;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PB95_Worm
{
    public static class Images
    {

        private static int _currentTheme = 1;

        public static event Action? ThemeChanged;

        public static int CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (value < 1 || value > 5)
                    return;

                _currentTheme = value;
                ReloadAllImages();
            }
        }

        public static ImageSource Empty { get; private set; }
        public static ImageSource Body { get; private set; }
        public static ImageSource Head { get; private set; }
        public static ImageSource Food { get; private set; }
        public static ImageSource DeadBody { get; private set; }
        public static ImageSource DeadHead { get; private set; }

        // UI THEMES

        public static ImageSource RadioBtnChecked { get; private set; }
        public static ImageSource RadioBtnUnChecked { get; private set; }
        public static ImageSource ThemesIconNormal { get; private set; }
        public static ImageSource ThemesIconPressed { get; private set; }
        public static ImageSource ScoreBackground { get; private set; }
        public static ImageSource ApplyBtn { get; private set; }

        static Images()
        {
            LoadAllImages();
        }

        public static void ReloadAllImages()
        {
            LoadAllImages();
            ThemeChanged?.Invoke();
        }

        private static void LoadAllImages()
        {
            Empty = LoadImage("Empty.png");
            Body = LoadImage("Body.png");
            Head = LoadImage("Head.png");
            Food = LoadImage("Food.png");
            DeadBody = LoadImage("DeadBody.png");
            DeadHead = LoadImage("DeadHead.png");
            RadioBtnChecked= LoadImage("rbtn1.png");
            RadioBtnUnChecked = LoadImage("rbtn2.png");
            ThemesIconNormal = LoadImage("thico1.png");
            ThemesIconPressed = LoadImage("thico2.png");
            ScoreBackground = LoadImage("srbg.png");
            ApplyBtn = LoadImage("crbtn.png");

            SyncResources();

        }

        private static void SyncResources()
        {
            if (Application.Current?.Resources == null)
                return;

            Application.Current.Resources["RadioBtnCheckedSource"] = RadioBtnChecked;
            Application.Current.Resources["RadioBtnUnCheckedSource"] = RadioBtnUnChecked;
            Application.Current.Resources["ThemesIconNormalSource"] = ThemesIconNormal;
            Application.Current.Resources["ThemesIconPressedSource"] = ThemesIconPressed;
            
            Application.Current.Resources["ScoreBackground"] = new ImageBrush(ScoreBackground)
            {
                Stretch = Stretch.Uniform
            };

            Application.Current.Resources["ApplyBtn"] = new ImageBrush(ApplyBtn)
            {
                Stretch = Stretch.Fill
            };

        }

        private static ImageSource LoadImage(string fileName)
        {
            string path = $"pack://application:,,,/assets/Art/themes{_currentTheme}/{fileName}";

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.EndInit();
            bitmap.Freeze();

            return bitmap;
        }

    }
}
