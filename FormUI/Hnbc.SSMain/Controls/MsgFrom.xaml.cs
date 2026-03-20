using System;
using System.Collections.Generic;
using System.Linq;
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

namespace Hnbc.SSMain
{
    /// <summary>
    /// MsgFrom.xaml 的交互逻辑
    /// </summary>
    public partial class MsgFrom : Window
    {
        bool iswhile = true;
        public string msg = string.Empty;
        public string times = "3";
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public MsgFrom()
        {
            InitializeComponent();
            this.Loaded += MsgFrom_Load;
            
        }
        private void MsgFrom_Load(object sender, RoutedEventArgs e)
        {
            ShowLabel.Content = times;
            lblMsg.Text = msg;
            DateTime timeEnd = DateTime.Now.Add(new TimeSpan(0, 0, Convert.ToInt32(times)));
            ThreadPool.QueueUserWorkItem((arg) =>
            {
                while (iswhile)
                {
                    TimeSpan ts = timeEnd - DateTime.Now;
                    Thread.Sleep(1000);
                    if (ts.TotalSeconds >= 0)
                    {
                        //this.Dispatcher.BeginInvoke((Action)delegate
                        //{
                        //    ShowLabel.Content = ts.Seconds;
                        //});
                    }
                    else
                    {
                        break;
                    }
                }
                if (iswhile == true)
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        Close();
                    });
            });
        }
        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.DragMove();
        }
        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            iswhile = false;
            Close();
        }
    }
}
