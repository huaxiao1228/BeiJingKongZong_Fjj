using Hnbc.Access.BusinessServer.SS;
using Hnbc.Models;
using Hnbc.SSMain.Common;
using Hnbc.Tools.Analy;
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
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;
using Hnbc.Protocol.SerialCode.SS;

namespace Hnbc.SSMain.Views
{
    /// <summary>
    /// 绑定界面
    /// </summary>
    public partial class ExpBasketPutForm : Window
    {

        public SuccessAndFailureEvgs OnSuccessAndFailureEvgs;
        private SsBasketDepartBusiness ssBasketDepartBusiness = new SsBasketDepartBusiness();
        /// <summary>
        /// 点击上级页面跳转重要对象
        /// </summary>
        public MSysOrganization Department { set; get; }

       
        /// <summary>
        /// 当前上架的药品信息
        /// </summary>
        public ExpBasketPutForm()
        {
            InitializeComponent();
            this.btnClose.Click += btnClose_Click;
            this.btnBaskTo.Click += btnBaskTo_Click;
            this.Loaded += DrugPutForm_Loaded;
        }


        void DrugPutForm_Loaded(object sender, RoutedEventArgs e)
        {

            this.dataGridInfo.ItemsSource = SysMemory.Instance.DicBaseketDepartment.Values.Where(p => p.DepartmentID == "0").ToList<SsBasketDepart>();
        }

        void btnBaskTo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //将之前异常框的解绑
                SysMemory.Instance.DicBaseketDepartment[Department.BaskNoString].OrganizationName = "";
                SysMemory.Instance.DicBaseketDepartment[Department.BaskNoString].DepartmentID = "0";

                //创建新的异常区域篮
                SsBasketDepart basket = this.dataGridInfo.SelectedItem as SsBasketDepart;
                if (basket != null)
                {
                    for (int i = 0; i < this.dataGridInfo.Items.Count; i++)
                    {
                          SsBasketDepart item =  dataGridInfo.Items[i] as SsBasketDepart;
                          if (basket.BasketID == item.BasketID)
                          {
                              SysMemory.Instance.DicBaseketDepartment[basket.BasketID].OrganizationName = Department.OrganizationName;
                              SysMemory.Instance.DicBaseketDepartment[basket.BasketID].DepartmentID = Department.OrganizationID;

                              Department.BaskNoString = basket.BasketID;
                          }
                          else
                          {
                              SysMemory.Instance.DicBaseketDepartment[item.BasketID].OrganizationName = "";
                              SysMemory.Instance.DicBaseketDepartment[item.BasketID].DepartmentID = "0";
                          }
                    }
                }

                Console.WriteLine();

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("绑定失败异常文件 " + this.ToString(), "提示", MessageBoxButton.OK);
            }
        }

        /// <summary>
        /// 关闭该界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtSelect_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void dataGridInfo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SsBasketDepart item = this.dataGridInfo.SelectedItem as SsBasketDepart;

            if (item.IsSelect)
                item.IsSelect = false;
            else
                item.IsSelect = true;

            this.dataGridInfo.Items.Refresh();

        }



    }
}
