using Hnbc.Access.BusinessServer.SS;
using Hnbc.SSMain.Common;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.SS;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Hnbc.SSMain.Views
{
    /// <summary>
    /// 分拣处方统计
    /// </summary>
    public partial class SortingPreTotalPlugin : UserControl, IPlugin
    {
        #region 消息资源（暂时不用）
        public ContainerStandard ParentContainer { set; get; }
        public void Stop()
        {

        }

        public void Destory()
        {

        }

        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null)
        {

        }
        public void Refresh()
        {

        }
        public string GetName()
        {
            return this.ToString();
        }
        #endregion
        public SortingPreTotalPlugin()
        {
            InitializeComponent();
        }
        SsPrescriptionBusiness prescriptionBusiness = new SsPrescriptionBusiness();
        public List<Sschedule> CurrentDatas = new List<Sschedule>();
        public DateTime StartTime { set; get; }
        public void Initialize()
        {
            //分拣统计 
            dtxctStartTime.Value = StartTime = TimeUtil.GetTodayBegin();
            dtxctStartTime.ValueChanged += dtxctStartTime_ValueChanged;
            cboBatchNo.ItemsSource = CurrentDatas = prescriptionBusiness.GetListSSchedule(StartTime);
            //异常统计
            dtExpStartTime.Value = TimeUtil.GetTodayBegin();
            //dtExpStartTime.ValueChanged += dtExpStartTime_ValueChanged;

        }
        void dtxctStartTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            StartTime = Convert.ToDateTime(e.NewValue);
            cboBatchNo.ItemsSource = CurrentDatas = prescriptionBusiness.GetListSSchedule(StartTime);
            cboBatchNo.Items.Refresh();
        }
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            Sschedule sschedule = cboBatchNo.SelectedItem as Sschedule;
            if (sschedule != null)
            {
                List<SsTotalPrescription> list = prescriptionBusiness.GetListSscheduleDepartmentTotalQty((cboBatchNo.SelectedItem as Sschedule).ScheduleID, StartTime, ConfigUtil.Instance.SelectPharmacology);
                dgvGrid.ItemsSource = list;

                dgvGrid.Columns[3].Header = "总数(" + list.Sum(p => p.TotalQty) + ")";
                dgvGrid.Columns[4].Header = "已分拣数(" + list.Sum(p => p.CurrentTotalQty) + ")";
                dgvGrid.Columns[5].Header = "未分拣数(" + list.Sum(p => p.NotSortTotalQty) + ")";
                dgvGrid.Columns[6].Header = "扫码数量(" + list.Sum(p => p.ScanningTotalQty) + ")";
                dgvGrid.Columns[7].Header = "未扫码数量(" + list.Sum(p => p.UnScanningTotalQty) + ")";
                dgvGrid.Columns[8].Header = "回传失败数量(" + list.Sum(p => p.UnBackTotalQty) + ")";
                dgvGrid.Items.Refresh();
            }
        }
        //void dtExpStartTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        //{
        //    StartTime = Convert.ToDateTime(e.NewValue);
        //}
        private void btnSelectExp_Click(object sender, RoutedEventArgs e)
        {
            DateTime ExpDateTime = Convert.ToDateTime(dtExpStartTime.Value);
            dgvGridExp.ItemsSource = prescriptionBusiness.GetListExpBarcode(ExpDateTime);
        }
        /// <summary>
        /// 打印信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            SsTotalPrescription ssTotalPrescription = this.dgvGrid.SelectedItem as SsTotalPrescription;
            if (ssTotalPrescription != null)
            {
                PrintLableHyin(ssTotalPrescription);
            }
        }
        /// <summary>
        /// 汉印厦门
        /// </summary>
        /// <param name="count"></param>
        public void PrintLableHyin(SsTotalPrescription ssTotalPrescription)
        {
            TSPL_SDK tspl = new TSPL_SDK();
            tspl.printer = TSPL_SDK.PrinterCreatorS("D31N");

            int result = 0;
            if (tspl.printer != IntPtr.Zero)
            {
                if ((result = TSPL_SDK.PortOpen(tspl.printer, "USB")) == 0)
                {
                    int s = 0;
                    result = TSPL_SDK.TSPL_GetPrinterStatus(tspl.printer, ref s);

                    if (4 == s)
                    {

                        MessageBox.Show("out of paper", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                        return;
                    }
                    else if (65 == s)
                    {
                        MessageBox.Show("cover opened", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                        return;
                    }
                    else if (69 == s)
                    {
                        MessageBox.Show("cover opened in Printing", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                        return;
                    }



                    //// TSPL_SDK.TSPL_ClearBuffer(tspl.printer);
                    // TSPL_SDK.TSPL_Setup(tspl.printer, 80, 80, 2, 9, 1, 2, 0);


                    //     TSPL_SDK.TSPL_ClearBuffer(tspl.printer);
                    //     //SsTotalPrescription ssTotalPrescription = item as SsTotalPrescription;
                    //     TSPL_SDK.TSPL_Box(tspl.printer, 15, 120, 630, 620, 2);

                    //     //打印汉字实例  字体应选择9
                    //     Encoding gbk = Encoding.GetEncoding("GBK");
                    //     byte[] orName = gbk.GetBytes(ssTotalPrescription.OrganizationName);
                    //     Sschedule sschedule = cboBatchNo.SelectedItem as Sschedule;
                    //     byte[] batchNo = gbk.GetBytes("批次：" + sschedule.ScheduleName);
                    //     byte[] countStr = gbk.GetBytes("数量：共" + ssTotalPrescription.TotalQty + "袋输液袋");

                    //     byte[] senduser = gbk.GetBytes("送药人：           送药时间：");
                    //     byte[] reviceuser = gbk.GetBytes("接收人：           接收时间：");


                    //     byte[] user = gbk.GetBytes("发放人：" + OwnerUser.Instance.CurrentLoginUser.EmployeeName + "    发放时间：2018-5-18 12:12:12");

                    //     //标题
                    //     result = TSPL_SDK.TSPL_Text(tspl.printer, 50, 15, 9, 0, 3, 3, orName);
                    //     //批次、数量
                    //     result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 150, 2, 0, 2, 2, batchNo);
                    //     result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 230, 2, 0, 2, 2, countStr);
                    //     //接收人、发药人核对
                    //     result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 320, 2, 0, 1, 1, senduser);
                    //     result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 380, 2, 0, 1, 1, reviceuser);
                    //     //发放人
                    //     result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 580, 2, 0, 1, 1, user);


                    //     //打印信息
                    //     result = TSPL_SDK.TSPL_Print(tspl.printer, 1, 1);



                    // result = TSPL_SDK.PortClose(tspl.printer);
                    // result = TSPL_SDK.PrinterDestroy(tspl.printer);


                    TSPL_SDK.TSPL_Setup(tspl.printer, 80, 80, 2, 9, 1, 2, 0);
                    TSPL_SDK.TSPL_ClearBuffer(tspl.printer);
                    TSPL_SDK.TSPL_Box(tspl.printer, 15, 120, 630, 620, 2);

                    //打印汉字实例  字体应选择9
                    Encoding gbk = Encoding.GetEncoding("GBK");
                    byte[] orName = gbk.GetBytes(ssTotalPrescription.OrganizationName);
                    Sschedule sschedule = cboBatchNo.SelectedItem as Sschedule;
                    byte[] batchNo = gbk.GetBytes("批次：" + sschedule.ScheduleName);
                    byte[] countStr = gbk.GetBytes("数量：共" + ssTotalPrescription.TotalQty + "袋输液袋");

                    byte[] senduser = gbk.GetBytes("送药人：           送药时间：");
                    byte[] reviceuser = gbk.GetBytes("接收人：           接收时间：");


                    byte[] user = gbk.GetBytes("发放人：" + OwnerUser.Instance.CurrentLoginUser.EmployeeName + "    发放时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    //标题
                    result = TSPL_SDK.TSPL_Text(tspl.printer, 50, 15, 9, 0, 3, 3, orName);
                    //批次、数量
                    result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 150, 2, 0, 2, 2, batchNo);
                    result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 230, 2, 0, 2, 2, countStr);
                    //接收人、发药人核对
                    result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 320, 2, 0, 1, 1, senduser);
                    result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 380, 2, 0, 1, 1, reviceuser);
                    //发放人
                    result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 580, 2, 0, 1, 1, user);

                    result = TSPL_SDK.TSPL_QrCode(tspl.printer, 20, 420, 3, 5, 0, 0, 1, 8, "\"" + ssTotalPrescription.DepartmentID + "\"");
                    //打印信息
                    result = TSPL_SDK.TSPL_Print(tspl.printer, 1, 1);
                    result = TSPL_SDK.PortClose(tspl.printer);
                    result = TSPL_SDK.PrinterDestroy(tspl.printer);

                }
                else
                {
                    MessageBox.Show("open port error", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                }
            }
            else
            {
                MessageBox.Show(" error model name", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
            }
        }

        private void btnAllPrint_Click(object sender, RoutedEventArgs e)
        {
            TSPL_SDK tspl = new TSPL_SDK();
            tspl.printer = TSPL_SDK.PrinterCreatorS("D31N");

            int result = 0;
            if (tspl.printer != IntPtr.Zero)
            {
                if ((result = TSPL_SDK.PortOpen(tspl.printer, "USB")) == 0)
                {
                    int s = 0;
                    result = TSPL_SDK.TSPL_GetPrinterStatus(tspl.printer, ref s);

                    if (4 == s)
                    {
                        MessageBox.Show("out of paper", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                        return;
                    }
                    else if (65 == s)
                    {
                        MessageBox.Show("cover opened", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                        return;
                    }
                    else if (69 == s)
                    {
                        MessageBox.Show("cover opened in Printing", "TestTSPL", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
                        return;
                    }


                    TSPL_SDK.TSPL_ClearBuffer(tspl.printer);
                    TSPL_SDK.TSPL_Setup(tspl.printer, 80, 80, 2, 9, 1, 2, 0);

                    foreach (var item in this.dgvGrid.Items)
                    {
                        TSPL_SDK.TSPL_ClearBuffer(tspl.printer);
                        SsTotalPrescription ssTotalPrescription = item as SsTotalPrescription;
                        TSPL_SDK.TSPL_Box(tspl.printer, 15, 120, 630, 620, 2);

                        //打印汉字实例  字体应选择9
                        Encoding gbk = Encoding.GetEncoding("GBK");
                        byte[] orName = gbk.GetBytes(ssTotalPrescription.OrganizationName);
                        Sschedule sschedule = cboBatchNo.SelectedItem as Sschedule;
                        byte[] batchNo = gbk.GetBytes("批次：" + sschedule.ScheduleName);
                        byte[] countStr = gbk.GetBytes("数量：共" + ssTotalPrescription.TotalQty + "袋输液袋");

                        byte[] senduser = gbk.GetBytes("送药人：           送药时间：");
                        byte[] reviceuser = gbk.GetBytes("接收人：           接收时间：");


                        byte[] user = gbk.GetBytes("发放人：" + OwnerUser.Instance.CurrentLoginUser.EmployeeName + "    发放时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                        //标题
                        result = TSPL_SDK.TSPL_Text(tspl.printer, 50, 15, 9, 0, 3, 3, orName);
                        //批次、数量
                        result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 150, 2, 0, 2, 2, batchNo);
                        result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 230, 2, 0, 2, 2, countStr);
                        //接收人、发药人核对
                        result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 320, 2, 0, 1, 1, senduser);
                        result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 380, 2, 0, 1, 1, reviceuser);
                        //发放人
                        result = TSPL_SDK.TSPL_Text(tspl.printer, 20, 580, 2, 0, 1, 1, user);


                        //打印信息
                        result = TSPL_SDK.TSPL_Print(tspl.printer, 1, 1);
                    }


                    result = TSPL_SDK.PortClose(tspl.printer);
                    result = TSPL_SDK.PrinterDestroy(tspl.printer);
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string tag = btn.Tag.ToString();
            SsTotalPrescription ssTotalPrescription = this.dgvGrid.SelectedItem as SsTotalPrescription;
            Sschedule shce = (cboBatchNo.SelectedItem as Sschedule);
            List<SsTotalPrescription> list = null;
            SortingPreTotalDetail tip = null;
            switch (tag)
            {
                case "TotalQty":
                    if (null != ssTotalPrescription && ssTotalPrescription.TotalQty > 0)
                    {
                        list = prescriptionBusiness.GetListSscheduleDepartmentDetail(shce.ScheduleID, StartTime, ssTotalPrescription.DepartmentID, 2, 0, ConfigUtil.Instance.SelectPharmacology);
                        tip = new SortingPreTotalDetail();
                        tip.listData = list;
                        tip.scheduleID = shce.ScheduleName;
                        tip.ShowDialog();
                    }
                    break;
                case "CurrentTotalQty":
                    if (null != ssTotalPrescription && ssTotalPrescription.CurrentTotalQty > 0)
                    {
                        list = prescriptionBusiness.GetListSscheduleDepartmentDetail(shce.ScheduleID, StartTime, ssTotalPrescription.DepartmentID, 0, 5, ConfigUtil.Instance.SelectPharmacology);
                        tip = new SortingPreTotalDetail();
                        tip.listData = list;
                        tip.scheduleID = shce.ScheduleName;
                        tip.ShowDialog();
                    }
                    break;
                case "NotSortTotalQty":
                    if (null != ssTotalPrescription && ssTotalPrescription.NotSortTotalQty > 0)
                    {
                        list = prescriptionBusiness.GetListSscheduleDepartmentDetail(shce.ScheduleID, StartTime, ssTotalPrescription.DepartmentID, 0, 0, ConfigUtil.Instance.SelectPharmacology);
                        tip = new SortingPreTotalDetail();
                        tip.listData = list;
                        tip.scheduleID = shce.ScheduleName;
                        tip.ShowDialog();
                    }
                    break;
                case "ScanningTotalQty":
                    if (null != ssTotalPrescription && ssTotalPrescription.ScanningTotalQty > 0)
                    {
                        list = prescriptionBusiness.GetListSscheduleDepartmentDetail(shce.ScheduleID, StartTime, ssTotalPrescription.DepartmentID, 1, 0, ConfigUtil.Instance.SelectPharmacology);
                        tip = new SortingPreTotalDetail();
                        tip.listData = list;
                        tip.scheduleID = shce.ScheduleName;
                        tip.ShowDialog();
                    }
                    break;
                case "UnScanningTotalQty":
                    if (null != ssTotalPrescription && ssTotalPrescription.UnScanningTotalQty > 0)
                    {
                        list = prescriptionBusiness.GetListSscheduleDepartmentDetail(shce.ScheduleID, StartTime, ssTotalPrescription.DepartmentID, 2, 0, ConfigUtil.Instance.SelectPharmacology);
                       
                        tip = new SortingPreTotalDetail();
                        tip.listData = list;
                        tip.scheduleID = shce.ScheduleName;
                        tip.ShowDialog();
                    }
                    break;
                case "UnBackTotalQty":
                    if (null != ssTotalPrescription && ssTotalPrescription.UnBackTotalQty > 0)
                    {
                        list = prescriptionBusiness.GetListUnBackDepartmentDetail(shce.ScheduleID, StartTime, ssTotalPrescription.DepartmentID, ConfigUtil.Instance.SelectPharmacology);
                        UnBackDetail tip1 = new UnBackDetail();
                        tip1.listData = list;
                        tip1.scheduleID = shce.ScheduleName;
                        tip1.ShowDialog();
                    }
                    break;
            }
        }

    }
}
