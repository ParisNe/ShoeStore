using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShoeStore.Other
{
    public sealed class Choice
    {
        public int Id { get; set; }
        public string Label { get; set; }
    }

    internal static class Store
    {
        public static string Role { get; set; }
        public static bool Admin => Role == "Администратор";
        public static bool Staff => Admin || Role == "Менеджер";

        public static List<T> Read<T>(string sql, params object[] args)
        {
            return Core.Context.Database.SqlQuery<T>(sql, args).ToList();
        }

        public static void Fill(ComboBox box, string sql)
        {
            box.DisplayMemberPath = "Label";
            box.SelectedValuePath = "Id";
            box.ItemsSource = Read<Choice>(sql);
            box.SelectedIndex = 0;
        }

        public static int Id(ComboBox box)
        {
            if (box.SelectedValue == null)
                throw new ArgumentException("Выберите значение в каждом списке.");
            return (int)box.SelectedValue;
        }

        public static void Write(string sql, params object[] args)
        {
            if (!Admin)
                throw new UnauthorizedAccessException();
            Core.Context.Database.ExecuteSqlCommand(sql, args);
        }

        public static void Change(Action action)
        {
            if (!Admin)
                throw new UnauthorizedAccessException();
            using (var transaction = Core.Context.Database.BeginTransaction())
            {
                action();
                transaction.Commit();
            }
        }

        public static void Try(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                string message = "Проверьте подключение к ShoeStore, уникальность артикула и связанные записи. Обновите список.";
                if (ex is ArgumentException || ex is System.IO.IOException || ex is UnauthorizedAccessException)
                    message = ex.Message;
                MessageBox.Show(message, "Ошибка операции", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message + "\nОтменить удаление будет нельзя.", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }
    }
}
