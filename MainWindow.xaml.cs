using System.Windows;

namespace MultiWindowDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenOrderButton_Click(object sender, RoutedEventArgs e)
        {
            string customerName = CustomerNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Введите имя клиента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderWindow orderWindow = new OrderWindow(customerName);
            bool? result = orderWindow.ShowDialog();

            if (result == true)
            {
                decimal total = orderWindow.TotalAmount;
                ResultLabel.Text = $"Заказ подтверждён! Итого: {total} руб.";
                OrderHistoryListBox.Items.Add($"{customerName} — {total} руб.");
            }
            else
            {
                ResultLabel.Text = "Заказ отменён.";
            }
        }
    }
}