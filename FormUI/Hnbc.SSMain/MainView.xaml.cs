using Hnbc.Access.BusinessServer;
using Hnbc.SSMain.Common;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Hnbc.Protocol.SerialCode.SS;
using System.Threading;
using System.Net;
using Hnbc.Access.BusinessServer.SS;
using Hnbc.SSMain.Views;
using MahApps.Metro.Controls;
using System.ServiceModel;
using System.ComponentModel;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;
using System.Threading.Tasks;

namespace Hnbc.SSMain
{
    /// <summary>
    /// 主页面
    /// </summary>
    public partial class MainView : Window, IPlugin
    {
        /// <summary>
        /// 工作区域背景
        /// </summary>
        public Workground WorkGround = new Workground();
        #region Fildes
        //public VideoHelper videoHelper = new VideoHelper();
        private static MainView instance = null;
        public static MainView Instance { get { return instance; } }
        #endregion

        /// <summary>
        /// 权限键值对集合
        /// 键：菜单编号；值：插件对象
        /// </summary>
        private Dictionary<string, object> PermissionsDictionary = new Dictionary<string, object>();

        MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        public MainView()
        {
            InitializeComponent();
            MessageManager.Register(this);
            this.MaxHeight = SystemParameters.PrimaryScreenHeight;
            instance = this;
            this.Loaded += MainView_Loaded;
            // this.WindowState = WindowState.Maximized;
            this.Width = System.Windows.SystemParameters.WorkArea.Width;
            this.Height = System.Windows.SystemParameters.WorkArea.Height;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            //初始化，首界面替换为
            TransItemHome.Content = WorkGround;

            Thread t = new Thread(Initialize);
            t.IsBackground = true;
            t.Start();

            WriteBack.Instance.StartThread();//启动回传线程
        }


        ComponentResourceManager resources = new ComponentResourceManager(typeof(MainView));
        ServiceHost serviceWorkStation = null;
        public void Initialize()
        {
            // 初始下位机通讯串口
            SerialAgrMian.Instance.PortName = ConfigUtil.Instance.PortName;
            SerialAgrMian.Instance.BaudRate = ConfigUtil.Instance.BaudRate;
            SerialAgrMian.Instance.OnOpenSerialEventArgs = OpenSerialEventArgs;
            SerialAgrMian.Instance.OnEveryALLEventArgs = OnEveryALLEventArgs;
            SerialAgrMian.Instance.Start();
            //初始化扫描枪通讯串口
            ScanningMain.Instance.PortNames = ConfigUtil.Instance.BarScanningPorts;
            ScanningMain.Instance.BaudRate = ConfigUtil.Instance.BarScanningBaudRate;
            ScanningMain.Instance.BarScanningType = ConfigUtil.Instance.BarScanningType;
            ScanningMain.Instance.OnScanningOpenClosed = OnScanningOpenClosed;
            ScanningMain.Instance.Start();
            //手持扫描枪事件
            HoldScanningMain.Instance.PortName = ConfigUtil.Instance.HoldScanningPort;
            HoldScanningMain.Instance.BaudRate = ConfigUtil.Instance.HoldScanningBaudRate;
            HoldScanningMain.Instance.Start();
            //深圳儿童医院需要启动该线程 WebService推送过来的数据
            if (ConfigUtil.Instance.ClinetAttribute == ClinetAttribute.ShenzhenErtong)
            {
                serviceWorkStation = new ServiceHost(typeof(HNBCService));
                serviceWorkStation.Open();
                // HNBCService t = serviceWorkStation.Description.;
                //serviceWorkStation.
                //if (serviceWorkStation.State != CommunicationState.Closed)//判断服务是否关闭
                //{
                //    serviceWorkStation.Close();
                //}
            }

        }
        public void OpenSerialEventArgs(object sender, bool status)
        {
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                if (status)
                {
                    EllipsePort.Fill = new SolidColorBrush(Colors.Lime);
                    EllipsePort.ToolTip = "控制板连接正常";

                }
                else
                {
                    EllipsePort.Fill = new SolidColorBrush(Colors.Red);
                    EllipsePort.ToolTip = "控制板连接失败";
                    //MessageBox.Show("控制板连接失败!", "提示", MessageBoxButton.OK);
                }
            });
        }
        public void OnScanningOpenClosed(bool IsOpen)
        {
           this.Dispatcher.BeginInvoke((Action)delegate
           {
               if (IsOpen)
               {
                   EllipseScanning.Fill = new SolidColorBrush(Colors.Lime);
                   EllipseScanning.ToolTip = "扫描枪连接正常";
               }
               else
               {
                   EllipseScanning.Fill = new SolidColorBrush(Colors.Red);
                   EllipseScanning.ToolTip = "扫描抢设备连接失败";
                   MessageBox.Show("扫描抢设备连接失败!", "提示", MessageBoxButton.OK);
               }
           });
        }
        private void MainView_Loaded(object sender, RoutedEventArgs e)
        {
            Task.Factory.StartNew(() =>
            {
                if (ConfigUtil.Instance.EnableFaceLogin)
                {
                    SysMemory.Instance.prepare();
                    SysMemory.Instance.Pr.isLock = false;
                }

            });
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                labVer.Content = "软件版本：" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                InitializedTime();
                OnUserLogin();
                //ShowContionState();
            });

        }
        public void OnEveryALLEventArgs(object sender, ReceiveProtocol args)
        {
            switch (args.InstructionType)
            {
                //分拣回复
                case InstructionType.Sorting:
                    string msg = string.Format("返回:{0} 类型:{1} 位置{2} 状态{3} 篮{4} 袋{5}", args.ReviceHexString, args.InstructionType.GetEnumDescription(), args.Positon, args.ReceiveSorting.DrawerStatus.GetEnumDescription(), args.ReceiveSorting.BasketNo, args.ReceiveSorting.BagNo);
                    OwnerLog.Instance.SortLog.Info(msg);
                    break;
                //设备故障信息
                case InstructionType.DeviceError:
                    msg = string.Format("返回:{0} 类型:{1} 状态{2}", args.ReviceHexString, args.InstructionType.GetEnumDescription(), args.DrawerStatus.GetEnumDescription());
                    OwnerLog.Instance.SortLog.Info(msg);
                    break;
            }
        }
        /// <summary>
        /// 加载任务栏显示的药材位置信息
        /// </summary>
        /// <param name="message"></param>
        public void LoadTaskBar(string message)
        {
            this.Dispatcher.BeginInvoke((Action)delegate { labCmd.Content = message; });
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        public void OnUserLogin()
        {
            ILogin login = null;
            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                login = new LoginFView(this);

            }
            else
            {
                login = new LoginView(this);
            }
            //登录成功
            if (login.ShowDialog() == true)
            {
                ////登录失败
                //if (login.DialogResultEx == true)
                //{

                    if (OwnerUser.Instance.CurrentLoginUser != null)
                    {
                        //开始录像
                        labMainLogo.Content = OwnerUser.Instance.SysOrganization == null ? "111" : OwnerUser.Instance.SysOrganization.OrganizationName;
                        string welsinge = string.Format("欢迎[ {0} ]使用海川全自动分拣系统", OwnerUser.Instance.CurrentLoginUser == null ? "222" : OwnerUser.Instance.CurrentLoginUser.EmployeeName);
                        labUserInfo.Content = welsinge;
                    }
                    else
                    {
                        string welsinge = string.Format("欢迎[ {0} ]使用海川全自动分拣系统", "hello");
                        labUserInfo.Content = welsinge;
                    }
                //}
            }
        }
        public void AddWrapanlChildren(Button btn)
        {
            //菜单加载；如果里面有则不需要添加
            foreach (var item in wrapanl.Children)
            {
                Button b = item as Button;
                if (b.Name == btn.Name)
                {
                    return;
                }
            }
            btn.Click += new RoutedEventHandler(OnButtonClick);
            wrapanl.Children.Add(btn);
        }
        /// <summary>
        /// 点击界面调整界面
        /// </summary>
        /// <param name="selectedItem">选择菜单</param>
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            MSysFramRoleMenu menu = btn.Tag as MSysFramRoleMenu;
            //如果打开过选择颜色
            foreach (var item in wrapanl.Children)
            {
                Button bttemp = item as Button;
                if (bttemp.Tag != btn.Tag)
                    bttemp.Background = Brushes.Transparent;
                else
                    bttemp.Background = Brushes.CornflowerBlue;
            }
            if (menu == null) { return; }
            IPlugin plugin = null;
            ////权限键值对集合中存在
            if (PermissionsDictionary.ContainsKey(menu.MenuID))
            {
                object myObj = PermissionsDictionary[menu.MenuID];
                plugin = myObj as IPlugin;
                if (plugin == null) return;
                //如果集合中存在，直接赋值
                TransItemHome.Content = plugin;
                //然后刷新
                plugin.Refresh();
            }
            else
            {
                if (menu.LinkURL == "") { MessageBox.Show("插件配置错误!联系管理员或研发人员!"); return; }
                string namespaceStr = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Namespace;
                menu.LinkURL = namespaceStr + "." + menu.LinkURL;
                object myObj = Assembly.GetExecutingAssembly().CreateInstance(menu.LinkURL, false);
                //添加集合
                PermissionsDictionary.Add(menu.MenuID, myObj);
                plugin = myObj as IPlugin;
                //创建上下文资源
                plugin.ParentContainer = ContainerStandard.CreateContainer(TransItemHome, this, plugin, menu, OnButtonClick);
                //主界面显示
                TransItemHome.Content = plugin;
                //初始化数据，可以采用异步
                plugin.Initialize();
            }
        }

        /// <summary>
        /// 初始化系统时间
        /// </summary>
        private void InitializedTime()
        {
            DispatcherTimer sysTimer = new DispatcherTimer();
            sysTimer.Interval = new TimeSpan(0, 0, 1);
            sysTimer.Tick += OnGetSysTimeTick;
            sysTimer.Start();
        }
        /// <summary>
        /// 定时器事件
        /// </summary>
        void OnGetSysTimeTick(object sender, EventArgs e)
        {
            lblTime.Content = DateTime.Now.ToString();

            //在这个定时器中判断一下,自动注销的问题
            //获取电脑没有操作的时间
            long second = SysHcgMain.GetIdleTick();
            //5分钟（300）不操作电脑，则自动注销,由于是分拣机所以需要10(600)分钟
            if (second / 1000 >= 86000)
            {
                if (wrapanl.Children.Count > 0)
                {
                    MessageForm mf = new MessageForm();
                    mf.ShowDialog();
                    if (mf.IsCancle == true)
                    {
                        //直接调用 注销按钮
                        BtnCancel_Click(null, null);
                    }
                }
            }
        }




        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnColse_Click(object sender, RoutedEventArgs e)
        {


            MessageBoxResult Result = MessageBox.Show("您确认要退出该系统吗，请确认分拣是否完毕?", "退出提示", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (Result == MessageBoxResult.OK)
            {
                ScanningMain.Instance.Close();
                HoldScanningMain.Instance.Stop();
                SerialAgrMian.Instance.Stop();
                SmallScreen1.Instance.Stop();
                SmallScreen2.Instance.Stop();
                SmallScreen3.Instance.Stop();
                SmallScreen4.Instance.Stop();
                //if (SysMemory.Instance.Pr != null)
                //{
                //    SysMemory.Instance.Pr.Running = false;
                //    if (!SysMemory.Instance.Pr.Flag)
                //    {
                //        SysMemory.Instance.Pr.Close();
                //    }
                //}
                // 发送结束消息，系统关闭需要根据自己需求关闭
                //  Environment.Exit(0);
                //果断暴力 结束进程
                System.Diagnostics.Process process = System.Diagnostics.Process.GetProcessById(System.Diagnostics.Process.GetCurrentProcess().Id);
                process.Kill();
            }
        }

        /// <summary>
        /// 注销
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {

            //因为登录用，所以必须清空该项
            OwnerUser.Instance.UserLoginTempI = null;
            OwnerUser.Instance.UserLoginTempII = null;

            // OwnerUser.Instance.CurrentLoginUser = null;
            //OwnerUser.Instance.CurrentLoginUserII = null;
            // metroTabControl.Items.Clear();
            //注意首页不能删除 ,所以索引从1开始

            wrapanl.Children.Clear();
            OwnerUser.Instance.SysListRoleMenus.Clear();

            TransItemHome.Content = WorkGround;

            labUserInfo.Content = "欢迎使用海川全自动分拣系统";
            //清理内存
            SysHcgMain.ClearMemory();

            foreach (IPlugin plugin in PermissionsDictionary.Values)
            {
                plugin.Destory();
            }

            //关闭所有的子窗体，防止用户停留在某个子窗体无任何操作，注销之后子窗体还停留在界面上
            foreach (Window wf in Application.Current.Windows)
            {
                //除了主窗体，其他的都关闭
                if (wf != this)
                    wf.Close();
            }


        }





        #region IP接口实现内容，主要用于接收消息
        public ContainerStandard ParentContainer { set; get; }

        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null)
        {
            if (messageType == ConstantsMessageType.S_ElectricId)
            {
                LoadTaskBar(option.Data.ToString());
            }
            //接受到注销指令，主要是我的患者界面，交接班成功
            if (messageType == ConstantsMessageType.P_MsTransfer)
            {
                //直接调用 注销按钮
                BtnCancel_Click(null, null);
            }


        }
        public string GetName()
        {
            return this.ToString();
        }
        #endregion


        private void Viewbox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (wrapanl.Children.Count == 0)
            {
                OnUserLogin();
            }

        }
        /// <summary>
        /// 密码修改功能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnPwd_Click(object sender, RoutedEventArgs e)
        {
            if (OwnerUser.Instance.UserLoginTempI != null)
            {
                MSysFramRoleMenu menu = new MSysFramRoleMenu() { LinkURL = "PwdSetPlugin", MenuID = "3016", MenuName = "密码设置" };
                if (PermissionsDictionary.ContainsKey(menu.MenuID))
                {
                    object myObj = PermissionsDictionary[menu.MenuID];
                    IPlugin plugin = myObj as IPlugin;
                    if (plugin == null) return;

                    //如果集合中存在，直接赋值
                    TransItemHome.Content = plugin;
                    //然后刷新
                    plugin.Refresh();
                }
                else
                {
                    IPlugin plugin = new PwdSetPlugin();

                    PermissionsDictionary.Add(menu.MenuID, plugin);
                    //创建上下文资源
                    plugin.ParentContainer = ContainerStandard.CreateContainer(TransItemHome, this, plugin, menu, OnButtonClick);
                    //主界面显示
                    TransItemHome.Content = plugin;
                    //初始化数据，可以采用异步
                    plugin.Initialize();
                }

            }

        }


    }





}
