using System.Collections.Generic;
using System.Windows;

namespace MultiWindowDemo
{
    public partial class OrderWindow : Window
    {
        public decimal TotalAmount { get; private set; }

        private DetailsWindow? _detailsWindow;

        public OrderWindow(string customerName)
        {
            InitializeComponent();
            WelcomeLabel.Text = $"Здравствуйте, {customerName}!";
        }

        private List<string> GetSelectedItems()
        {
            var items = new List<string>();
            if (BurgerCheckBox.IsChecked == true) items.Add("Бургер — 350 руб.");
            if (PizzaCheckBox.IsChecked == true) items.Add("Пицца — 520 руб.");
            if (DrinkCheckBox.IsChecked == true) items.Add("Напиток — 120 руб.");
            return items;
        }

        private decimal CalcTotal()
        {
            decimal total = 0;
            if (BurgerCheckBox.IsChecked == true) total += 350;
            if (PizzaCheckBox.IsChecked == true) total += 520;
            if (DrinkCheckBox.IsChecked == true) total += 120;
            return total;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            var items = GetSelectedItems();

            if (items.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну позицию!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TotalAmount = CalcTotal();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            var items = GetSelectedItems();

            // Если окно уже открыто — обновляем и показываем
            if (_detailsWindow != null && _detailsWindow.IsLoaded)
            {
                _detailsWindow.UpdateItems(items);
                _detailsWindow.Activate();
                return;
            }

            _detailsWindow = new DetailsWindow(items);

            // Позиционируем рядом с окном заказа
            _detailsWindow.Left = this.Left + this.Width + 10;
            _detailsWindow.Top = this.Top;

            _detailsWindow.Show(); // немодальное окно!
        }
    }
}