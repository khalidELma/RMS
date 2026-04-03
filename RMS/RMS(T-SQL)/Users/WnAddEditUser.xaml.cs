using System;
using System.Collections.Generic;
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
using RMS_Business_Layer;
using RMS_T_SQL_.Global_Classes;
using RMS_T_SQL_.People;
using static RMS_T_SQL_.People.wndListPeople;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;

namespace RMS_T_SQL_.Users
{
    /// <summary>
    /// Interaction logic for WnAddEditUser.xaml
    /// </summary>
    public partial class WnAddEditUser : Window
    {
       private enum enMode { AddNew =1, Update =2 }
       private enMode _Mode;
       private clsUser _User = new clsUser();
       private int _UserID;
       private string _UserName;
        public WnAddEditUser()
        {
            _Mode=enMode.AddNew;
            InitializeComponent();
        }
        public WnAddEditUser(int UserID)
        {
            _Mode =enMode.Update;
            _UserID = UserID;   
            InitializeComponent();
        }
        public WnAddEditUser(string UserName)
        {
            _Mode=enMode.Update;
            _UserName = UserName;
            InitializeComponent();
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_Mode == enMode.Update) {



                Step1_SelectPerson.Visibility = Visibility.Collapsed;
                Step2_UserDetails.Visibility = Visibility.Visible;
                btnNext.Visibility = Visibility.Collapsed;
                btnBack.Visibility = Visibility.Visible;
                btnSave.Visibility = Visibility.Visible;

                btnSave.IsEnabled = true;
                return;


            }

            if (uc_PersonCardWithFilter.PersonID != -1)
            {
                if (clsUser.DoesPersonHaveUser(uc_PersonCardWithFilter.PersonID))
                {

                    MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButton.OK, MessageBoxImage.Error);
                    uc_PersonCardWithFilter.FilterFocus();
                }
                else
                {
                    btnSave.IsEnabled = true;

                    Step1_SelectPerson.Visibility = Visibility.Collapsed;
                    Step2_UserDetails.Visibility = Visibility.Visible;
                    btnNext.Visibility = Visibility.Collapsed;
                    btnBack.Visibility = Visibility.Visible;
                    btnSave.Visibility = Visibility.Visible;
                }

            }
            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButton.OK, MessageBoxImage.Error);
                uc_PersonCardWithFilter.FilterFocus();
            }


        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Step1_SelectPerson.Visibility = Visibility.Visible;
            Step2_UserDetails.Visibility = Visibility.Collapsed;
            btnNext.Visibility = Visibility.Visible;
            btnBack.Visibility = Visibility.Collapsed;
            btnSave.Visibility = Visibility.Collapsed;
        }
        private void ResetDefaultValues()
        {
            if (_Mode == enMode.AddNew) {

                _User = new clsUser();
                lblTitle.Text = "Add New Person";
                _UserID = -1;
                uc_PersonCardWithFilter.FilterEnabled = true;
                btnSave.IsEnabled = false;

                uc_PersonCardWithFilter.FilterFocus();
                return;
            }
            else
            {
                lblTitle.Text = "Update User";

                uc_PersonCardWithFilter.FilterEnabled = false;
                btnSave.IsEnabled = true;

                Step1_SelectPerson.Visibility = Visibility.Collapsed;
                Step2_UserDetails.Visibility = Visibility.Visible;
                btnNext.Visibility = Visibility.Collapsed;
                btnBack.Visibility = Visibility.Visible;
                btnSave.Visibility = Visibility.Visible;


            }

            txtUserName.Text = "";
            txtPassword.Password = "";
            txtConfirmPassword.Password = "";
            chkIsActive.IsChecked = true; 
        }
        private void LoadData()
        {
            if (_Mode == enMode.AddNew)
            {

                _User = new clsUser();
                lblTitle.Text = "Add New Person";
                _UserID = -1;
                uc_PersonCardWithFilter.FilterEnabled = true;
                uc_PersonCardWithFilter.FilterFocus();
            }
            else
            {
                lblTitle.Text = "Update User";

                uc_PersonCardWithFilter.FilterEnabled = false;
                btnSave.IsEnabled = true;


            }

            _User = clsUser.FindByUserID( _UserID );
          

            if (_User == null)
            {
                MessageBox.Show("No User with ID = " + _UserID, "User Not Found", MessageBoxButton.OK,MessageBoxImage.Error);
                this.Close();

                return;
            }
            uc_PersonCardWithFilter.LoadPersonInfo(_User._PersonID);
            btnNext.IsEnabled = true;
            txtUserID.Text = _User._UserID.ToString();
            txtUserName.Text = _User._UserName;
            chkIsActive.IsChecked = _User._IsActive;
            if (!string.IsNullOrEmpty(_User._ProfileImage))
            {
                Uri imageUri = new Uri(_User._ProfileImage, UriKind.RelativeOrAbsolute);
                imgUser.Source = new BitmapImage(imageUri);
            }
        }
        private void SetValidationError(DependencyObject target, string errorMessage)
        {
            if (string.IsNullOrEmpty(errorMessage)) return;

            else
            {
                ValidationError validationError = new ValidationError(new ExceptionValidationRule(),
                    System.Windows.Data.BindingOperations.GetBindingExpression(target, System.Windows.Controls.TextBox.TextProperty));
                validationError.ErrorContent = errorMessage;
                System.Windows.Controls.Validation.MarkInvalid(System.Windows.Data.BindingOperations.GetBindingExpression(target, System.Windows.Controls.TextBox.TextProperty), validationError);
            }
        }
        private void Password_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_Mode == enMode.AddNew && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                SetValidationError(txtPassword, "This field is required!");
                return;
            }
            else 
                SetValidationError(txtPassword, null);

        }
        private void UserName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                SetValidationError(txtUserName, "This field is required!");
                return;
            }
            if (txtUserName.Text.Trim() != _User._UserName && clsUser.IsUserNameExist(txtUserName.Text.Trim()))
            {
                SetValidationError(txtUserName, "this user name exist Please enter Another Name!");
            }
            else
            {
                SetValidationError(txtUserName, null);
            }
        }
        private void ConfirmPassword_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Password))
            {
                SetValidationError(txtConfirmPassword, "This field is required!");
                return;
            }

            if(txtConfirmPassword.Password.Trim() != txtPassword.Password.Trim())
            {
                SetValidationError(txtConfirmPassword, "PassWord is Not Confirm!");

            }
            else
            {
                SetValidationError(txtConfirmPassword, null);
            }
        }
        private bool IsValid()
        {
            return !Validation.GetHasError(txtUserName) &&
                   !Validation.GetHasError(txtPassword) &&
                   !Validation.GetHasError(txtConfirmPassword);
                  
        }
        private void _ForceValidation()
        {
            UserName_LostFocus(txtUserName, null);
            Password_LostFocus(txtPassword, null);
            ConfirmPassword_LostFocus(txtConfirmPassword, null);
           
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            _ForceValidation();

            if (!IsValid())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _User._PersonID = uc_PersonCardWithFilter.PersonID;
            _User._UserName = txtUserName.Text.Trim();
            _User._RoleID   = cbRoles.SelectedIndex+1;
            _User._IsActive =Convert.ToBoolean(chkIsActive.IsChecked);

            if (_Mode == enMode.Update)
            {
                if (!string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    _User._Password = txtPassword.Password;
                }
            }
            else
            {
                _User._Password = txtPassword.Password;

            }
            if (_User.Save())
            {

                txtUserID.Text = "#" + _User._UserID.ToString();
                _Mode = enMode.Update;
                lblTitle.Text = "Update User";
                MessageBox.Show("Data Saved Successfully", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {

                MessageBox.Show("Data is not Saved Successfully", "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
            }


            _Mode = enMode.Update;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            _Mode = enMode.Update;
            _UserID = 3;
            ResetDefaultValues();

            if (_Mode == enMode.Update)
                LoadData();
        }

        private void UploadImage_Click(object sender, RoutedEventArgs e)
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


                _User._ProfileImage = destFilePath;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(destFilePath, UriKind.RelativeOrAbsolute);
                bitmap.EndInit();
                bitmap.Freeze();

                imgUser.Source = bitmap;
            }
        }
    }
}
