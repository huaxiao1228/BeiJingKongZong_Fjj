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
    public partial class BasketPutForm : Window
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
        public BasketPutForm()
        {
            InitializeComponent();
            this.btnClose.Click += btnClose_Click;
            this.btnBaskTo.Click += btnBaskTo_Click;
            this.Loaded += DrugPutForm_Loaded;
        }


        void DrugPutForm_Loaded(object sender, RoutedEventArgs e)
        {

            this.dataGridInfo.ItemsSource = SysMemory.Instance.DicBaseketDepartment.Values.Where(p => p.DepartmentID == Department.OrganizationID || p.DepartmentID == "0");
        }

        void btnBaskTo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> listTempBasketNo = new List<string>();
                string basketIds = "";
                foreach (var item in this.dataGridInfo.Items)
                {
                    SsBasketDepart basket = item as SsBasketDepart;
                    //选择的篮需要绑定该科室
                    //纠结：是Update in 还是Update =?
                    if (basket.IsSelect)
                    {
                        basketIds += "'" + basket.BasketID + "',";
                        listTempBasketNo.Add(basket.BasketID);
                    }
                }
                if (basketIds.Length > 1)
                    basketIds = basketIds.Remove(basketIds.Length - 1);

                if (ssBasketDepartBusiness.UpdateBangingBasketDepartmentID(Department.OrganizationID, basketIds, OwnerUser.Instance.CurrentMachine.MachineID))
                {
                    //更新成功之后需要更新内存
                    foreach (var item in this.dataGridInfo.Items)
                    {
                        SsBasketDepart basket = item as SsBasketDepart;
                        if (basket.IsSelect)
                        {
                            SysMemory.Instance.DicBaseketDepartment[basket.BasketID].OrganizationName = Department.OrganizationName;
                            SysMemory.Instance.DicBaseketDepartment[basket.BasketID].DepartmentID = Department.OrganizationID;
                        }
                        else
                        {
                            SysMemory.Instance.DicBaseketDepartment[basket.BasketID].OrganizationName = "";
                            SysMemory.Instance.DicBaseketDepartment[basket.BasketID].DepartmentID = "0";
                        }
                    }

                    if (OnSuccessAndFailureEvgs != null)
                    {
                        OnSuccessAndFailureEvgs(SuccessFailureEvgs.Success);
                    }
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("绑定失败已经异常文件 " + this.ToString(), "提示", MessageBoxButton.OK);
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
