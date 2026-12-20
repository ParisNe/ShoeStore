using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStore.Other;

namespace ShoeStore.Pages
{
    public partial class OrderWindow : Window
    {
        public class Position
        {
            public int ProductID { get; set; }
            public string Article { get; set; }
            public int Quantity { get; set; }
        }

        private readonly int id;
        private readonly ObservableCollection<Position> items;

        public OrderWindow(OrdersWindow.Order order)
        {
            InitializeComponent();
            id = order?.OrderID ?? 0;
            Title = id == 0 ? "Добавление заказа" : "Редактирование заказа № " + id;
            Remove.Visibility = id == 0 ? Visibility.Collapsed : Visibility.Visible;
            Store.Fill(Clients, "SELECT UserID Id, FullName + N' • ' + [Login] Label FROM Users ORDER BY FullName");
            Store.Fill(Points, "SELECT PointID Id, Address Label FROM PickupPoints ORDER BY Address");
            Store.Fill(Statuses, "SELECT StatusID Id, StatusName Label FROM [Status] ORDER BY StatusID DESC");
            Store.Fill(Products, "SELECT ProductID Id, Article Label FROM Product ORDER BY Article");
            Ordered.SelectedDate = order?.OrderDate ?? DateTime.Today;
            Delivery.SelectedDate = order?.DeliveryDate ?? DateTime.Today.AddDays(1);
            if (order != null)
            {
                Clients.SelectedValue = order.UserID;
                Points.SelectedValue = order.PickupPointID;
                Statuses.SelectedValue = order.StatusID;
                Code.Text = order.PickupCode;
            }
            items = new ObservableCollection<Position>(Store.Read<Position>(@"SELECT i.ProductID,p.Article,i.Quantity
                FROM OrderItems i JOIN Product p ON i.ProductID=p.ProductID WHERE i.OrderID=@p0", id));
            Lines.ItemsSource = items;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Store.Try(() =>
            {
                int count;
                int product = Store.Id(Products);
                if (!int.TryParse(Quantity.Text, out count) || count < 1)
                    throw new ArgumentException("Введите целое количество больше нуля.");
                if (items.Any(x => x.ProductID == product))
                    throw new ArgumentException("Артикул уже добавлен. Измените количество в таблице.");
                items.Add(new Position { ProductID = product, Article = ((Choice)Products.SelectedItem).Label, Quantity = count });
                Quantity.Text = "1";
            });
        }

        private void RemoveLine_Click(object sender, RoutedEventArgs e)
        {
            items.Remove((Position)((Button)sender).DataContext);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Store.Try(() =>
            {
                if (!Lines.CommitEdit() || !Lines.CommitEdit() || items.Count == 0 || items.Any(x => x.Quantity < 1))
                    throw new ArgumentException("Добавьте товары и укажите положительное целое количество.");
                if (!Ordered.SelectedDate.HasValue || !Delivery.SelectedDate.HasValue || Delivery.SelectedDate < Ordered.SelectedDate)
                    throw new ArgumentException("Укажите обе даты. Дата выдачи не может быть раньше заказа.");
                if (string.IsNullOrWhiteSpace(Code.Text))
                    throw new ArgumentException("Введите код получения.");
                object[] values = { Ordered.SelectedDate.Value, Delivery.SelectedDate.Value, Store.Id(Points),
                    Store.Id(Clients), Code.Text.Trim(), Store.Id(Statuses) };
                // Заказ и его позиции изменяются одной транзакцией.
                Store.Change(() =>
                {
                    int key = id;
                    if (key == 0)
                        key = Store.Read<int>(@"INSERT INTO Orders (OrderDate,DeliveryDate,PickupPointID,UserID,PickupCode,StatusID)
                            OUTPUT INSERTED.OrderID VALUES (@p0,@p1,@p2,@p3,@p4,@p5)", values).Single();
                    else
                    {
                        Store.Write(@"UPDATE Orders SET OrderDate=@p0, DeliveryDate=@p1, PickupPointID=@p2,
                            UserID=@p3, PickupCode=@p4, StatusID=@p5 WHERE OrderID=@p6", values.Concat(new object[] { id }).ToArray());
                        Store.Write("DELETE FROM OrderItems WHERE OrderID=@p0", id);
                    }
                    foreach (var item in items)
                        Store.Write("INSERT INTO OrderItems (OrderID,ProductID,Quantity) VALUES (@p0,@p1,@p2)",
                            key, item.ProductID, item.Quantity);
                });
                DialogResult = true;
            });
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!Store.Confirm("Удалить заказ № " + id + " вместе с его составом?"))
                return;
            Store.Try(() =>
            {
                Store.Change(() => Store.Write("DELETE FROM Orders WHERE OrderID=@p0", id));
                DialogResult = true;
            });
        }
    }
}
