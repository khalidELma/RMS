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
using Xceed.Wpf.Toolkit;

namespace RMS_T_SQL_
{
    /// <summary>
    /// Interaction logic for ItemCardControl.xaml
    /// </summary>
    public partial class ItemCardControl : UserControl
    {
        public event EventHandler<ItemEventArgs> ItemAdded;


        public decimal Price = 0;
        public int CategoryID = 0;


        public ItemCardControl()
        {
            InitializeComponent();
        }
        public ItemCardControl(clsMenuItem item)
        {


            InitializeComponent();

            
            CategoryID = item._CategoryID;
            LoadItemData(item);
        }

        private void LoadItemData(clsMenuItem _Item)
        {
            if (_Item == null)
                return;

            lblUserName.Text = _Item._ItemName;
            lbItemPrice.Text = _Item._Price.ToString("0.00");
            Price = _Item._Price;
            if (!string.IsNullOrEmpty (_Item._ImagePath))
            {
                ItemImage.Source = new BitmapImage(new Uri(_Item._ImagePath, UriKind.Absolute));

            }

        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {

            lbItemPrice.Text = (Price).ToString();
        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        {
            lbItemPrice.Text = ((Price + 3)).ToString();

        }

        private void RadioButton_Checked_2(object sender, RoutedEventArgs e)
        {
            lbItemPrice.Text = ((Price + 8)).ToString();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string name = lblUserName.Text;
            decimal price = decimal.Parse(numericUpDown.Text) * decimal.Parse(lbItemPrice.Text);
            int quantity = Convert.ToInt32(numericUpDown.Text);

            ItemAdded?.Invoke(this, new ItemEventArgs(name, price, quantity,ItemImage.Source.ToString()));
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(numericUpDown.Text) < 10)
            {

                numericUpDown.Text = (Convert.ToInt32(numericUpDown.Text) +1 ).ToString();
            }

            
        }

        public class ItemEventArgs : EventArgs
        {
            public string _ItemName { get; }
            public decimal _ItemPrice { get; }
            public float _ItemQNT { get; }

            public string _ItemImage { get; }


            public ItemEventArgs(string ItemName, decimal ItemPrice, int ItemQNT, string itemImage)
            {
                _ItemName = ItemName;
                _ItemPrice = ItemPrice;
                _ItemQNT = ItemQNT;
                _ItemImage = itemImage;
            }

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(numericUpDown.Text) >1)
            {

                numericUpDown.Text = (Convert.ToInt32(numericUpDown.Text) - 1).ToString();
                lbItemPrice.Text = (decimal.Parse(numericUpDown.Text) * Price).ToString();

            }

        }
    }

   
}
