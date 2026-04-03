using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Shapes;
using System.Windows.Threading;
using RMS_Business_Layer;
using static RMS_T_SQL_.Waiter.WaiterList;

namespace RMS_T_SQL_.Waiter
{
    /// <summary>
    /// Interaction logic for WaiterList.xaml
    /// </summary>
    public partial class WaiterList : Window
    {

        private List<object> AllWaiters = new List<object>();
        private int currentPage = 0;
        private DispatcherTimer scrollTimer;

        public WaiterList()
        {
            InitializeComponent();

            SetupTimer();
            LoadData();
        }

        private void SetupTimer()
        {
            scrollTimer = new DispatcherTimer();
            scrollTimer.Interval = TimeSpan.FromSeconds(1.5);
            scrollTimer.Tick += ScrollTimer_Tick;
        }

        private void LoadData()
        {
            DataTable dtAllWaiters = clsUser.GetWaitersWithRatings();

            Random rnd = new Random();

            foreach (DataRow row in dtAllWaiters.Rows)
            {

                AllWaiters.Add(new { WaitersName = row["WaitersName"].ToString(), Rating = rnd.Next(0,5).ToString()  /*row["AverageRating"].ToString()*/, IsAvailable = row["IsAvailabe"], Image = row["ProfileImage"].ToString() });
            }

            ShowPage(0);
        }

        private void ShowPage(int pageIndex)
        {
            int pageSize = 4;
            var pagedData = AllWaiters.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            if (pagedData.Count > 0)
            {
                WaitersItemsControl.ItemsSource = pagedData;
                currentPage = pageIndex;

                WaitersItemsControl.UpdateLayout();
            }
        }

        private void ScrollTimer_Tick(object sender, EventArgs e)
        {
            scrollTimer.Stop();
            int totalPages = (int)Math.Ceiling(AllWaiters.Count / 4.0);

            if (currentPage < totalPages - 1)
                ShowPage(currentPage + 1);
            else
                ShowPage(0); 
        }

        protected override void OnPreviewMouseMove(System.Windows.Input.MouseEventArgs e)
        {
            base.OnPreviewMouseMove(e);

            var hitTest = WaitersItemsControl.InputHitTest(e.GetPosition(WaitersItemsControl));
            if (hitTest != null)
            {
                if (e.GetPosition(this).X > (this.Width * 0.7))
                {
                    if (!scrollTimer.IsEnabled) scrollTimer.Start();
                }
                else if (e.GetPosition(this).X < (this.Width * 0.3))
                {
                    scrollTimer.Stop();
                    if (currentPage > 0) ShowPage(currentPage - 1);
                }
                else
                {
                    scrollTimer.Stop();
                }
            }
        }
    }
}
   
