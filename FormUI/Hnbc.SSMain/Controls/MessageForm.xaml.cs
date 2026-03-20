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
    /// 见证人窗体验证
    /// </summary>
    public partial class MessageForm : Window
    {

        /// <summary>
        /// 是否注销
        /// </summary>
        public bool IsCancle = true;

        bool iswhile = true;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public MessageForm()
        {
            InitializeComponent();

            DateTime timeEnd = DateTime.Now.Add(new TimeSpan(0, 0, 30));
            ThreadPool.QueueUserWorkItem((arg) =>
            {
                while (iswhile)
                {
                    TimeSpan ts = timeEnd - DateTime.Now;
                    Thread.Sleep(1000);
                    if (ts.TotalSeconds >= 0)
                    {
                        // Console.WriteLine("还剩余{0}分钟{1}秒", ts.Minutes, ts.Seconds);

                        this.Dispatcher.BeginInvoke((Action)delegate
                        {
                            ShowLabel.Content = ts.Seconds;
                        });

                        // ts.AddSeconds(-1);
                    }
                    else
                    {
                        break;
                    }
                }
                if (iswhile == true)
                    this.Dispatcher.BeginInvoke((Action)delegate
                           {
                               IsCancle = true;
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

        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            IsCancle = true;
            Close();
        }
        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            iswhile = false;
            IsCancle = false;
            Close();
        }

    }
}
