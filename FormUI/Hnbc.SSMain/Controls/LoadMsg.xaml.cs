using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hnbc.SSMain.Controls
{
    /// <summary>
    /// LoadMsg.xaml 的交互逻辑
    /// </summary>
    public partial class LoadMsg : Window
    {
        bool iswhile = true;
        public LoadMsg()
        {
            InitializeComponent();
            DateTime timeEnd = DateTime.Now.Add(new TimeSpan(0, 0, 4));
            ThreadPool.QueueUserWorkItem((arg) =>
            {
                while (iswhile)
                {
                    TimeSpan ts = timeEnd - DateTime.Now;
                    Thread.Sleep(1000);
                    if (ts.TotalSeconds <= 0)
                    {
                        break;
                    }
                }
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    Close();
                });
              
            });
        }
    }
}
