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
using RMS_BusinessLayer;
using System.Collections.ObjectModel;
using System.ComponentModel;



namespace RMS_T_SQL_.Menue
{

    /// <summary>
    /// Interaction logic for Uc_Menu.xaml
    /// </summary>
    public partial class Uc_Menu : UserControl
    {


        public class OrderItem : INotifyPropertyChanged
        {
            private int _quantity;
            public int Quantity
            {
                get => _quantity;
                set
                {
                    if (_quantity != value)
                    {
                        _quantity = value;
                        OnPropertyChanged(nameof(Quantity));
                        OnPropertyChanged(nameof(TotalPrice)); // لتحديث المجموع تلقائياً
                    }
                }
            }

            public int FixPrice;

            private decimal _price;
            public decimal Price
            {
                get => _price;
                set
                {
                    if (_price != value)
                    {
                        _price = value;
                        OnPropertyChanged(nameof(Price));
                        OnPropertyChanged(nameof(TotalPrice)); // لتحديث المجموع تلقائياً
                    }
                }
            }

            public decimal TotalPrice => Quantity * Price;

            public string Name { get; set; }
            public string ImagePath { get; set; }

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }


        static decimal TotalPrice = 0;


        public ObservableCollection<OrderItem> OrderItems { get; set; }
        = new ObservableCollection<OrderItem>();

        Dictionary<int,OrderItem> OrderList = new Dictionary<int, OrderItem>();

        public Uc_Menu()
        {
            InitializeComponent();
            this.DataContext = this; 
        }
        async Task LoadItemAsync()
       {
            WpItemList.Children.Clear();

            var items = await Task.Run(() => clsMenuItem.GetAllItems());

            foreach (var item in items)
            {
                var card = new ItemCardControl(item);
                card.Margin = new Thickness(15);
                card.ItemAdded += Card_AddToOrderClicked; 

                WpItemList.Children.Add(card);
            }
        }

        void FilterItems(int category)
        {
            foreach (UIElement element in WpItemList.Children)
            {
                if (element is ItemCardControl card)
                {
                    bool match = (card.CategoryID == category);
                    card.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
                LoadItemAsync();
        }

        private void Card_AddToOrderClicked(object sender, ItemCardControl.ItemEventArgs  e)
        {

            TotalPrice +=e._ItemPrice;
            lbTotalPrice.Text = TotalPrice.ToString();

            OrderItems.Add(new OrderItem
            {
                Name = e._ItemName,          
                Price = e._ItemPrice,
                ImagePath = e._ItemImage,
                Quantity = (int)e._ItemQNT,
                
            });
        }


        private void MinusQuantity_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var item = btn?.DataContext as OrderItem;

            if (item != null && item.Quantity > 1)
            {
                item.Price = (item.Price / item.Quantity) * (item.Quantity - 1);
                item.Quantity--;
                TotalPrice = ( TotalPrice - (item.Price / item.Quantity) + item.Price);
                lbTotalPrice.Text = TotalPrice.ToString();
            }



        }
        private void AddQuantity_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var item = btn?.DataContext as OrderItem;

            if (item != null && item.Quantity < 10)
            {

                item.Price = (item.Price/ item.Quantity) * (item.Quantity+1);
                item.Quantity++;
                TotalPrice = (TotalPrice - (item.Price / item.Quantity) + item.Price);
                lbTotalPrice.Text = TotalPrice.ToString();


            }

        }
        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var item = btn?.DataContext as OrderItem;


            if (item != null)
            {
                OrderItems.Remove(item);
                TotalPrice -= item.Price;
                lbTotalPrice.Text = TotalPrice.ToString();

            }


        }
    }

}
