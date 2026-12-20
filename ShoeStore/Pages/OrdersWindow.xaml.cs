using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStore.Other;

namespace ShoeStore.Pages
{
    public partial class OrdersWindow : Window
    {
        public class Order
        {
            public int OrderID { get; set; }
            public DateTime OrderDate { get; set; }
            public DateTime DeliveryDate { get; set; }
            public int UserID { get; set; }
            public int PickupPointID { get; set; }
            public int StatusID { get; set; }
            public string PickupCode { get; set; }
            public string Address { get; set; }
            public string FullName { get; set; }
            public string StatusName { get; set; }
            public string Articles { get; set; }
            public string Heading => "Заказ № " + OrderID + "   •   " + StatusName;
        }

        public class Line
        {
            public int OrderID { get; set; }
            public string Article { get; set; }
            public int Quantity { get; set; }
        }

        public OrdersWindow()
        {
            InitializeComponent();
            Add.Visibility = Store.Admin ? Visibility.Visible : Visibility.Collapsed;
            RefreshOrders();
        }

        private void RefreshOrders()
        {
            if (!Store.Staff)
                return;
            OrderList.ItemsSource = null;
            var orders = Store.Read<Order>(@"SELECT o.*, u.FullName, p.Address, s.StatusName
                FROM Orders o JOIN Users u ON u.UserID=o.UserID JOIN PickupPoints p ON p.PointID=o.PickupPointID
                JOIN [Status] s ON s.StatusID=o.StatusID ORDER BY o.OrderID DESC");
            var lines = Store.Read<Line>(@"SELECT i.OrderID, p.Article, i.Quantity FROM OrderItems i
                JOIN Product p ON p.ProductID=i.ProductID ORDER BY i.ProductID").ToLookup(i => i.OrderID);
            foreach (var order in orders)
                order.Articles = string.Join(",  ", lines[order.OrderID].Select(i => i.Article + " × " + i.Quantity));
            OrderList.ItemsSource = orders;
            Summary.Text = "Всего заказов — " + orders.Count + (Store.Admin ? ". Нажмите на заказ для изменения." : ". Режим просмотра.");
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)((Button)sender).DataContext;
            if (Store.Admin)
                Edit(order);
            else
                MessageBox.Show(order.Articles + Environment.NewLine + order.Address, order.Heading,
                    MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Edit(null);
        }

        private void Edit(Order order)
        {
            if (!Store.Admin)
                return;
            Store.Try(() =>
            {
                var dialog = new OrderWindow(order) { Owner = this };
                if (dialog.ShowDialog() == true)
                    RefreshOrders();
            });
        }
    }
}
