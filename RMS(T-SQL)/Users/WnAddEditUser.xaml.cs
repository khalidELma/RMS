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
using System.Windows.Shapes;

namespace RMS_T_SQL_.Users
{
    /// <summary>
    /// Interaction logic for WnAddEditUser.xaml
    /// </summary>
    public partial class WnAddEditUser : Window
    {
        public WnAddEditUser()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            Step1_SelectPerson.Visibility = Visibility.Collapsed;
            Step2_UserDetails.Visibility = Visibility.Visible;
            btnNext.Visibility = Visibility.Collapsed;
            btnBack.Visibility = Visibility.Visible;
            btnSave.Visibility = Visibility.Visible;
        }
    }
}
