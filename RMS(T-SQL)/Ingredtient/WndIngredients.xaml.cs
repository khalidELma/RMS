using System;
using System.Collections.Generic;
using System.Data;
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

namespace RMS_T_SQL_.Ingredtient
{
    /// <summary>
    /// Interaction logic for Ingredients.xaml
    /// </summary>
    public partial class Ingredients : UserControl
    {
        public Ingredients()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {


          

            DataTable dt =clsIngredients.GetAllItems();
            foreach (DataRow row in dt.Rows)
            {
                var item = new
                {
                    IngredientID = Convert.ToInt32(row["IngredientID"]),
                    IngredientName = row["IngredientName"].ToString(),
                    CategoryName = row["GategoriesName"].ToString(),
                    Quantity = row["Quantity"].ToString(),
                    ExpirationDate = row["ExpirationDate"].ToString(),
                    ImagePath = row["ImagePath"].ToString()
                };
                lvIngredients.Items.Add(item);
            }
        }

        private void UserControl_Loaded_1(object sender, RoutedEventArgs e)
        {
            DataTable dt = clsIngredients.GetAllItems();
            foreach (DataRow row in dt.Rows)
            {
                var item = new
                {
                    IngredientID = Convert.ToInt32(row["IngredientID"]),
                    IngredientName = row["IngredientName"].ToString(),
                    CategoryName = row["GategoriesName"].ToString(),
                    Quantity = row["Quantity"].ToString(),
                    ExpirationDate = row["ExpirationDate"].ToString(),
                    ImagePath = row["ImagePath"].ToString()
                };
                lvIngredients.Items.Add(item);
            }
        }
    }
}
