using System.Collections.Generic;
using System.Windows;

namespace MultiWindowDemo
{
    public partial class DetailsWindow : Window
    {
        public DetailsWindow(List<string> items)
        {
            InitializeComponent();
            UpdateItems(items);
        }

        public void UpdateItems(List<string> items)
        {
            ItemsListBox.Items.Clear();

            if (items.Count == 0)
            {
                ItemsListBox.Items.Add("— ничего не выбрано —");
                return;
            }

            foreach (var item in items)
                ItemsListBox.Items.Add(item);
        }
    }
}