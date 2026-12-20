using System;
using System.Collections.Generic;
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
using ShoeStore.Pages;

namespace ShoeStore
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Icon = LoadImage("Icon.ico");
            ShowPage(new LoginPage());
        }

        public void ShowPage(Page page)
        {
            // Замена содержимого окна не оставляет историю переходов после выхода.
            Content = page;
            Title = page.Title + " — ООО «Обувь»";
        }

        public static System.Windows.Media.ImageSource LoadImage(string name)
        {
            foreach (string file in new[] { name, "picture.png" })
            {
                if (string.IsNullOrWhiteSpace(file))
                    continue;

                try
                {
                    string path = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory,
                        "Images", System.IO.Path.GetFileName(file));
                    if (!System.IO.File.Exists(path))
                        continue;

                    var image = new System.Windows.Media.Imaging.BitmapImage();
                    image.BeginInit();
                    image.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    image.UriSource = new System.Uri(path);
                    image.EndInit();
                    image.Freeze();
                    return image;
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }
            }
            return null;
        }
    }
}
