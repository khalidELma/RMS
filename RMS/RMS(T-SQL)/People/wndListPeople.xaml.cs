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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RMS_Business_Layer;
using TextBox = System.Windows.Forms.TextBox;
using DataObject = System.Windows.DataObject;
using MessageBox = System.Windows.MessageBox;
using DataFormats = System.Windows.DataFormats;
//using TextBox = System.Windows.Forms.TextBox;

namespace RMS_T_SQL_.People
{
    /// <summary>
    /// Interaction logic for wndListPeople.xaml
    /// </summary>
    public partial class wndListPeople : Window
    {

        DataTable ListPeople =new DataTable();
        ICollectionView view;
        public wndListPeople()
        {
            InitializeComponent();
            DataObject.AddPastingHandler(txtSearch, txtSearch_Pasting);

        }

        private void FilterPeople(string text)
        {
            if (ListPeople == null||ListPeople.Rows.Count<0) return;
            DataView dv = ListPeople.DefaultView;

            if (string.IsNullOrWhiteSpace(text))
            {
                dv.RowFilter = "";
                return;
            }

            var selectedItem = (ComboBoxItem)cbFilterType.SelectedItem;
            string colName = selectedItem.Tag.ToString();
            string safeText = text.Replace("'", "''");

            if (colName == "PersonID")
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
                if (ListPeople == null) return;

                FilterPeople(txt.Text);
            }


        }
         
        void LoadData()
        {
            ListPeople = clsPerson.AllPeople();
            if (ListPeople.Rows.Count > 0)
            {
                lvPeople.ItemsSource = ListPeople.DefaultView;
                view = CollectionViewSource.GetDefaultView(lvPeople.ItemsSource);

            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            LoadData();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _AddEditPerson wind = new _AddEditPerson();
            wind.ShowDialog();
            Window_Loaded(null, null);


        }

        private void ShowPersonDetails_MouseDown(object sender, MouseButtonEventArgs e)
        {

            Border border = sender as Border;

            if (border != null)
            {

                DataRowView row = border.DataContext as DataRowView;

                if (row != null)
                {
                    int personID = Convert.ToInt32(row["PersonID"]);

                    PersonDetails personDetails = new PersonDetails(personID);
                    personDetails.ShowDialog();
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
                            MessageBox.Show("User has been deleted successfully", "Deleted",MessageBoxButton.OK,MessageBoxImage.Information);
                            Window_Loaded(null, null);
                        }

                        else
                            MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButton.OK, MessageBoxImage.Information);

                    }
                }
            }


           


        }
        private void EditPerson_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Border border = sender as Border;

            if (border != null)
            {

                DataRowView row = border.DataContext as DataRowView;

                if (row != null)
                {
                    int personID = Convert.ToInt32(row["PersonID"]);

                    _AddEditPerson addEditPerson = new _AddEditPerson(personID);
                    addEditPerson.ShowDialog();
                    Window_Loaded(null, null);

                }
            }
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

        private void txtSearch_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (cbFilterType.SelectedItem is ComboBoxItem selectedItem)
            {
                string filter = selectedItem.Content.ToString();

                if (e.DataObject.GetDataPresent(DataFormats.Text))
                {
                    string pasteText = e.DataObject.GetData(DataFormats.Text) as string;

                    bool isValid = true;

                    switch (filter)
                    {
                        case "Person ID":
                        case "Phone":
                            isValid = Regex.IsMatch(pasteText, @"^\d*$");
                            break;

                        case "Full Name":
                            isValid = Regex.IsMatch(pasteText, @"^[a-zA-Z\s]*$"); 
                            break;

                        case "Email":
                            isValid = true; 
                            break;
                    }

                    if (!isValid)
                    {
                        e.CancelCommand(); 
                    }
                }
                else
                {
                    e.CancelCommand();
                }
            }
        }
        private void txtSearch_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            
        }
    }
}
