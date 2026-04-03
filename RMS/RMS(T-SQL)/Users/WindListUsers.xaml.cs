using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RMS_Business_Layer;

namespace RMS_T_SQL_.Users
{
    /// <summary>
    /// Interaction logic for WindListUsers.xaml
    /// </summary>
    public partial class WindListUsers : Window
    {

        DataTable ListUsers = new DataTable();
        ICollectionView view;


        private void FilterPeople(string text)
        {
            if (ListUsers == null || ListUsers.Rows.Count < 0) return;
            DataView dv = ListUsers.DefaultView;

            if (string.IsNullOrWhiteSpace(text))
            {
                dv.RowFilter = "";
                return;
            }

            var selectedItem = (ComboBoxItem)cbFilterType.SelectedItem;
            string colName = selectedItem.Tag.ToString();
            string safeText = text.Replace("'", "''");

            if (colName == "UserID")
            {
                if (int.TryParse(safeText, out int id))
                    dv.RowFilter = $"{colName} = {id}";
            }
            else
            {
                dv.RowFilter = $"{colName} LIKE '%{safeText}%'";
            }
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.TextBox txt)
            {
                if (ListUsers == null) return;

                FilterPeople(txt.Text);
            }


        }

        void LoadData()
        {
            ListUsers = clsUser.GetAllUsers();
            if (ListUsers.Rows.Count > 0)
            {
                lvUsers.ItemsSource = ListUsers.DefaultView;
                view = CollectionViewSource.GetDefaultView(lvUsers.ItemsSource);

            }

        }

        public WindListUsers()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            WnAddEditUser wnAddEditUser = new WnAddEditUser();
            wnAddEditUser.ShowDialog();
        }


        private void txtSearch_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (cbFilterType.SelectedItem is ComboBoxItem selectedItem)
            {
                string filter = selectedItem.Content.ToString();

                switch (filter)
                {
                    case "Person ID":
                    case "Phone":
                        e.Handled = !char.IsDigit(e.Text[0]);
                        break;

                    case "Full Name":
                        e.Handled = !Regex.IsMatch(e.Text, @"^[a-zA-Z\s]+$");
                        break;

                    case "Email":
                        e.Handled = false;
                        break;
                }
            }
        }

        private void DeletePerson_MouseDown(object sender, MouseButtonEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
               "Are you sure you want to delete this user?",
               "Confirm Delete",
               MessageBoxButton.YesNo,
               MessageBoxImage.Warning
           );

            if (result == MessageBoxResult.Yes)
            {


                Border border = sender as Border;

                if (border != null)
                {

                    DataRowView row = border.DataContext as DataRowView;

                    if (row != null)
                    {
                        int personID = Convert.ToInt32(row["PersonID"]);

                        if (clsPerson.DeletePerson(personID))
                        {
                            MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButton.OK, MessageBoxImage.Information);
                            Window_Loaded(null, null);
                        }

                        else
                            MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButton.OK, MessageBoxImage.Information);

                    }
                }
            }





        }

        private void txtSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}
