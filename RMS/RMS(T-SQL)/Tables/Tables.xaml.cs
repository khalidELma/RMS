using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit.PropertyGrid.Converters;

namespace RMS_T_SQL_.Tables
{
    /// <summary>
    /// Interaction logic for Tables.xaml
    /// </summary>
    public partial class Tables : Window
    {
        public Tables()
        {
            InitializeComponent();
            LoadData();
            PrepareTables();
        }


        void LoadData()
        {
            this.Loaded += (s, e) => {
                double screenWidth = SystemParameters.WorkArea.Width;
                double screenHeight = SystemParameters.WorkArea.Height;

                this.Width = screenWidth * 0.9;
                this.Height = screenHeight;

                this.Left = (screenWidth - this.Width) / 2;
                this.Top = 0;
            };
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
        private void PrepareTables()
        {
            foreach (var child in MyUniformGrid.Children)
            {
                if (child is Grid tableGrid)
                {
                    var chairs = GetAllEllipses(tableGrid);
                    tableGrid.Tag = chairs;
                }
            }
        }

        private List<Ellipse> GetAllEllipses(DependencyObject parent)
        {
            var list = new List<Ellipse>();
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is Ellipse e) list.Add(e);
                else list.AddRange(GetAllEllipses(child));
            }
            return list;
        }


        private void GeneralButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                string tableName = btn.Tag.ToString();

                Grid tableGrid = this.FindName(tableName) as Grid;

                if (tableGrid != null)
                {
                    if (tableGrid.Tag is List<Ellipse> chairs)
                    {


                        int requiredSeats = 0;
                        if (comboChairs.SelectedItem is ComboBoxItem selectedItem)
                        {
                            requiredSeats = Convert.ToInt32(selectedItem.Tag);
                        }

                        var EmptyChairs = chairs.Where(c => c.Fill.ToString().ToUpper().Contains("#FFA349A4")).ToList();
                        int availableChairs = EmptyChairs.Count;
                        if (!(EmptyChairs.Count >= requiredSeats))
                        {
                            if (availableChairs == 0)
                            {
                                MessageBox.Show("This table is completely full!",
                                                "Table Status",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Error);
                            }
                            else
                            {
                                MessageBox.Show($"Insufficient seats! This table only has {availableChairs} empty chairs left.",
                                                "Booking Alert",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Warning);
                            }
                            return;
                        }

                        if (EmptyChairs != null)
                        {
                            foreach (var empty in EmptyChairs.Take(requiredSeats))
                            {
                                empty.Fill = (SolidColorBrush)new BrushConverter().ConvertFrom("Green");

                            }
                        }
                        else
                        {

                            MessageBox.Show("This table is completely full!",
                                            "Table Status",
                                            MessageBoxButton.OK,
                                            MessageBoxImage.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"System Error: Could not locate table '{tableName}'.", "System Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                }
            }
        }
    
        }
    }

