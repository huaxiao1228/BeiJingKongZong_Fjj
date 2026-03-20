using Hnbc.Access.BusinessServer.SS;
using Hnbc.Models;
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

namespace Hnbc.SSMain.Views
{
    /// <summary>
    /// BasketMaxNumSet.xaml 的交互逻辑
    /// </summary>
    public partial class BasketMaxNumSet : Window
    {
        private MSysUserFramBusiness mSysUserFramBusiness = new MSysUserFramBusiness();
        public MSysOrganization md;
     
        public BasketMaxNumSet()
        {
            InitializeComponent();
            this.Loaded += BasketMaxNumSet_Loaded;
        }
        void BasketMaxNumSet_Loaded(object sender, RoutedEventArgs e)
        {
            
            if (null != md)
            {
                this.txtMaxDepNum.Value = md.MaxSortNum;
                btnSaveConfig.Content = "保 存";
            }
            else
            {
                btnSaveConfig.Content = "一键保存";
                this.txtMaxDepNum.Value = 35;
            }
        }
        private void btnSaveConfig_Click(object sender, RoutedEventArgs e)
        {
            if (mSysUserFramBusiness.UpdateSysOrganization(md, this.txtMaxDepNum.Value))
                this.DialogResult = true;
            else
                this.DialogResult = false;           
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
