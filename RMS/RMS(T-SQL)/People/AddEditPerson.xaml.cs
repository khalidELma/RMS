using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using RMS_Business_Layer;
using RMS_BusinessLayer; 
using RMS_T_SQL_.Global_Classes;


namespace RMS_T_SQL_.People
{
    /// <summary>
    /// Interaction logic for _ِAddEditPerson.xaml
    /// </summary>
    public partial class _AddEditPerson : Window
    {
        enum eMode { AddNew = 0, Update = 1 }
        eMode _Mode = eMode.Update;
        clsPerson _Person = new clsPerson();
        int _PersonID = -1;

        public event Action<int> OnPersonAdded;
      
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonAdded;
            if (handler != null)
            {
                handler(PersonID); 
            }
        }
        public _AddEditPerson()
        {
            _Mode = eMode.AddNew;
            InitializeComponent();
        }
        public _AddEditPerson(int PersonID)
        {
            _Mode = eMode.Update;
            _Person = clsPerson.FindPersonByID(PersonID);
            InitializeComponent();
        }
        public _AddEditPerson(string NationalNo)
        {
            _Mode = eMode.Update;
            _Person = clsPerson.FindByNationalNo(NationalNo);
            InitializeComponent();
        }
        void _FillCountriesInComboBox()
        {
            DataTable _DTable = clsCountry.GetAllCountries();
            foreach (DataRow dr in _DTable.Rows)
            {

                CbCountries.Items.Add(dr["CountryName"]);
            }
        }
        public void CheckedGenderButten(string S)
        {

            if (S == "Male")
                cbGender.SelectedValue = "Male";
            else
                cbGender.SelectedValue = "Female";

        }
        private void _UpdateGenderImage()
        {
            try
            {
                
                string iconName = (cbGender.Text == "Male") ? "Male-96.png" : "Female-96.png";

    
                Uri imageUri = new Uri($"pack://application:,,,/Icons/{iconName}", UriKind.Absolute);

                imgPerson.ImageSource = new BitmapImage(imageUri);
            }
            catch (Exception)
            {
            }
        }
        private void _ResetDefualtValues()
        {
            _FillCountriesInComboBox();

            if (_Mode == eMode.AddNew)
            {
                LbTitle.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                LbTitle.Text = "Update Person";
            }

            _UpdateGenderImage();
            txtRemoveImage.Visibility = (imgPerson.ImageSource != null) ? Visibility.Visible : Visibility.Collapsed;

            dpDateOfBirth.DisplayDateEnd = DateTime.Now.AddYears(-18);
            dpDateOfBirth.SelectedDate = dpDateOfBirth.DisplayDateEnd;

            dpDateOfBirth.DisplayDateStart = DateTime.Now.AddYears(-100);

            var country = CbCountries.Items.Cast<string>().FirstOrDefault(x => x == "Morocco");

            if (country != null)
            {
                CbCountries.SelectedItem = country;
            }

            txtFiratName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            cbGender.SelectedIndex = 0;
            txtEmail.Text = "";
            txtAddress.Text = "";


        }
        void _LoadData()
        {
            _FillCountriesInComboBox();

            CbCountries.SelectedIndex = 0;
            if (_Mode == eMode.AddNew)
            {
                LbTitle.Text = "Add New Person";

                _Person = new clsPerson();
                return;
            }



            if (_Person == null)
            {

                MessageBox.Show($"This Form will be closed because no contact with ID = {_Person._PersonID}", "Error",MessageBoxButton.OK, MessageBoxImage.Error);

                this.Close();
                return;
            }

            txtRemoveImage.Visibility = string.IsNullOrEmpty(_Person._ImagePath) ? Visibility.Visible : Visibility.Collapsed;

            LbTitle.Text = "Update Person";

            txtFiratName.Text = _Person._FirstName;
            txtLastName.Text = _Person._LastName;
            txtNationalNo.Text = _Person._NationalNo;
            txtEmail.Text = _Person._Email;
            txtPhone.Text = _Person._Phone;
            txtAddress.Text = _Person._Address;
            dpDateOfBirth.SelectedDate = _Person._DateOfBirth;
            CheckedGenderButten(_Person._Gender);

            var countryItem = CbCountries.Items.Cast<object>().FirstOrDefault(item => item.ToString() == _Person._CountryInfo.CountryName);

            if (countryItem != null)
            {
                CbCountries.SelectedItem = countryItem;
            }

            if (_Person._ImagePath != "")
            {
                imgPerson.ImageSource = new BitmapImage(new Uri(_Person._ImagePath));
            }

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Border_Loaded(object sender, RoutedEventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == eMode.Update)
                _LoadData();
        }
        private void butSave_Click_1(object sender, RoutedEventArgs e)
        {
            _ForceValidation();
            if (!this.IsValid())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _Person._FirstName = txtFiratName.Text.Trim();
            _Person._LastName = txtLastName.Text.Trim();
            _Person._NationalNo = txtNationalNo.Text.Trim();
            _Person._Email = txtEmail.Text.Trim();
            _Person._Phone = txtPhone.Text.Trim();
            _Person._Gender = cbGender.Text;
            _Person._DateOfBirth = (DateTime)dpDateOfBirth.SelectedDate;
            _Person._Address = txtAddress.Text.Trim();
            _Person._ImagePath = imgPerson.ImageSource?.ToString() ?? "";
            _Person._NationalityCountryID = clsCountry.Find(CbCountries.Text).ID;

            if (!_HandlePersonImage())
                return;

            if (_Person.Save())
            {
                lblPersonID.Text = "#" + _Person._PersonID.ToString();
                _Mode = eMode.Update;
                LbTitle.Text = "Update Person";
                //OnPersonAdded(_Person._PersonID);

                MessageBox.Show("Data Saved Successfully", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                OnPersonAdded(-1);

                MessageBox.Show("Data is not Saved Successfully", "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
            }


            _Mode = eMode.Update;
        }
        private void ButSetImage_Click_1(object sender, RoutedEventArgs e)
        {


        }
        private bool _HandlePersonImage()
        {

            if (_Person._ImagePath != (imgPerson.ImageSource?.ToString() ?? ""))
            {
                if (_Person._ImagePath != "")
                {

                    try
                    {
                        File.Delete(_Person._ImagePath);
                    }
                    catch (IOException Ioe)
                    {
                        MessageBox.Show(Ioe.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
                if (imgPerson.ImageSource != null)
                {
                    string SourceImageFile = imgPerson.ImageSource.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        imgPerson.ImageSource = new BitmapImage(new Uri(SourceImageFile));
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }
            return true;

        }
        private void SetValidationError(DependencyObject target, string errorMessage)
        {
            var bindingExpression = System.Windows.Data.BindingOperations.GetBindingExpression(target, System.Windows.Controls.TextBox.TextProperty);

            if (bindingExpression == null) return;

            if (string.IsNullOrEmpty(errorMessage))
            {
                System.Windows.Controls.Validation.ClearInvalid(bindingExpression);
            }
            else
            {
                ValidationError validationError = new ValidationError(new ExceptionValidationRule(), bindingExpression);
                validationError.ErrorContent = errorMessage;
                System.Windows.Controls.Validation.MarkInvalid(bindingExpression, validationError);
            }
        }
        private void FirstName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFiratName.Text))
            {
                SetValidationError(txtFiratName, "This field is required!");
                txtFiratName.Focus();
            }
            else
                SetValidationError(txtFiratName, null);

        }
        private void LastName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            
                SetValidationError(txtLastName, "This field is required!");
            

            else
                SetValidationError(txtLastName, null);

        }
        private void Phone_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            
                SetValidationError(txtPhone, "This field is required!");

            else
                SetValidationError(txtPhone, null);

        }
        private void Address_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))

                SetValidationError(txtAddress, "This field is required!");
             
            else
                SetValidationError(txtAddress, null);

        }
        private void NationalNo_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                SetValidationError(txtNationalNo, "This field is required!");
                return;
            }
            if (txtNationalNo.Text.Trim() != _Person._NationalNo && clsPerson.IsNationalNoExist(txtNationalNo.Text.Trim()))
            {
                SetValidationError(txtNationalNo, "National Number is used for another person!");

            }
            else
            {
                SetValidationError(txtNationalNo, null);
            }
        }
        private void Email_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) 

                SetValidationError(txtEmail, "Invalid Email Address Format!");

            


            if (!clsValidatoin.ValidateEmail(txtEmail.Text))
                SetValidationError(txtEmail, "Invalid Email Address Format!");
            else
                SetValidationError(txtEmail, null);


        }
        private bool IsValid()
        {
            return !Validation.GetHasError(txtFiratName) &&
                   !Validation.GetHasError(txtLastName) &&
                   !Validation.GetHasError(txtNationalNo) &&
                   !Validation.GetHasError(txtEmail) &&
                   !Validation.GetHasError(txtPhone) &&
                   !Validation.GetHasError(txtAddress);
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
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


                _Person._ImagePath = destFilePath;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(destFilePath, UriKind.RelativeOrAbsolute);
                bitmap.EndInit();
                bitmap.Freeze();

                imgPerson.ImageSource = bitmap;
            }
        }
        private void _ForceValidation()
        {
            FirstName_LostFocus(txtFiratName, null);
            LastName_LostFocus(txtLastName, null);
            NationalNo_LostFocus(txtNationalNo, null);
            Phone_LostFocus(txtPhone, null);
            Address_LostFocus(txtAddress, null);
            Email_LostFocus(txtEmail, null);
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && e.Source != btnClose)
            {
                try
                {
                    this.DragMove();
                }
                catch { }
            }
        }
        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
