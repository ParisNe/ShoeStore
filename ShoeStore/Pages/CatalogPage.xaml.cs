using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ShoeStore.Other;

namespace ShoeStore.Pages
{
    public partial class CatalogPage : Page
    {
        private List<Card> products;
        private readonly bool staff;

        public CatalogPage(string fullName, string role)
        {
            InitializeComponent();
            FullNameLabel.Text = fullName;
            RoleLabel.Text = role == "Гость" ? "" : role;
            Logo.Source = MainWindow.LoadImage("IconTransparent.png");
            staff = role == "Администратор" || role == "Менеджер";
            Tools.Visibility = staff ? Visibility.Visible : Visibility.Collapsed;
            SortBox.SelectedIndex = 0;
            LoadProducts();
        }

        private void LoadProducts()
        {
            // Суммируем размеры одного артикула, чтобы товар не повторялся в каталоге.
            const string sql = @"SELECT p.ProductID, p.Article, t.TypeName, c.CategoryName,
                m.ManufacturerName, s.SupplierName, p.Price, p.Discount, p.Unit,
                p.Description, p.Photo, p.SizeRange, COALESCE(q.Stock, 0) AS Stock
                FROM dbo.Product p
                JOIN dbo.ProductTypes t ON p.TypeID = t.TypeID
                JOIN dbo.Categories c ON p.CategoryID = c.CategoryID
                JOIN dbo.Manufacturers m ON p.ManufacturerID = m.ManufacturerID
                JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                LEFT JOIN (SELECT ProductID, SUM(StockQuantity) AS Stock
                           FROM dbo.ProductStock GROUP BY ProductID) q ON q.ProductID = p.ProductID
                ORDER BY p.ProductID";
            try
            {
                var cards = Core.Context.Database.SqlQuery<Card>(sql).ToList();
                foreach (var card in cards)
                {
                    card.Picture = MainWindow.LoadImage(card.Photo);
                }

                string previous = SupplierBox.SelectedItem as string;
                products = null;
                var suppliers = cards.Select(p => p.SupplierName).Distinct().OrderBy(n => n).ToList();
                suppliers.Insert(0, "Все поставщики");
                SupplierBox.ItemsSource = suppliers;
                SupplierBox.SelectedIndex = Math.Max(0, suppliers.IndexOf(previous));
                products = cards;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                products = null;
                ProductsList.ItemsSource = null;
                Counter.Text = "Нет подключения";
                MessageBox.Show("Не удалось загрузить каталог. Проверьте подключение к ShoeStore и нажмите «Обновить».",
                    "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (products == null)
                return;

            IEnumerable<Card> result = products;
            if (staff)
            {
                foreach (string word in Search.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    result = result.Where(p => p.SearchText.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                if (SupplierBox.SelectedIndex > 0)
                    result = result.Where(p => p.SupplierName == (string)SupplierBox.SelectedItem);
                if (SortBox.SelectedIndex == 1)
                    result = result.OrderBy(p => p.Stock);
                if (SortBox.SelectedIndex == 2)
                    result = result.OrderByDescending(p => p.Stock);
            }

            var visible = result.ToList();
            ProductsList.ItemsSource = visible;
            Counter.Text = visible.Count == 0 ? "Ничего не найдено" : visible.Count + " из " + products.Count;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var window = (MainWindow)Window.GetWindow(this);
            window.ShowPage(new LoginPage());
        }

        public sealed class Card
        {
            public int ProductID { get; set; }
            public string Article { get; set; }
            public string TypeName { get; set; }
            public string CategoryName { get; set; }
            public string ManufacturerName { get; set; }
            public string SupplierName { get; set; }
            public string Description { get; set; }
            public string Unit { get; set; }
            public string SizeRange { get; set; }
            public string Photo { get; set; }
            public int Stock { get; set; }
            public int Discount { get; set; }
            public decimal Price { get; set; }
            public ImageSource Picture { get; set; }
            public string Heading => CategoryName + "  |  " + TypeName;
            public string SearchText => string.Join(" ", Article, TypeName, CategoryName, ManufacturerName,
                SupplierName, Description, Unit, SizeRange, Photo);
            public string OldPrice => Price.ToString("N2") + " ₽";
            public string FinalPrice => Math.Round(Price * (100 - Discount) / 100m, 2,
                MidpointRounding.AwayFromZero).ToString("N2") + " ₽";
            public Visibility OldVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;
            public Brush RowColor => Stock == 0 ? Brushes.LightBlue : Discount > 15 ? Brushes.SeaGreen : Brushes.White;
        }
    }
}
