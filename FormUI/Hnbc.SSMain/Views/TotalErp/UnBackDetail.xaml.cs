using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hnbc.Tools.Fpeng;
using System.Threading;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System.Windows.Media.Animation;
using System.IO.Ports;
using Hnbc.Access.BusinessServer;
using Hnbc.SSMain.Common;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;
using System.IO;

namespace Hnbc.SSMain.Views
{
 
    /// <summary>
    /// SortingPreTotalDetail.xaml 的交互逻辑
    /// </summary>
    public partial class UnBackDetail : Window
    {
        public List<SsTotalPrescription> listData;
        public string scheduleID = "";
        public UnBackDetail()
        {
            InitializeComponent();
            this.Loaded += TipForm_Loaded;
        }
        void TipForm_Loaded(object sender, RoutedEventArgs e)
        {
            if (listData.Count > 0)
            {
                dataGrid.ItemsSource = listData;
                SsTotalPrescription model = listData[0];
                lbl_Date.Content = model.FinishTime.Remove(model.FinishTime.Length - 8, 8);
                lbl_OrgName.Content = model.OrganizationName;
                lbl_Schedul.Content = scheduleID;
                lbl_Sum.Content = "[" + listData.Count.ToString() + "条]";
            }
        }
        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //base.DragMove();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
