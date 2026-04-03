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
using RMS_Business_Layer;
using System.Xml.Linq;
using System.Windows.Forms;

namespace RMS_T_SQL_.People
{
    /// <summary>
    /// Interaction logic for PersonCardControl.xaml
    /// </summary>
    public partial class PersonCardControl : System.Windows.Controls.UserControl
    {
        static int _PersonID = -1;
        static string _NationalNo = "";
        clsPerson _Person = new clsPerson();

        public int PersonID
        {
            get { return _PersonID; }
        }
        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }
        public PersonCardControl()
        {
            InitializeComponent();

        }
        public PersonCardControl(int PersonID)
        {
            _PersonID = PersonID;
            _Person = clsPerson.FindPersonByID(PersonID);
            InitializeComponent();

        }
        public PersonCardControl(string NationalNo)
        {
            _NationalNo = NationalNo;
            _Person = clsPerson.FindByNationalNo(NationalNo);
            InitializeComponent();

        }
        private void _LoadPersonImage()
        {
            try
            {

                string iconName = (_Person._ImagePath == "Male")? "Male-96.png": "Female-96.png";


                Uri imageUri = new Uri($"pack://application:,,,/Icons/{iconName}", UriKind.Absolute);

                imgPerson.Source = new BitmapImage(imageUri);
            }
            catch (Exception)
            {
            }

            string ImagePath = _Person._ImagePath;
            if (ImagePath != "")
            {
                try
                {
                    Uri imageUri = new Uri(ImagePath, UriKind.Absolute);
                    imgPerson.Source = new BitmapImage(imageUri);

                }
                catch { 
                
                }
            }
               
        }

        public void PersonInfo()
        {
            if (_Person._PersonID != -1 && _Person !=null)
            {

                lblPersonID.Text ="ID :#" +_Person._PersonID.ToString();
                lblNationalNo.Text = _Person._NationalNo;
                lblFullName.Text = _Person._FullName;
                lblGender.Text = _Person._Gender.ToString();
                lblEmail.Text = _Person._Email;
                lblAddress.Text = _Person._Address;
                lblDateof.Text = _Person._DateOfBirth.ToString("dd/MMM/yyyy");
                lblPhone.Text = _Person._Phone;
                lblCountry.Text = _Person._CountryInfo.CountryName;


                lblPersonID.FontSize = 12;
                lblCountry.FontSize = 12;
                lblPhone.FontSize = 12;
                lblEmail.FontSize = 12;
                lblNationalNo.FontSize = 12;
                lblFullName.FontSize = 20;
                lblGender.FontSize = 12;
                lblPersonID.FontSize = 12;
                lblAddress.FontSize = 12;
                lblDateof.FontSize = 12;


                _LoadPersonImage();

            }
        }

        public void FindPerson(string NationalNo)

        {
            _NationalNo = NationalNo;
            _Person = clsPerson.FindByNationalNo(NationalNo);
            if (_Person != null)
            {
                PersonInfo();

            }
            else
            {
                ResetPersonInfo();
                System.Windows.MessageBox.Show("Person Is Not Found Try again ", "Find Person", (MessageBoxButton)MessageBoxButtons.OK, (MessageBoxImage)MessageBoxIcon.Error);
            }
        }

        public void FindPerson(int PersonID)

        {
            _PersonID = PersonID;
            _Person = clsPerson.FindPersonByID(_PersonID);
            if (_Person != null)
            {
                PersonInfo();

            }
            else
            {
                ResetPersonInfo();
                System.Windows.MessageBox.Show("Person Is Not Found Try again ", "Find Person", (MessageBoxButton)MessageBoxButtons.OK, (MessageBoxImage)MessageBoxIcon.Error);
            }
        }


        public void ResetPersonInfo()
        {
            lblPersonID.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblFullName.Text = "[????]";
            lblGender.Text = "[????]";
            lblPhone.Text = "[????]";
            lblEmail.Text = "[????]";
            lblDateof.Text = "[????]";
            lblAddress.Text = "[????]";
            lblCountry.Text = "[????]";

            
            try
            {

                string iconName = "Male-96.png";


                Uri imageUri = new Uri($"pack://application:,,,/Icons/{iconName}", UriKind.Absolute);

                imgPerson.Source = new BitmapImage(imageUri);
            }
            catch (Exception)
            {
            }
        }

        private void lnkEdit_Click(object sender, RoutedEventArgs e)
        {

            if (_Person == null || _Person._PersonID < 0)
                return;

            _AddEditPerson _Up = new _AddEditPerson(_Person._PersonID);

            _Up.ShowDialog();
            PersonInfo();
        }

        private void Border_Loaded(object sender, RoutedEventArgs e)
        {
            if (_Person != null)
            {
                lblPersonID.Text = _Person._PersonID.ToString();
                PersonInfo();
            }
        }
    }
}
