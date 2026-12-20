using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ShoeStore.Other;

namespace ShoeStore.Pages
{
    public partial class ProductWindow : Window
    {
        public class ProductData
        {
            public string Article { get; set; }
            public int TypeID { get; set; }
            public int CategoryID { get; set; }
            public int SupplierID { get; set; }
            public int ManufacturerID { get; set; }
            public decimal Price { get; set; }
            public int Discount { get; set; }
            public string Photo { get; set; }
            public string Description { get; set; }
            public string Unit { get; set; }
            public string SizeRange { get; set; }
        }

        public class Balance
        {
            public int ShoeSize { get; set; }
            public int StockQuantity { get; set; }
        }

        private readonly int id;
        private readonly ObservableCollection<Balance> rows;
        private readonly string oldPhoto;
        private BitmapSource replacement;
        private readonly string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public ProductWindow(int productId)
        {
            InitializeComponent();
            id = productId;
            Title = id == 0 ? "Добавление товара" : "Редактирование товара • ID " + id;
            Remove.Visibility = id == 0 ? Visibility.Collapsed : Visibility.Visible;
            Store.Fill(Types, "SELECT TypeID Id, TypeName Label FROM ProductTypes ORDER BY TypeName");
            Store.Fill(Categories, "SELECT CategoryID Id, CategoryName Label FROM Categories");
            Store.Fill(Brands, "SELECT ManufacturerID Id, ManufacturerName Label FROM Manufacturers ORDER BY ManufacturerName");
            Store.Fill(Suppliers, "SELECT SupplierID Id, SupplierName Label FROM Suppliers ORDER BY SupplierName");
            rows = new ObservableCollection<Balance>(Store.Read<Balance>(
                "SELECT ShoeSize, StockQuantity FROM ProductStock WHERE ProductID=@p0 ORDER BY ShoeSize", id));
            Stock.ItemsSource = rows;
            if (id != 0)
            {
                var item = Store.Read<ProductData>("SELECT * FROM Product WHERE ProductID=@p0", id).Single();
                Article.Text = item.Article;
                Types.SelectedValue = item.TypeID;
                Categories.SelectedValue = item.CategoryID;
                Suppliers.SelectedValue = item.SupplierID;
                Brands.SelectedValue = item.ManufacturerID;
                Price.Text = item.Price.ToString("F2");
                Discount.Text = item.Discount.ToString();
                Unit.Text = item.Unit;
                Sizes.Text = item.SizeRange;
                Description.Text = item.Description;
                oldPhoto = item.Photo;
            }
            Preview.Source = MainWindow.LoadImage(oldPhoto);
        }

        private void Photo_Click(object sender, RoutedEventArgs e)
        {
            var picker = new OpenFileDialog { Filter = "Фотографии|*.jpg;*.jpeg;*.png;*.bmp" };
            if (picker.ShowDialog(this) != true)
                return;
            try
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(picker.FileName);
                image.EndInit();
                double scale = Math.Min(1, Math.Min(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
                replacement = new TransformedBitmap(image, new ScaleTransform(scale, scale));
                Preview.Source = replacement;
            }
            catch (Exception)
            {
                MessageBox.Show("Выберите исправный файл JPG, PNG или BMP.", "Ошибка чтения фото",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Store.Try(SaveProduct);
        }

        private void SaveProduct()
        {
            if (!Stock.CommitEdit() || !Stock.CommitEdit())
                throw new ArgumentException("Исправьте числа в таблице остатков.");
            decimal price;
            int discount;
            if (Article.Text.Trim() == "" || Unit.Text.Trim() == "" || Sizes.Text.Trim() == "")
                throw new ArgumentException("Заполните артикул, единицу измерения и размерный ряд.");
            if (!decimal.TryParse(Price.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out price) || price > 9999999999.99m || Math.Round(price, 2) != price)
                throw new ArgumentException("Введите цену от 0 до 9 999 999 999,99 с точностью до копеек.");
            if (!int.TryParse(Discount.Text, out discount) || discount < 0 || discount > 100)
                throw new ArgumentException("Укажите целую скидку от 0 до 100.");
            if (rows.Count == 0 || rows.Any(r => r.ShoeSize <= 0 || r.StockQuantity < 0)
                || rows.Select(r => r.ShoeSize).Distinct().Count() != rows.Count || rows.Sum(r => (long)r.StockQuantity) > int.MaxValue)
                throw new ArgumentException("Добавьте хотя бы один положительный размер без повторов и остаток от нуля.");
            if (Store.Read<int>("SELECT COUNT(*) FROM Product WHERE Article=@p0 AND ProductID<>@p1", Article.Text.Trim(), id).Single() > 0)
                throw new ArgumentException("Этот артикул уже используется. Укажите другой.");
            string photo = oldPhoto;
            try
            {
                if (replacement != null)
                {
                    Directory.CreateDirectory(folder);
                    photo = Guid.NewGuid().ToString("N") + ".png";
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(replacement));
                    using (var stream = File.Create(Path.Combine(folder, photo)))
                        encoder.Save(stream);
                }
                Store.Change(() =>
                {
                    object[] values = { Article.Text.Trim(), Store.Id(Types), price, Store.Id(Suppliers),
                        Store.Id(Brands), Store.Id(Categories), discount, Description.Text.Trim(),
                        photo ?? "", Unit.Text.Trim(), Sizes.Text.Trim() };
                    int key = id;
                    if (id == 0)
                        key = Store.Read<int>(@"INSERT INTO Product
                            (Article,TypeID,Price,SupplierID,ManufacturerID,CategoryID,Discount,Description,Photo,Unit,SizeRange)
                            OUTPUT INSERTED.ProductID VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,NULLIF(@p8,''),@p9,@p10)", values).Single();
                    else
                    {
                        Store.Write(@"UPDATE Product SET Article=@p0,TypeID=@p1,Price=@p2,SupplierID=@p3,
                            ManufacturerID=@p4,CategoryID=@p5,Discount=@p6,Description=@p7,Photo=NULLIF(@p8,''),
                            Unit=@p9,SizeRange=@p10 WHERE ProductID=@p11", values.Concat(new object[] { id }).ToArray());
                        Store.Write("DELETE FROM ProductStock WHERE ProductID=@p0", id);
                    }
                    foreach (var row in rows)
                        Store.Write("INSERT INTO ProductStock (ProductID,ShoeSize,StockQuantity) VALUES (@p0,@p1,@p2)",
                            key, row.ShoeSize, row.StockQuantity);
                });
            }
            catch
            {
                if (photo != oldPhoto)
                    File.Delete(Path.Combine(folder, photo));
                throw;
            }
            if (replacement != null)
                Cleanup();
            DialogResult = true;
        }

        private void Cleanup()
        {
            if (string.IsNullOrWhiteSpace(oldPhoto))
                return;
            try
            {
                if (Store.Read<int>("SELECT COUNT(*) FROM Product WHERE Photo=@p0", oldPhoto).Single() == 0
                    && oldPhoto == Path.GetFileName(oldPhoto) && oldPhoto != "picture.png" && !oldPhoto.StartsWith("Icon"))
                    File.Delete(Path.Combine(folder, oldPhoto));
            }
            catch (Exception)
            {
                MessageBox.Show("База обновлена. Проверьте права на удаление старого фото в Images.",
                    "Файл не удалён", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Store.Try(() =>
            {
                if (Store.Read<int>("SELECT COUNT(*) FROM OrderItems WHERE ProductID=@p0", id).Single() != 0)
                    throw new ArgumentException("Товар входит в заказ. Удалять такой товар запрещено.");
                if (!Store.Confirm("Удалить товар с ID " + id + " и его остатки?"))
                    return;
                Store.Change(() => Store.Write("DELETE FROM Product WHERE ProductID=@p0", id));
                Cleanup();
                DialogResult = true;
            });
        }
    }
}
