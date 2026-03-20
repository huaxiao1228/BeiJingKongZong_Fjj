using Hnbc.Access.BusinessServer.SS;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.SS;
using Hnbc.SSMain.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;

namespace Hnbc.SSMain.Views
{
    /// <summary>
    ///  系统参数
    /// </summary>
    public partial class SystemSetPlugin : UserControl, IPlugin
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

        public string GetName()
        {
            return this.ToString();
        }
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public SystemSetPlugin()
        {
            InitializeComponent();
        }

        private void Control_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (MainToolUtil.IsUnderTabHeader(e.OriginalSource as DependencyObject))
                MainToolUtil.CommitTables((sender as DataGrid));
        }

        private MSysUserFramBusiness mSysUserFramBusiness = new MSysUserFramBusiness();
       // private List<MSysOrganization> Orglist = new List<MSysOrganization>();
        /// <summary>
        /// 初始化数据
        /// </summary>
        public void Initialize()
        {
            //获取模组信息
            SerialAgrMian.Instance.OnReadUnitEventArgs = OnReadUnitEventArgs;
            SerialAgrMian.Instance.OnCalibratedEventArgs = OnCalibratedEventArgs;

            Refresh();

            InitializeDrawerPostion();
            //this.dtGridBasketSysOrganization.ItemsSource = Orglist = mSysUserFramBusiness.GetALLSysOrganization();
            foreach (var v in SysMemory.Instance.Orglist)
            {
                foreach (var item in SysMemory.Instance.DicBaseketDepartment.Values)
                {
                    if (item.DepartmentID == v.OrganizationID)
                    {
                        v.Nos += "◢" + item.BasketID + " ";
                    }
                }
            }
           
            this.dtGridBasketSysOrganization.ItemsSource = SysMemory.Instance.Orglist.OrderByDescending(x=>x.Nos);
        }
        /// <summary>
        /// 刷新
        /// </summary>
        public void Refresh()
        {
            //this.txtMaxDepNum.Value = ConfigUtil.Instance.MaxSortNum;
           // this.txtIsReturn.IsChecked = ConfigUtil.Instance.IsCheckReturn;
            this.txtIsAutoLogin.IsChecked = ConfigUtil.Instance.IsAutoLogin;
           // this.txtIsCaptureLogin.IsChecked = ConfigUtil.Instance.IsCaptureLogin;
            this.txtExpBoxNo.Text = ConfigUtil.Instance.ExpBasketNo.ToString();
           this.txtIsAdaptiveScheduling.IsChecked = ConfigUtil.Instance.IsAdaptiveScheduling;

            this.txtSizeLength50.Value = ConfigUtil.Instance.SizeLength50;
            this.txtSizeLength100.Value = ConfigUtil.Instance.SizeLength100;
            this.txtSizeLength150.Value = ConfigUtil.Instance.SizeLength150;
            this.txtSizeLength250.Value = ConfigUtil.Instance.SizeLength250;
            this.txtSizeLength500.Value = ConfigUtil.Instance.SizeLength500;
            //高度
            this.txtSizeHeight50.Value = ConfigUtil.Instance.SizeHeight50;
            this.txtSizeHeight100.Value = ConfigUtil.Instance.SizeHeight100;
            this.txtSizeHeight150.Value = ConfigUtil.Instance.SizeHeight150;
            this.txtSizeHeight250.Value = ConfigUtil.Instance.SizeHeight250;
            this.txtSizeHeight500.Value = ConfigUtil.Instance.SizeHeight500;
            //宽度
            this.txtSizeWidth50.Value = ConfigUtil.Instance.SizeWidth50;
            this.txtSizeWidth100.Value = ConfigUtil.Instance.SizeWidth100;
            this.txtSizeWidth150.Value = ConfigUtil.Instance.SizeWidth150;
            this.txtSizeWidth250.Value = ConfigUtil.Instance.SizeWidth250;
            this.txtSizeWidth500.Value = ConfigUtil.Instance.SizeWidth500;

            this.txtSizeParameter50.Value = ConfigUtil.Instance.SizeParameter50;
            this.txtSizeParameter100.Value = ConfigUtil.Instance.SizeParameter100;
            this.txtSizeParameter150.Value = ConfigUtil.Instance.SizeParameter150;
            this.txtSizeParameter250.Value = ConfigUtil.Instance.SizeParameter250;
            this.txtSizeParameter500.Value = ConfigUtil.Instance.SizeParameter500;

            txtA.Text= ConfigurationManager.AppSettings["VA"];
            txtB.Text = ConfigurationManager.AppSettings["VB"];
            txtH.Text = ConfigurationManager.AppSettings["VH"];
            txtX.Text = ConfigurationManager.AppSettings["YZ"];


        }

        /// <summary>
        /// 绑定篮子
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSetBasket_Click(object sender, RoutedEventArgs e)
        {
            MSysOrganization item = dtGridBasketSysOrganization.SelectedItem as MSysOrganization;

            if (item != null)
            {
                BasketPutForm basketFrm = new BasketPutForm();
                basketFrm.Department = item;
                basketFrm.OnSuccessAndFailureEvgs += SuccessAndFailureEvgs;
                basketFrm.ShowDialog();
            }
        }

        public void SuccessAndFailureEvgs(SuccessFailureEvgs evgs)
        {
            this.dtGridBasketSysOrganization.Items.Refresh();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveConfig_Click(object sender, RoutedEventArgs e)
        {
            //获取Configuration对象
            Configuration config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            // config.AppSettings.Settings["TypeSs"].Value = "2";
           // config.AppSettings.Settings["MaxSortNum"].Value = txtMaxDepNum.Value.ToString();
           // config.AppSettings.Settings["IsCheckReturn"].Value = txtIsReturn.IsChecked == true ? true.ToString() : false.ToString();
            config.AppSettings.Settings["IsAutoLogin"].Value = txtIsAutoLogin.IsChecked == true ? true.ToString() : false.ToString();
           // config.AppSettings.Settings["IsCaptureLogin"].Value = txtIsCaptureLogin.IsChecked == true ? true.ToString() : false.ToString();
            config.AppSettings.Settings["ExpBasketNo"].Value = txtExpBoxNo.Text;
            config.AppSettings.Settings["IsAdaptiveScheduling"].Value = txtIsAdaptiveScheduling.IsChecked == true ? true.ToString() : false.ToString();
            if(txtIsAdaptiveScheduling.IsChecked == true)
            {
                bool isNumber1 = Regex.IsMatch(txtA.Text.Trim(), @"^\d+(\.\d+)?$");
                bool isNumber2 = Regex.IsMatch(txtB.Text.Trim(), @"^\d+(\.\d+)?$");
                bool isNumber3 = Regex.IsMatch(txtH.Text.Trim(), @"^\d+(\.\d+)?$");
                bool isNumber4 = Regex.IsMatch(txtX.Text.Trim(), @"^\d+(\.\d+)?$");
                if(isNumber1 && isNumber2 && isNumber3 && isNumber4)
                {
                    config.AppSettings.Settings["VA"].Value = txtA.Text.Trim();
                    config.AppSettings.Settings["VB"].Value = txtB.Text.Trim();
                    config.AppSettings.Settings["VH"].Value = txtH.Text.Trim();
                    config.AppSettings.Settings["YZ"].Value = txtX.Text.Trim();
                    SysMemory.Instance.BasketBoxCubage =Convert.ToInt32((Convert.ToInt32(txtA.Text.Trim()) * Convert.ToInt32(txtB.Text.Trim()) * Convert.ToInt32(txtH.Text.Trim()) * double.Parse(txtX.Text.Trim())).ToString());
                    ConfigUtil.Instance.IsAdaptiveScheduling= txtIsAdaptiveScheduling.IsChecked == true ? true : false;
                }
                else
                {
                    MessageBox.Show("请输入数字");
                    return;
                }
            }
            config.Save();
            //刷新，否则程序读取的还是之前的值（可能已装入内存）
            System.Configuration.ConfigurationManager.RefreshSection("appSettings");
            MessageBox.Show("恭喜你,设备参数保存成功!", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        }

        private void btnSaveSize_Click(object sender, RoutedEventArgs e)
        {
            //获取Configuration对象
            Configuration config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            config.AppSettings.Settings["SizeLength50"].Value = this.txtSizeLength50.Value.ToString();
            config.AppSettings.Settings["SizeLength100"].Value = this.txtSizeLength100.Value.ToString();
            config.AppSettings.Settings["SizeLength150"].Value = this.txtSizeLength150.Value.ToString();
            config.AppSettings.Settings["SizeLength250"].Value = this.txtSizeLength250.Value.ToString();
            config.AppSettings.Settings["SizeLength500"].Value = this.txtSizeLength500.Value.ToString();

            config.AppSettings.Settings["SizeHeight50"].Value = this.txtSizeHeight50.Value.ToString();
            config.AppSettings.Settings["SizeHeight100"].Value = this.txtSizeHeight100.Value.ToString();
            config.AppSettings.Settings["SizeHeight150"].Value = this.txtSizeHeight150.Value.ToString();
            config.AppSettings.Settings["SizeHeight250"].Value = this.txtSizeHeight250.Value.ToString();
            config.AppSettings.Settings["SizeHeight500"].Value = this.txtSizeHeight500.Value.ToString();

            config.AppSettings.Settings["SizeWidth50"].Value = this.txtSizeWidth50.Value.ToString();
            config.AppSettings.Settings["SizeWidth100"].Value = this.txtSizeWidth100.Value.ToString();
            config.AppSettings.Settings["SizeWidth150"].Value = this.txtSizeWidth150.Value.ToString();
            config.AppSettings.Settings["SizeWidth250"].Value = this.txtSizeWidth250.Value.ToString();
            config.AppSettings.Settings["SizeWidth500"].Value = this.txtSizeWidth500.Value.ToString();

            config.Save();
            //刷新，否则程序读取的还是之前的值（可能已装入内存）
            System.Configuration.ConfigurationManager.RefreshSection("appSettings");




            //更新体积
            SysMemory.Instance.SizeCubage[50] = ConfigUtil.Instance.SizeLength50 * ConfigUtil.Instance.SizeHeight50 * ConfigUtil.Instance.SizeWidth50;
            SysMemory.Instance.SizeCubage[100] = ConfigUtil.Instance.SizeLength100 * ConfigUtil.Instance.SizeHeight100 * ConfigUtil.Instance.SizeWidth100;
            SysMemory.Instance.SizeCubage[150] = ConfigUtil.Instance.SizeLength150 * ConfigUtil.Instance.SizeHeight150 * ConfigUtil.Instance.SizeWidth150;
            SysMemory.Instance.SizeCubage[250] = ConfigUtil.Instance.SizeLength250 * ConfigUtil.Instance.SizeHeight250 * ConfigUtil.Instance.SizeWidth250;
            SysMemory.Instance.SizeCubage[500] = ConfigUtil.Instance.SizeLength500 * ConfigUtil.Instance.SizeHeight500 * ConfigUtil.Instance.SizeWidth500;


            MessageBox.Show("恭喜你,输液袋参数保存成功!", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveParameter_Click(object sender, RoutedEventArgs e)
        {
            //获取Configuration对象
            Configuration config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            config.AppSettings.Settings["SizeParameter50"].Value = this.txtSizeParameter50.Value.ToString();
            config.AppSettings.Settings["SizeParameter100"].Value = this.txtSizeParameter100.Value.ToString();
            config.AppSettings.Settings["SizeParameter150"].Value = this.txtSizeParameter150.Value.ToString();
            config.AppSettings.Settings["SizeParameter250"].Value = this.txtSizeParameter250.Value.ToString();
            config.AppSettings.Settings["SizeParameter500"].Value = this.txtSizeParameter500.Value.ToString();

            config.Save();
            System.Configuration.ConfigurationManager.RefreshSection("appSettings");

            SysMemory.Instance.SizeLengthDicChange[50] = this.txtSizeParameter50.Value;
            SysMemory.Instance.SizeLengthDicChange[100] = this.txtSizeParameter100.Value;
            SysMemory.Instance.SizeLengthDicChange[150] = this.txtSizeParameter150.Value;
            SysMemory.Instance.SizeLengthDicChange[250] = this.txtSizeParameter250.Value;
            SysMemory.Instance.SizeLengthDicChange[500] = this.txtSizeParameter500.Value;

            MessageBox.Show("恭喜你,输液袋参数保存成功!", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        }

        /// <summary>
        /// 标定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCalibration_Click(object sender, RoutedEventArgs e)
        {
            SendProtocol protocol = new SendProtocol();
            protocol.InstructionType = InstructionType.Calibrated;
            SerialAgrMian.Instance.AddSendQueue(protocol);

            MessageBox.Show("初始化标定指令已发送!", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        }

        public void OnCalibratedEventArgs(object sender, ReceiveProtocol args)
        {
            string msg = string.Format("标定位置:{0} 状态:{1}", args.Positon, args.DrawerStatus.GetEnumDescription());

            this.Dispatcher.BeginInvoke((Action)delegate
            {
                Label tx = new Label();
                tx.Margin = new Thickness(0);
                tx.Padding = new Thickness(0);
                tx.FontSize = 20;
                tx.Foreground = System.Windows.Media.Brushes.Yellow;
                tx.Content = string.Format("{0}:{1}", DateTime.Now.ToString(), msg);
                this.labMessage.Items.Insert(0, tx);

                //如果消息大于12条，则删除最后一条
                if (labMessage.Items.Count > 12)
                {
                    labMessage.Items.RemoveAt(12);
                }
            });
        }
        //**以下信息为Tabel第二页操作数据************************************************************************************************************************/

        /// <summary>
        ///槽位信息初始化，主要用于屏蔽与非屏蔽问题
        /// </summary>
        public void InitializeDrawerPostion()
        {
            dgvDrawer.ItemsSource = SysMemory.Instance.ListDrawer.Where(p => p.ArundFlag == "1").ToList<SsDrawer>();
            dgvDrawer.Items.Refresh();
        }
        /// <summary>
        /// 发送屏蔽信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSavePonstion_Click(object sender, RoutedEventArgs e)
        {
            List<SsDrawer> list = dgvDrawer.ItemsSource as List<SsDrawer>;

            //创建8位的数组 ，为了应付 0x0c指令 ，设置模组屏蔽
            UInt32[] uint32 = new UInt32[32];
            UInt32 index = 1;
            for (int i = 0; i < 32; i++)
            {
                uint32[i] = index;
                index = index * 2;
            }

            //累计需要屏蔽的值
            UInt32 tempuint32 = 0;
            foreach (SsDrawer item in list)
            {
                if (item.IsShield)
                {
                    tempuint32 += uint32[Convert.ToInt32(item.Positon) - 1];
                }
            }

            SendProtocol protocol = new SendProtocol();
            protocol.InstructionType = InstructionType.ShieldUnit;
            protocol.ShieldUnitByte = BitConverter.GetBytes(tempuint32); //将累计的值转换为byte数组
            SerialAgrMian.Instance.AddSendQueue(protocol);

            MessageBox.Show("设置屏蔽单元成功!", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        /// <summary>
        /// 获取屏蔽信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGetPonstion_Click(object sender, RoutedEventArgs e)
        {
            SendProtocol protocol = new SendProtocol();
            protocol.InstructionType = InstructionType.ReadUnit;
            SerialAgrMian.Instance.AddSendQueue(protocol);
        }

        /// <summary>
        /// 读取模组信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnReadUnitEventArgs(object sender, ReceiveProtocol args)
        {
            //从第八位开始，4位结束,倒叙排序； 由于协议是：25-32模组 17-24模组  9-16模组 1-8模组 ，我如果倒叙之后，就是1-32的字符串，
            byte[] bytePostion = args.ReviceBytes.ToList().GetRange(8, 4).ToArray().Reverse().ToArray();
            //将数组转换为32个长度的二进制字符串；
            string binaryStr = ByteToBinaryStr(bytePostion);
            //将按11111111111等字符串转为数组，由于索引使用
            char[] charbinaryStr = binaryStr.ToArray();

            List<SsDrawer> list = dgvDrawer.ItemsSource as List<SsDrawer>;
            foreach (SsDrawer item in list)
            {
                item.IsShield = charbinaryStr[Convert.ToInt32(item.Positon) - 1].ToString() == "1" ? true : false;
            }
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                this.dgvDrawer.Items.Refresh();
            });

        }


        /// <summary>
        /// 将二进制字符串转换为二进制
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static String ByteToBinaryStr(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            // 将每一个十六进制字符分别转换成一个四位的二进制字符  
            for (int i = 0; i < bytes.Length; i++)
            {
                //将十进制转换为二进制字符串
                string tempstring = Convert.ToString(bytes[i], 2).PadLeft(8, '0');

                //倒叙字符串
                string ReverseString = new string(tempstring.ToCharArray().Reverse().ToArray());
                sb.Append(ReverseString);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            SsDrawer item = this.dgvDrawer.SelectedItem as SsDrawer;
            if ((sender as CheckBox).IsChecked == true)
            {
                item.IsShield = true;
            }
            else
            {
                item.IsShield = false;
            }
        }
        private void btnExpBoxNo_Click(object sender, RoutedEventArgs e)
        {
            ExpBasketPutForm basketFrm = new ExpBasketPutForm();
            basketFrm.Department = new MSysOrganization();
            basketFrm.Department.OrganizationID = "ExceptionDepartmentId";
            basketFrm.Department.OrganizationName = "异常分拣区";
            basketFrm.Department.BaskNoString = txtExpBoxNo.Text;
            basketFrm.OnSuccessAndFailureEvgs += SuccessAndFailureEvgs;
            basketFrm.ShowDialog();
            txtExpBoxNo.Text = basketFrm.Department.BaskNoString;

        }
        private void btnQuery_Click(object sender, RoutedEventArgs e)
        {
            this.dtGridBasketSysOrganization.ItemsSource = SysMemory.Instance.Orglist.Where(p => p.OrganizationName.Contains(this.txtOrgName.Text) || p.OrganizationID.Contains(this.txtOrgName.Text)).ToList().OrderByDescending(x => x.Nos);
            this.dtGridBasketSysOrganization.Items.Refresh();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string tag = btn.Tag.ToString();
            BasketMaxNumSet max = new BasketMaxNumSet();
            switch (tag)
            {
                case "All":
                    max.md = null;
                    break;
                case "single":
                    MSysOrganization organization = this.dtGridBasketSysOrganization.SelectedItem as MSysOrganization;
                    max.md = organization;
                    break;
            }
            if (max.ShowDialog() == true)
            {
                SysMemory.Instance.Orglist = mSysUserFramBusiness.GetALLSysOrganization();
                this.dtGridBasketSysOrganization.ItemsSource = SysMemory.Instance.Orglist.Where(p => p.OrganizationName.Contains(this.txtOrgName.Text) || p.OrganizationID.Contains(this.txtOrgName.Text)).ToList();
                dtGridBasketSysOrganization.Items.Refresh();
            }
        }
    }
}
