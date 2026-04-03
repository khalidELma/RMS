using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using RMS_Business_Layer;
using RMS_BusinessLayer;
using static RMS_BusinessLayer.clsIngredients;
using Path = System.IO.Path;

namespace RMS_T_SQL_.Menue
{
    /// <summary>
    /// Interaction logic for WnAddItem.xaml
    /// </summary>
    public partial class WnAddItem : Window
    {

        public enum enMode { AddNew = 0, Update = 1 }
        private     enMode  _Mode;
        clsMenuItem _Item = new clsMenuItem();
        int _ItemID = -1;


        DataTable dtVegetables              = new DataTable() ; 
        DataTable dtFruits                  = new DataTable() ;
        DataTable dtDairy_products          = new DataTable() ;
        DataTable dtOther_ingredients       = new DataTable() ;
        DataTable dtSelectedCategory        = new DataTable() ;
        List<clsProductIngredient> ProductIngredient;


     

        public WnAddItem()
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _ItemID = 17;


        }

        private void _RefreshResetPersonInfo()
        {

            LoadAllCategoriesAsync();
            _FillItemCategoryInComboBox();
            _FillIngredientsCategoryInComboBox();

            ProductIngredient =new List<clsProductIngredient>();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Item";
                _Item = new clsMenuItem();
            }
            else
            {
                lblTitle.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0C09FF"));
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0C09FF"));
                    lblTitle.Text = "Update Item";
            }

            LbItemID.Text = "[000]";
            TxItemName.Text = "";
            TxPeice.Text = "";
            TxQuantity.Text = "";


        }

        void _FillItemCategoryInComboBox()
        {
            DataTable _DTable = clsItemCategories.AllCategories();
            foreach (DataRow dr in _DTable.Rows)
            {

                CbCategory.Items.Add(dr["CategoryName"]);
            }
            if (CbCategory.Items.Count > 0)
                CbCategory.SelectedIndex = 0;
        }
        public void LoadItemsFromDataTable(DataTable table)
        {
           
            dtSelectedCategory = table.Copy();

            cmboIngredient.ItemsSource = table.DefaultView;
            if (!(table == null || table.Rows.Count == 0)) 
                 cmboIngredient.SelectedIndex = 0;

        }
        void _FillIngredientsCategoryInComboBox()
        {


            DataTable _DTable = clsIngredientsCategories.GetAllIngredientsCategories();
            foreach (DataRow dr in _DTable.Rows)
            {
                cmboIngredientsCategory.Items.Add(dr["GategoriesName"]);
            }
            if (cmboIngredientsCategory.Items.Count > 0)
                cmboIngredientsCategory.SelectedIndex = 1;
        }

        void _FillProductIngredient(List<clsProductIngredient> list)
        {

            foreach (var ingredient in list)
            { 
                //set The Ingredient into list View
                var item = new
                {
                    CategoryName = ingredient._ingredient.Category._CategoryName,
                    IngredientName = ingredient._ingredient._IngredientsName,
                    ImagePath = ingredient._ingredient._ImagePath,
                    Quantity = ingredient._QuantityUsed
                };
                lvIngredients.Items.Add(item);

            }


        }
        void LoadData()
        {
          
            if (_Mode == enMode.AddNew)
            {
                _Item = new clsMenuItem();
                return;
            }

            _Item = clsMenuItem.Find(_ItemID);
            if (_Item == null)
                    return;


            LbItemID.Text = _Item._ItemID.ToString();
            TxItemName.Text = _Item._ItemName;
            TxPeice.Text = _Item._Price.ToString();
            if (_Item._ImagePath != "")
            {
                pbItem.Source = new BitmapImage(new Uri(_Item._ImagePath, UriKind.Absolute)); 
            }

            ProductIngredient =_Item._ProductIngredient;
            _FillProductIngredient(_Item._ProductIngredient);



        }
        private async void LoadAllCategoriesAsync()
        {

            dtVegetables        = await Task.Run(() => clsIngredients.GetIngredientByCategories(eIngredientsCategories.Vegetables));
            dtFruits            = await Task.Run(() => clsIngredients.GetIngredientByCategories(eIngredientsCategories.Fruits));
            dtDairy_products    = await Task.Run(() => clsIngredients.GetIngredientByCategories(eIngredientsCategories.Dairy_Products));
            dtOther_ingredients = await Task.Run(() => clsIngredients.GetIngredientByCategories(eIngredientsCategories.Other_Ingredients));

            UpdateComboBoxByCategory();
        }
        private void UpdateComboBoxByCategory()
        {
            switch (cmboIngredientsCategory.SelectedItem?.ToString())
            {
                case "Vegetables":
                    LoadItemsFromDataTable(dtVegetables);
                    break;

                case "Fruits":
                    LoadItemsFromDataTable(dtFruits);
                    break;

                case "Dairy products":
                    LoadItemsFromDataTable(dtDairy_products);
                    break;

                case "Other ingredients":

                    LoadItemsFromDataTable(dtOther_ingredients);
                    break;
            }
        }

        private void SetImage_Click(object sender, RoutedEventArgs e)
        {

            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.FilterIndex = 1;
            openFileDialog.RestoreDirectory = true;

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                string selectedFilePath = openFileDialog.FileName;

                string imagesFolder = "RMS_Items_Image";
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string destFileName = Guid.NewGuid().ToString() + Path.GetExtension(selectedFilePath);
                string destFilePath = Path.Combine(imagesFolder, destFileName);

                File.Copy(selectedFilePath, destFilePath);


                _Item._ImagePath = destFilePath;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad; 
                bitmap.UriSource = new Uri(destFilePath, UriKind.RelativeOrAbsolute);
                bitmap.EndInit();
                bitmap.Freeze(); 

                pbItem.Source = bitmap; 
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _RefreshResetPersonInfo();
            if(_Mode == enMode.Update )
                  LoadData();
        }

        private void cmboIngredientsCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateComboBoxByCategory();
        }

        private  void Button_Click_1(object sender, RoutedEventArgs e)
        {
           

            string Category = cmboIngredientsCategory.Text;
            string IngredientName="" ;
            string ImagePath="" ;
            if (cmboIngredient.SelectedItem is DataRowView row)
            {
                 IngredientName = row["IngredientName"].ToString();
                 ImagePath = row["ImagePath"].ToString();
            }
            int  Quantity = Convert.ToInt32(TxQuantity.Text);
            if(SelectedIngredients(IngredientName, Quantity))
            {

                 var item = new
            {
                CategoryName = Category,
                IngredientName = IngredientName,
                ImagePath = ImagePath,
                Quantity = Quantity
            };
                   lvIngredients.Items.Add(item);

            }

           

        }

        bool SelectedIngredients(string IngredientName, int Quantity)
        {
            DataRow[] row = dtSelectedCategory.Select($"IngredientName = '{IngredientName}'");
            int ingredientID = (int)row[0]["IngredientID"];

            var existing = ProductIngredient.FirstOrDefault(p => p._IngredientID == ingredientID);
            if (existing == null)
            {
                clsProductIngredient ingredient = new clsProductIngredient(ingredientID, Quantity);
                ProductIngredient.Add(ingredient);
                return true;
            }
            else
            {
                existing._QuantityUsed = Quantity;
                return false;
            }
        }


        void Delete_Ingredient(object sender, RoutedEventArgs e)
        {
            int ingredientIdToRemove = 5;

            ProductIngredient.RemoveAll(pi => pi._IngredientID == ingredientIdToRemove);

        }
        private void ButClose_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ButSave_Click(object sender, RoutedEventArgs e)
        {
            int ItemCategory = clsItemCategories.GetCategoryIDByCategoryName(CbCategory.Text);
            if (ItemCategory <= 0)
            {
                //MessageBox.Show("This Item Category Is not exist");
                return;
            }
               

            _Item._CategoryID = ItemCategory;

            _Item._ItemName = TxItemName.Text;
            _Item._Price = Convert.ToDecimal(TxPeice.Text);


            if (pbItem.Source is BitmapImage bitmap && !string.IsNullOrEmpty(bitmap.UriSource.LocalPath))
            {
                _Item._ImagePath = bitmap.UriSource.LocalPath;
            }
            _Item._ProductIngredient = ProductIngredient ;

            

            if (_Item.Save())
            {
                LbItemID.Text = _Item._ItemID.ToString();



            }
            else
            {

            }


        }

        private void TxItemName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxItemName.Text == string.Empty )
            {
                TxItemName.Text = "Error";
            }
         
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
