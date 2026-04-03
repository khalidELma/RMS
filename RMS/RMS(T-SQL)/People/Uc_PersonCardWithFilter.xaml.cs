using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using RMS_Business_Layer;
using RMS_T_SQL_.Global_Classes;
using MessageBox = System.Windows.MessageBox;

namespace RMS_T_SQL_.People
{
    /// <summary>
    /// Interaction logic for Uc_PersonCardWithFilter.xaml
    /// </summary>
    public partial class Uc_PersonCardWithFilter : System.Windows.Controls.UserControl
    {
        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson = value;
                btnAddPerson.Visibility = _ShowAddPerson==true? Visibility.Visible: Visibility.Collapsed;
            }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                boFilter.Visibility = _FilterEnabled == true ? Visibility.Visible: Visibility.Collapsed;
            }
        }
        public int PersonID
        {
            get { return personCard.PersonID; }
        }
        public clsPerson SelectedPersonInfo
        {
            get { return personCard.SelectedPersonInfo; }
        }
        public Uc_PersonCardWithFilter()
        {
            InitializeComponent();
        }
        public void LoadPersonInfo(int PersonID)
        {

            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = PersonID.ToString();
            FindNow();
        }
        public void LoadPersonInfo(string NationalNo)
        {

            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = NationalNo;
            FindNow();
        }
        private void FindNow()
        {
            switch(cbFilterBy.Text)
            {
                case "PersonID":
                    int Value = 0;
                    if (int.TryParse(txtFilterValue.Text, out Value))
                    {
                        personCard.FindPerson(Value);

                        if(personCard.SelectedPersonInfo == null)
                        {
                            txtFilterValue.Text = "";
                            txtFilterValue.Focus();
                        }

                    }
                    else
                    {
                        MessageBox.Show("Please if you want to Find Person by ID enter Pair Number ");
                        txtFilterValue.Text = "";
                        txtFilterValue.Focus();
                    }
                    break;
                case "National.No":
                    personCard.FindPerson(txtFilterValue.Text);
                    break;

                default:
                    break;
            }
        }
        private void btnFindPerson_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
                MessageBox.Show(
             "Some fields are not valid. Hover over the red icon to see the error.",
             "Validation Error",
             MessageBoxButton.OK,
             MessageBoxImage.Error);

            }

            FindNow();


        }
        private void btnAddPerson_Click(object sender, RoutedEventArgs e)
        {
            _AddEditPerson wndPerson = new _AddEditPerson();
            wndPerson.OnPersonAdded += OnPersonAdded;
            wndPerson.ShowDialog();
           
        }
        public void OnPersonAdded(int personID)
        {
            if (personID != -1)
            {
                personCard.FindPerson(personID);
            }
            else
            {
                txtFilterValue.Focus();
            }
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }
        private void FilterByID_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text))
            {
                txtFilterValue.Focus();
                return;
            }


            if (!clsValidatoin.ValidateInteger(txtFilterValue.Text))
                SetValidationError(txtFilterValue, "Please Enter Number!");
            else
                SetValidationError(txtFilterValue, null);


        }
        private void FilterByNationalNo_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text))
            {
                SetValidationError(txtFilterValue, "Please entre National No!");
                return;
            }
            else
            {
                SetValidationError(txtFilterValue, null);
            }
        }
        private void SetValidationError(DependencyObject target, string errorMessage)
        {
            if (string.IsNullOrEmpty(errorMessage))
            {
                System.Windows.Controls.Validation.ClearInvalid(System.Windows.Data.BindingOperations.GetBindingExpression(target, System.Windows.Controls.TextBox.TextProperty));
            }
            else
            {
                ValidationError validationError = new ValidationError(new ExceptionValidationRule(),
                    System.Windows.Data.BindingOperations.GetBindingExpression(target, System.Windows.Controls.TextBox.TextProperty));
                validationError.ErrorContent = errorMessage;
                System.Windows.Controls.Validation.MarkInvalid(System.Windows.Data.BindingOperations.GetBindingExpression(target, System.Windows.Controls.TextBox.TextProperty), validationError);
            }
        }
        private bool IsValid()
        {
            return !Validation.GetHasError(txtFilterValue);
        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }


    }
}
