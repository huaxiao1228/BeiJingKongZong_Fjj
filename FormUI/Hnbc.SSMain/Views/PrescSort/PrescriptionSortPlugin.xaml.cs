using AForge;
using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.SS;
using Hnbc.DSMain.Common;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.SS;
using Hnbc.SSMain.Common;
using Hnbc.SSMain.Controls;
using Hnbc.Tools.Analy;
using Hnbc.Tools.FastJson;
using Hnbc.Tools.Logs;
using MahApps.Metro.Controls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Xceed.Wpf.Toolkit;

namespace Hnbc.SSMain.Views
{
    /// <summary>
    /// 处方取药
    /// </summary>
    public partial class PrescriptionSortPlugin : UserControl, IPlugin
    {

       
        public PrescriptionSortPlugin()
        {
            InitializeComponent();
            //扫描抢返回信息事件
            ScanningMain.Instance.OnScanningEventArgs = Instance_OnScanningEventArgs;
            //手持扫描枪
            HoldScanningMain.Instance.OnScanningEventArgs = OnHoldScanningEventArgs;

            //下位机返回程序
            SerialAgrMian.Instance.OnConveyorBeltStartSotpEventArgs = OnConveyorBeltStartSotpEventArgs;
            SerialAgrMian.Instance.OnInitializeUnitEventArgs = OnInitializeUnitEventArgs;
            SerialAgrMian.Instance.OnSortingEventArgs = OnSortingEventArgs;
            SerialAgrMian.Instance.OnSetBoxNoEventArgs = OnSetBoxNoEventArgs;
            SerialAgrMian.Instance.OnResetPositonEventArgs = OnResetPositonEventArgs;
            SerialAgrMian.Instance.OnConveyorBeltStartSotpEventArgs = OnConveyorBeltStartSotpEventArgs;
            SerialAgrMian.Instance.OnDeviceErrorEventArgs = OnDeviceErrorEventArgs;
            //yo
            System.Timers.Timer timer = new System.Timers.Timer(1000);
            timer.Elapsed += OnRespondTimedEvent;
            timer.Start();

            //用于隐藏控件
            DispatcherTimer sysTimer = new DispatcherTimer();
            sysTimer.Interval = new TimeSpan(0, 0, 1);
            sysTimer.Tick += Tick;
            sysTimer.Start();
            // 定时查询数据库
            Thread thread = new Thread(QueueListPre);
            thread.IsBackground = true;
            thread.Start();
        }
        public bool IsThread = false;
        /// <summary>
        /// 自动获取数据
        /// </summary>
        public void QueueListPre()
        {
            while (true)
            {
                if (IsThread)
                {
                    InvokeQueue();
                }
                Thread.Sleep(15 * 1000);
            }
        }

        private void InvokeQueue()
        {
            if (sschedule != null)
            {
                //定时去查询数据库
                List<SsSortPrescription> TempQueueList = prescriptionBusiness.GetListSsSortPrescription(sschedule.ScheduleID, StartTime, ConfigUtil.Instance.SelectPharmacology, (int)ClinetAttribute);
                //标示，有新数据新增过来
                //bool status = false;
                foreach (var item in TempQueueList)
                {
                    SsSortPrescription temp = CurrentALLQueueList.FirstOrDefault(p => p.LabelBarCode == item.LabelBarCode);

                    if (temp == null)
                    {
                        CurrentALLQueueList.Add(item);
                        //status = true;
                    }
                    else
                    {
                        temp.PrescriptionStatus = item.PrescriptionStatus;
                        temp.IsConfig = item.IsConfig;
                    }
                }
                IEnumerable<SsSortPrescription> iemnumerables = CurrentALLQueueList.GroupBy(p => p.DepartmentID).Select(x => new SsSortPrescription
                {
                    DepartmentID = x.First().DepartmentID,
                    GrupByDepartmentCount = x.Sum(s => s.Extended7),
                    NeedTotalQty = x.Sum(s => s.Extended7)
                });

                //主要是绑汇总科室需要分拣总数
                foreach (SsSortPrescription item in iemnumerables)
                {
                    IEnumerable<SsDrawer> iemnumerableDrawers = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == item.DepartmentID);
                    foreach (SsDrawer ssDrawer in iemnumerableDrawers)
                    {
                        //看看内存中是否存在该信息
                        if (SysMemory.Instance.DicBaseketDepartment.ContainsKey(ssDrawer.BasketId))
                        {
                            //必须赋值，否则换地方了，数量会清零
                            SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[ssDrawer.BasketId];
                            ssBasketDepart.TotalQty = ssDrawer.TotalQty = item.GrupByDepartmentCount; //赋值所需要的数据，所需分拣总数
                        }
                    }
                }
                // }
            }
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                lab_Tol.Content = CurrentALLQueueList.Count.ToString();
                lab_Cur.Content = CurrentIndexCount = CurrentALLQueueList.Where(p => p.PrescriptionStatus == "5").Count();
                //更新界面总数
                foreach (var item1 in SysMemory.Instance.ListDrawer)
                {
                    SysMemory.Instance.UpdateSsDrawerControl(item1);

                    IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == item1.DepartmentID);
                    SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                    {
                        CurrentAllQty = x.First().CurrentAllQty,
                        CurrentQty = x.Sum(s => s.CurrentQty),
                        BasketCurrentQty = x.Sum(s => s.BasketCurrentQty),
                        //SMCurrentQty = x.Sum(s => s.SMCurrentQty)
                    }).FirstOrDefault();
                   // OwnerLog.Instance.SortLog.Info("CurrentQty:"+ tempDrawerBoxs.CurrentQty+ ";NeedTotalQty:"+ item1.NeedTotalQty+ "DepartmentName:"+ item1.DepartmentName);
                    if (tempDrawerBoxs.CurrentQty >= item1.NeedTotalQty && item1.NeedTotalQty > 0 && tempDrawerBoxs.CurrentQty >0 && !string.IsNullOrEmpty(item1.DepartmentName) && item1.DepartmentName != "机构")
                    {
                        foreach (var item in iemnumerables)
                        {
                            //亮灯服务，绿色的灯，表示已经分拣完成
                            SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Chartreuse);
                            if (item.OrderNo <= 24)
                            {
                                int result = item.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen2.Instance.SendSortQty(item.BasketCurrentQty.ToString(), item.OrderNo);
                                    SmallScreen2.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen2.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                                else
                                {
                                    SmallScreen1.Instance.SendSortQty(item.BasketCurrentQty.ToString(), item.OrderNo);
                                    SmallScreen1.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen1.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                            }
                            else
                            {
                                int result = item.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen4.Instance.SendSortQty(item.BasketCurrentQty.ToString(), item.OrderNo);
                                    SmallScreen4.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen4.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                                else
                                {
                                    SmallScreen3.Instance.SendSortQty(item.BasketCurrentQty.ToString(), item.OrderNo);
                                    SmallScreen3.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen3.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                            }
                        }
                    }
                    if (tempDrawerBoxs.CurrentQty > 0 && item1.NeedTotalQty > 0 && tempDrawerBoxs.CurrentQty < item1.NeedTotalQty)
                    {
                        if (item1.BasketCurrentCubage >= SysMemory.Instance.BasketBoxCubage && item1.isSend)
                        {
                            SysMemory.Instance.UpSsDrawerControlColor(item1, Colors.Red);
                        }
                    }
                }
            });
        }
        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null) { }
        public string GetName() { return this.ToString(); }
        public ContainerStandard ParentContainer { set; get; }

        /// <summary>
        /// 界面列表的数据源头
        /// </summary>
        public List<SsSortPrescription> CurrentList = new List<SsSortPrescription>();
        private static readonly object locker = new object();
        /// <summary>
        /// 当前需要分拣的所有批次队列
        /// </summary>
        public List<SsSortPrescription> CurrentALLQueueList = new List<SsSortPrescription>();


        public int CurrentIndexCount { set; get; }
        public ClinetAttribute ClinetAttribute = ConfigUtil.Instance.ClinetAttribute;
        private SCheckPrescriptionBusiness sCheckPrescriptionBusiness = new SCheckPrescriptionBusiness();
        private XiamenWeb.WebServiceHc webservice = new XiamenWeb.WebServiceHc();//厦门弘爱医院回传WebService对象
        private SsPrescriptionBusiness prescriptionBusiness = new SsPrescriptionBusiness();
        public SelectStatus SelectStatus = SelectStatus.FristSelect;
        Sschedule sschedule;//= cboBatchNo.SelectedItem as Sschedule;
        public DateTime StartTime { set; get; }
        public bool isSearched = true;

        /// <summary>
        /// 初始化
        /// </summary>
        public void Initialize()
        {
            dtxctStartTime.Value = StartTime = TimeUtil.GetTodayBegin();
            //药盒加载
            InitializeDrawer();
            //显示批次
            InitializeBatchNo();

            //初始化单元信息
            new Thread(InitializeUnit).Start();

            dgvPre.ItemsSource = CurrentList;
            dgvPre.Items.Refresh();

            //深圳儿童医院需要启动该线程 WebService推送过来的数据
            if (ClinetAttribute == ClinetAttribute.ShenzhenErtong)
                new Thread(OnReviceWebService).Start();
            //厦门弘爱医院
            if (ClinetAttribute == ClinetAttribute.XiamenHongAI)
            {
                webservice.UpdateMachineStatusCompleted += webservice_UpdateMachineStatusCompleted;
            }
            Task.Factory.StartNew(() =>
            {
                int i = 0;
                while (i < 100)
                {
                    i++;
                    Thread.Sleep(100);
                }
            });

        }
        /// <summary>
        /// 上架信息循环加载
        /// </summary>
        public void InitializeDrawer()
        {
            //判断变量
            int RightLeft = SysMemory.Instance.ListDrawer.Count / 2;
            for (int i = 0; i < SysMemory.Instance.ListDrawer.Count; i++)
            {
                SsDrawer drawer = SysMemory.Instance.ListDrawer[i];
                if (drawer.BasketId != "0")
                {
                    drawer.DepartmentName = SysMemory.Instance.DicBaseketDepartment[drawer.BasketId].OrganizationName;
                    drawer.TotalQty = SysMemory.Instance.DicBaseketDepartment[drawer.BasketId].TotalQty;
                    drawer.CurrentQty = SysMemory.Instance.DicBaseketDepartment[drawer.BasketId].CurrentQty;
                    if (drawer.OrderNo <= 24)
                    {
                        int result = drawer.OrderNo % 2;
                        if (result == 0)
                            SmallScreen2.Instance.SendDeptName(drawer.DepartmentName, drawer.OrderNo);
                        else
                            SmallScreen1.Instance.SendDeptName(drawer.DepartmentName, drawer.OrderNo);
                    }
                    else
                    {
                        int result = drawer.OrderNo % 2;
                        if (result == 0)
                            SmallScreen4.Instance.SendDeptName(drawer.DepartmentName, drawer.OrderNo);
                        else
                            SmallScreen3.Instance.SendDeptName(drawer.DepartmentName, drawer.OrderNo);
                    }

                }
                //小于一半的数据在左边
                if (i < RightLeft)
                {
                    DrawerBasketBox znyh = new DrawerBasketBox(82, ConfigUtil.Instance.TypeSs);
                    znyh.Width = 292;//292
                    znyh.SetData(drawer);
                    //由于右边的排序是降序所以需要将每次插入到首位；
                    this.listWrapPanelRight.Items.Insert(0, znyh);
                    SysMemory.Instance.BasketBoxControlMenory.Add(drawer.PositonKey, znyh);
                }
                else
                {
                    DrawerBasketBox znyh = new DrawerBasketBox(82, ConfigUtil.Instance.TypeSs);
                    znyh.Width = 292;
                    znyh.SetData(drawer);
                    this.listWrapPanelLeft.Items.Add(znyh);
                    SysMemory.Instance.BasketBoxControlMenory.Add(drawer.PositonKey, znyh);
                }
            }
        }
        /// <summary>
        /// 批号
        /// </summary>
        public void InitializeBatchNo()
        {
            cboBatchNo.ItemsSource = prescriptionBusiness.GetListSSchedule(StartTime);
            cboBatchNo.SelectedIndex = 0;
        }

        bool isStart = false;
        bool isSelect = false;
        List<SsDrawer> drawers = new List<SsDrawer>();
        /// <summary>
        /// 初始化信息
        /// </summary>
        public void GetInitializeUnit()
        {
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                LoadMsg msg = new LoadMsg();
                msg.ShowDialog();
            });
            drawers = new List<SsDrawer>();
            foreach (SsDrawer drawer in SysMemory.Instance.ListDrawer)
            {
                if (drawer.ArundFlag == "1")
                {
                    SendProtocol protocol = new SendProtocol();
                    protocol.InstructionType = InstructionType.InitializeUnit;
                    protocol.Positon = drawer.Positon;
                    protocol.BasketUint = new BasketUint();
                    //按容积
                    if (ConfigUtil.Instance.IsAdaptiveScheduling)
                    {
                        protocol.BasketUint.UintType = UintType.Volume;
                        protocol.BasketUint.BoxMaxNum = 100;
                    }
                    else
                    {
                        int MaxSortNum = 32;
                        if (drawer.DepartmentID == "ExceptionDepartmentId")
                            MaxSortNum = 32;
                        else
                        {
                            MSysOrganization organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == drawer.DepartmentID).FirstOrDefault();
                            if (null != organization)
                            {
                                MaxSortNum = organization.MaxSortNum;
                            }
                        }
                        protocol.BasketUint.UintType = UintType.Number;
                        protocol.BasketUint.BoxMaxNum = MaxSortNum;
                    }
                  
                    Thread.Sleep(100);
                    SerialAgrMian.Instance.AddSendQueue(protocol);
                }
            }
            //OwnerLog.Instance.MainLog.Error("isSelect：" + isSelect.ToString());
            //if (isSelect)
            //    isStart = true;
            //else
            //    isStart = false;
            //OwnerLog.Instance.MainLog.Error("isStart：" + isStart.ToString());

            Task.Factory.StartNew(() =>
            {
                Thread.Sleep(2000);
                ReUnit();
            });
        }

        private void ReUnit()
        {
            try
            {
                string msg = string.Format("上报数:{0} ", drawers.Count);
                OwnerLog.Instance.SortLog.Info(msg);
                if (drawers.Count > 0)
                {

                    //对比两个集合中的差异并出来。两种方法取。
                    List<SsDrawer> srGorup = new List<SsDrawer>();
                    foreach (SsDrawer v in SysMemory.Instance.ListDrawer)
                    {
                        SsDrawer md = drawers.Where(x => x.Positon == v.Positon && x.ArundFlag == v.ArundFlag).FirstOrDefault();
                        if (md == null)
                            srGorup.Add(v);
                    }
                    msg = string.Format("未上报数:{0} ", srGorup.Count);
                    OwnerLog.Instance.SortLog.Info(msg);
                    for (int i = 0; i < 4; i++)
                    {
                        foreach (SsDrawer drawer in srGorup)
                        {
                            //msg = string.Format("Positon:{0},ArundFlag:{1} ", drawer.Positon, drawer.ArundFlag);
                            //OwnerLog.Instance.SortLog.Info(msg);
                            if (drawer.ArundFlag == "1")
                            {
                                SendProtocol protocol = new SendProtocol();
                                protocol.InstructionType = InstructionType.InitializeUnit;
                                protocol.Positon = drawer.Positon;
                                protocol.BasketUint = new BasketUint();
                                if (ConfigUtil.Instance.IsAdaptiveScheduling)
                                {
                                    protocol.BasketUint.UintType = UintType.Volume;
                                    protocol.BasketUint.BoxMaxNum = 100;
                                }
                                else
                                {
                                    int MaxSortNum = 32;
                                    if (drawer.DepartmentID == "ExceptionDepartmentId")
                                        MaxSortNum = 32;
                                    else
                                    {
                                        MSysOrganization organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == drawer.DepartmentID).FirstOrDefault();
                                        if (null != organization)
                                        {
                                            MaxSortNum = organization.MaxSortNum;
                                        }
                                    }
                                    protocol.BasketUint.UintType = UintType.Number;
                                    protocol.BasketUint.BoxMaxNum = MaxSortNum;
                                }
                               
                                Thread.Sleep(100);
                                SerialAgrMian.Instance.AddSendQueue(protocol);
                            }
                        }
                    }
                    OwnerLog.Instance.MainLog.Error("isSelect：" + isSelect.ToString());
                    if (isSelect)
                        isStart = true;
                    else
                        isStart = false;
                    OwnerLog.Instance.MainLog.Error("isStart：" + isStart.ToString());
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// 初始化信息
        /// </summary>
        public void InitializeUnit()
        {
            GetInitializeUnit();
            Thread.Sleep(400);
            //初始化之前关掉传送带
            SendProtocol pstop = new SendProtocol();
            pstop.InstructionType = InstructionType.ConveyorBeltStartSotp;
            pstop.StartStop = StartStop.Stop;
            SerialAgrMian.Instance.AddSendQueue(pstop);
            //SmallScreen1.Instance.SendDeptName("测试", 25);
            //SmallScreen1.Instance.SendSortQty("10", 19);
            //SmallScreen1.Instance.SendFinishState("未完成", 19);
            //SmallScreen1.Instance.SendFinishPercent(2, 10, 19);
        }

        /// <summary>
        /// 获取单元信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGetUint_Click(object sender, RoutedEventArgs e)
        {
            new Thread(GetInitializeUnit).Start();
        }

        private void dtxctStartTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            StartTime = Convert.ToDateTime(e.NewValue);
            cboBatchNo.ItemsSource = prescriptionBusiness.GetListSSchedule(StartTime);
            cboBatchNo.Items.Refresh();
        }
        private void cboBatchNo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectStatus = SelectStatus.FristSelect;
            foreach (var item in SysMemory.Instance.ListDrawer)
            {
                if (item.BasketId == ConfigUtil.Instance.ExpBasketNo.ToString())
                {
                    item.CurrentQty = 0;
                }
            }
        }

        /// <summary>
        /// 查询按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelectPre_Click(object sender, RoutedEventArgs e)
        {
            try
            {
              
                CurrentList.Clear();
                this.dgvPre.Items.Refresh();
                StartTime = dtxctStartTime.Value ?? TimeUtil.GetTodayBegin();
                sschedule = cboBatchNo.SelectedItem as Sschedule;
                if (SelectStatus == SelectStatus.FristSelect)
                {//如果不清除原来的数据，那上批次有，本批次没有的数据，还会取到上批次的数据
                    SysMemory.Instance.RefreshDicBaseketDepartment();
                }
                if (sschedule != null)
                {
                    CurrentALLQueueList = prescriptionBusiness.GetListSsSortPrescription(sschedule.ScheduleID, StartTime, ConfigUtil.Instance.SelectPharmacology, (int)ClinetAttribute);
                    if (SelectStatus == SelectStatus.FristSelect)
                    {
                        foreach (var v in CurrentALLQueueList)
                        {
                            v.isSM = false;
                        }
                    }



                    
                    IEnumerable<SsSortPrescription> iemnumerables = CurrentALLQueueList.GroupBy(p => p.DepartmentID).Select(x => new SsSortPrescription
                    {
                        DepartmentID = x.First().DepartmentID,
                        GrupByDepartmentCount = x.Sum(s => s.Extended7),
                        NeedTotalQty = x.Sum(s => s.Extended7)
                        
                    });
                    lab_Tol.Content = CurrentALLQueueList.Count.ToString();
                    lab_Cur.Content = CurrentIndexCount = CurrentALLQueueList.Where(p => p.PrescriptionStatus == "5").Count();
                    //只要重新查询，说明需要新的信息，先清零数据
                    foreach (var item in SysMemory.Instance.ListDrawer)
                    {
                        if (item.BasketId == ConfigUtil.Instance.ExpBasketNo.ToString())
                        {
                            item.TotalQty = 100;
                            item.NeedTotalQty = 1;
                        }
                        else
                        {
                            item.TotalQty = 0;
                            if (SelectStatus == SelectStatus.FristSelect) //选择批号为首次查询，其他的为二次查询
                            {
                                item.CurrentQty = 0;
                                item.BasketCurrentQty = 0;
                                item.BasketCurrentCubage = 0;
                                item.isSend = false;
                                item.isSound = false;
                            }
                        }
                    }
                    
                    //主要是绑汇总科室需要分拣总数
                    foreach (SsSortPrescription item in iemnumerables)
                    {
                        
                        item.GrupPreStatusCurrentQty = CurrentALLQueueList.Where(p => p.DepartmentID == item.DepartmentID && p.PrescriptionStatus == "5").Count();
                        List<SsDrawer> iemnumerableDrawers = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == item.DepartmentID).ToList();
                        for (int i = 0; i < iemnumerableDrawers.Count; i++)
                        {
                            //判断是否是奇数
                            bool Isodd = Convert.ToBoolean(item.GrupPreStatusCurrentQty % 2);
                            //取余数
                            int addCount = item.GrupPreStatusCurrentQty % iemnumerableDrawers.Count;
                            //平均数
                            int astcountQty = item.GrupPreStatusCurrentQty / iemnumerableDrawers.Count;

                            SsDrawer ssDrawer = iemnumerableDrawers[i];
                            //看看内存中是否存在该信息
                            if (SysMemory.Instance.DicBaseketDepartment.ContainsKey(ssDrawer.BasketId))
                            {
                                //赋值所需要的数据，所需分拣总数
                                //必须赋值，否则换地方了，数量会清零
                                SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[ssDrawer.BasketId];
                                if (SelectStatus == SelectStatus.FristSelect) //选择批号为首次查询，其他的为二次查询
                                {
                                    // ssBasketDepart.CurrentQty = ssDrawer.CurrentQty = item.GrupPreStatusCurrentQty;
                                    //如果是奇数，且最后一个改为多个一个数
                                    if (Isodd && i == iemnumerableDrawers.Count - 1 && iemnumerableDrawers.Count != 1) //过滤掉单独
                                    {
                                        ssBasketDepart.CurrentQty = ssDrawer.CurrentQty = astcountQty + addCount;
                                    }
                                    else
                                    {
                                        ssBasketDepart.CurrentQty = ssDrawer.CurrentQty = astcountQty;
                                    }
                                }
                                ssBasketDepart.TotalQty = item.GrupByDepartmentCount; //赋值所需要的数据，所需分拣总数
                                ssDrawer.NeedTotalQty = item.NeedTotalQty; //需要分拣的总数，去除掉药理分类为化疗和营养液的
                                ssDrawer.TotalQty = item.GrupByDepartmentCount; //赋值所需要的数据，所需分拣总数
                            }
                        }
                        //#region 同一个科室多个药框，不再分开显示已分拣完数，统一显示分拣完总数
                        //item.GrupPreStatusCurrentQty = CurrentALLQueueList.Where(p => p.DepartmentID == item.DepartmentID && p.PrescriptionStatus == "5").Count();
                        //IEnumerable<SsDrawer> iemnumerableDrawers = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == item.DepartmentID);
                        //foreach (SsDrawer ssDrawer in iemnumerableDrawers)
                        //{
                        //    //看看内存中是否存在该信息
                        //    if (SysMemory.Instance.DicBaseketDepartment.ContainsKey(ssDrawer.BasketId))
                        //    {
                        //        //必须赋值，否则换地方了，数量会清零
                        //        SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[ssDrawer.BasketId];
                        //        ssBasketDepart.TotalQty = ssDrawer.TotalQty = item.GrupByDepartmentCount; //赋值所需要的数据，所需分拣总数
                        //        ssBasketDepart.CurrentQty = ssDrawer.CurrentQty = item.GrupPreStatusCurrentQty;//已分拣总数
                        //        ssDrawer.NeedTotalQty = item.NeedTotalQty; //需要分拣的总数，去除掉药理分类为化疗和营养液的
                        //    }
                        //}
                        //#endregion
                    }
                    if (SelectStatus == SelectStatus.FristSelect)
                    {
                        isStart = false;
                        isSearched = true;
                        new Thread(GetInitializeUnit).Start();
                        isSelect = true;
                        
                    }
                    else
                    {
                        isStart = true;
                        isSelect = true;
                    }
                    //更新界面总数
                    //Task.Factory.StartNew(() =>
                    //{
                    //    Thread.Sleep(1000);
                    //    foreach (var item in SysMemory.Instance.ListDrawer)
                    //    {
                    //        this.Dispatcher.BeginInvoke((Action)delegate
                    //        {
                    //            SysMemory.Instance.UpdateSsDrawerControlRef(item);
                    //        });
                    //    }
                    //});
                    //更新界面总数
                    foreach (var item in SysMemory.Instance.ListDrawer)
                    {
                        this.Dispatcher.BeginInvoke((Action)delegate
                        {
                            SysMemory.Instance.UpdateSsDrawerControlRef(item,false);
                        });
                    }

                }
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Error("查询分拣信息失败：" + ex.Message + " " + ex.Source + " " + ex.StackTrace);
            }
            //第二次查询
            SelectStatus = SelectStatus.SecondSelect;
        }
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            CurrentList.Clear();
            this.dgvPre.Items.Refresh();
            OwnerLog.Instance.MainLog.Error("btnStart_Click isStart：" + isStart.ToString());
            if (isStart)
            {
                if (!ScanningMain.Instance.getIsOpen())
                {
                    OwnerLog.Instance.MainLog.Info("扫码枪重连");
                    ScanningMain.Instance.PortNames = ConfigUtil.Instance.BarScanningPorts;
                    ScanningMain.Instance.BaudRate = ConfigUtil.Instance.BarScanningBaudRate;
                    ScanningMain.Instance.Start();
                }
                isSearched = false;
                btnSelectPre.IsEnabled = false;
                btnGetUint.IsEnabled = false;
                IsThread = true;
                SysMemory.Instance.RSetIndex();
                SendProtocol protocol = new SendProtocol();
                protocol.InstructionType = InstructionType.ConveyorBeltStartSotp;
                protocol.StartStop = StartStop.Start;
                //发送指令
                SerialAgrMian.Instance.AddSendQueue(protocol);
                labError.Items.Clear();
                btnSelectPre_Click(null, null);
            }
            else
            {
                MsgBox mf = new MsgBox();
                mf.ShowDialog();
            }
        }
        /// <summary>
        /// 停止分拣
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            btnSelectPre.IsEnabled = true;
            btnGetUint.IsEnabled = true;
            //IsThread = false;
            SendProtocol protocol = new SendProtocol();
            protocol.InstructionType = InstructionType.ConveyorBeltStartSotp;
            protocol.StartStop = StartStop.Stop;
            //发送指令
            SerialAgrMian.Instance.AddSendQueue(protocol);
            //关闭串口

        }
        /// <summary>
        /// 扫描抢返回的条码信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Instance_OnScanningEventArgs(object sender, ReceiveCode args)
        {
            //过滤掉回车键与Tab键盘等
            string barcode = FilterBarCode(args.BarCode);
            if (barcode.Contains("##"))
            {
                PrintMessage(string.Format("未识别到条码发送##指令:{0}", barcode));
                //if (ConfigUtil.Instance.UnidentifiedIsSendAbnormal == 1)
                //{
                //    SsSortPrescription pre = new SsSortPrescription();
                //    pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;
                //    pre.SPEC = 250; //默认药袋宽度,查询不到药袋信息，所以按照这个标准
                //    pre.StatusMessage = (int)StatusMessage.PreparationForSortExp;
                //    pre.FinishTime = DateTime.Now.ToString();
                //    //分拣异常区域
                //    SortExpDepment(pre, barcode);
                //    //写入异常记录
                //    prescriptionBusiness.InsertExpPrescription(barcode);
                //}
                //else
                UnidentifiedSend("##");
            }
            else
            {
                PrintMessage(string.Format("扫描条码:{0}", barcode));
                SsSortPrescription pre = CurrentALLQueueList.FirstOrDefault(p => p.LabelBarCode == barcode);
                if (pre != null)
                {
                    //孝感需要判断是否已经进仓，将未进仓的进行分拣异常框
                    if (ClinetAttribute == ClinetAttribute.XiaoganCenter)
                    {
                        string useTime = DateTime.Parse(pre.FinishTime).ToString("yyyy-MM-dd");
                        string loginId = OwnerUser.Instance.CurrentLoginUser.EmployeeID.Remove(0, 1);
                        string Msg, Result;
                        //回传数据
                        sCheckPrescriptionBusiness.CheckPre(pre.ScheduleID, pre.OriginalDepartmentID, useTime, pre.LabelBarCode, loginId, out Result, out Msg);

                        //查询是否有问题，如果是未进仓则分拣到异常框
                        if (Result.Equals("0"))
                        {
                            pre.StatusMessage = (int)StatusMessage.PreparationForSorting;//最好是改个：未进仓则分拣>>到异常框 枚举
                            SortExpDepment(pre, barcode);
                            PrintMessage(string.Format("未进仓则分拣到异常框:{0}", barcode));
                            return;
                        }
                    }
                    else if (ClinetAttribute == ClinetAttribute.ShunDe)
                    {
                        WriteBack.Instance.AddQueue(pre);
                        prescriptionBusiness.UpdateSsSortScanning(pre.LabelBarCode);
                        //if (pre.IsConfig == "1")
                        //{
                        //    pre.StatusMessage = (int)StatusMessage.NotConfig;//未配置
                        //    pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;

                        //    SortExpDepment(pre, barcode);
                        //    PrintError(string.Format("异常状态处方分拣到异常框:{0}-{1}", barcode, StatusMessage.NotConfig.GetEnumDescription()));
                        //    OwnerLog.Instance.SortLog.Info(string.Format("数据异常：{0} {1}", barcode, StatusMessage.NotConfig.GetEnumDescription()));
                        //    //写入异常记录
                        //    prescriptionBusiness.InsertExpPrescription(barcode);
                        //    return;
                        //}
                        //else
                        //{
                        //    WriteBack.Instance.AddQueue(pre);
                        //}
                    }//广州妇儿对退药和未计费，分拣到异常框
                    else if (ClinetAttribute == ClinetAttribute.GZFuEr)
                    {
                        string BarCode = pre.LabelBarCode;
                        string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                        string Msg, Result;
                        sCheckPrescriptionBusiness.CheckPreGZFuEr(BarCode, PrintUserId, out Result, out Msg);
                        //查询是否有问题，如果是未进仓则分拣到异常框
                        if (Result.Equals("0"))
                        {
                            pre.StatusMessage = (int)StatusMessage.PreparationForSorting;//最好是改个：未进仓则分拣>>到异常框 枚举
                            pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;
                            SortExpDepment(pre, barcode);
                            PrintError(string.Format("异常状态处方分拣到异常框:{0}-{1}", barcode, Msg));
                            OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
                            return;
                        }
                        OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
                    }
                    else if (ClinetAttribute == ClinetAttribute.ZhangZhouSY)
                    {
                        //更新扫描时间
                        prescriptionBusiness.UpdateSsSortScanning(pre.LabelBarCode);
                        //异步
                        WriteBack.Instance.AddQueue(pre);
                    }
                    else //if (ClinetAttribute == ClinetAttribute.ShunDe)
                    {
                        prescriptionBusiness.UpdateSsSortScanning(pre.LabelBarCode);
                        //异步
                        WriteBack.Instance.AddQueue(pre);
                    }
                    //空总特殊需求，已分拣的可以再次分拣
                    //if (pre.StatusMessage == (int)StatusMessage.SortOK)
                    //{
                    //    PrintError(string.Format("该药袋已经分拣过:{0} 科室:{1}", barcode, pre.DepartmentName));
                    //    PrintMessage(string.Format("该药袋已经分拣过发送##指令:{0}", barcode));
                    //    UnidentifiedSend("##");
                    //    return;
                    //}
                    //有可能是多个框子一个科室，所以会出现List,//如果多个框，优先发送里面有数量的
                    IEnumerable<SsDrawer> temps = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == pre.DepartmentID).OrderByDescending(p => p.BasketCurrentQty);
                    if (temps == null || temps.Count() > 0)
                    {
                        string flag = "";
                        SendProtocol protocol = null;
                        bool isMax = false;
                        foreach (SsDrawer item in temps)
                        {
                            //框子位置
                            flag = item.ArundFlag == "1" ? "上" : "下";
                            //权重方式 体积
                            if (ConfigUtil.Instance.IsAdaptiveScheduling)
                            {
                                //首次扫码
                                if (!pre.isSM)
                                {
                                    if (item.BasketCurrentCubage < SysMemory.Instance.BasketBoxCubage)
                                        isMax = false;
                                    else
                                        isMax = true;
                                    OwnerLog.Instance.SortLog.Info(string.Format("BasketCurrentCubage:{0}isMax:{1};Positon:{2} ", item.BasketCurrentCubage, isMax, item.Positon));
                                    if (item.BasketCurrentCubage < SysMemory.Instance.BasketBoxCubage && item.BasketId != "0") //篮子号必须存在，否在不分拣
                                    {
                                        pre.isSM = true;
                                        protocol = new SendProtocol();
                                        protocol.InstructionType = InstructionType.Sorting;
                                        protocol.Positon = item.Positon;
                                        protocol.BasketNo = item.BasketId;
                                        protocol.BagSize = SysMemory.Instance.SizeLengthDic[pre.SPEC];//药袋宽度;//
                                        int indexNo = SysMemory.Instance.GetIndex();
                                        protocol.BagNo = indexNo; //药袋后两位
                                        SysMemory.Instance.DcitonaryIndex[indexNo] = pre;
                                        protocol.SizeLengthChange = SysMemory.Instance.SizeLengthDicChange[pre.SPEC];//药带宽度，主要是动态用户设置的宽度
                                        item.BasketCurrentCubage += SysMemory.Instance.SizeCubage[pre.SPEC];
                                        break;
                                    }
                                }
                                else
                                {
                                    //回流不判断是否满篮 继续发送分拣任务
                                    if (item.BasketId != "0")
                                    {
                                        isMax = false;
                                        protocol = new SendProtocol();
                                        protocol.InstructionType = InstructionType.Sorting;
                                        protocol.Positon = item.Positon;
                                        protocol.BasketNo = item.BasketId;
                                        protocol.BagSize = SysMemory.Instance.SizeLengthDic[pre.SPEC];//药袋宽度;//
                                        int indexNo = SysMemory.Instance.GetIndex();
                                        protocol.BagNo = indexNo; //药袋后两位
                                        SysMemory.Instance.DcitonaryIndex[indexNo] = pre;
                                        protocol.SizeLengthChange = SysMemory.Instance.SizeLengthDicChange[pre.SPEC];//药带宽度，主要是动态用户设置的宽度
                                        break;
                                    }
                                }
                                if (item.BasketCurrentCubage >= SysMemory.Instance.BasketBoxCubage && !item.isSend && !item.isSound)
                                {
                                    item.isSound = true;

                                    Task.Factory.StartNew(async () =>
                                    {
                                        int result = item.OrderNo % 2;
                                        int tiems = 1300;
                                        if (result == 0)
                                            tiems = (item.OrderNo / 2) * 1300;
                                        else
                                            tiems = ((item.OrderNo + 1) / 2) * 1300;
                                        OwnerLog.Instance.SortLog.Info(string.Format("Positon:{0};延时:{1} ", item.Positon, tiems));
                                        await Task.Delay(tiems);
                                        this.Dispatcher.Invoke((Action)delegate
                                        {
                                            //亮灯服务，绿色的灯，表示已经分拣完成
                                            SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Red);
                                        });
                                        item.isSend = true;
                                        if (item.OrderNo <= 24)
                                        {
                                            if (result == 0)
                                            {
                                                SmallScreen2.Instance.SendFinishState("满篮", item.OrderNo);
                                                // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                                double db = (item.CurrentQty * 100) / item.NeedTotalQty;
                                                int jd = (int)Math.Floor(db);
                                                SmallScreen2.Instance.SendFinishPercent(0, jd, item.OrderNo);
                                            }
                                            else
                                            {
                                                SmallScreen1.Instance.SendFinishState("满篮", item.OrderNo);
                                                // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                                double db = (item.CurrentQty * 100) / item.NeedTotalQty;
                                                int jd = (int)Math.Floor(db);
                                                SmallScreen1.Instance.SendFinishPercent(0, jd, item.OrderNo);
                                            }
                                        }
                                        else
                                        {
                                            if (result == 0)
                                            {
                                                SmallScreen4.Instance.SendFinishState("满篮", item.OrderNo);
                                                double db = (item.CurrentQty * 100) / item.NeedTotalQty;
                                                int jd = (int)Math.Floor(db);
                                                SmallScreen4.Instance.SendFinishPercent(0, jd, item.OrderNo);
                                            }
                                            else
                                            {
                                                SmallScreen3.Instance.SendFinishState("满篮", item.OrderNo);
                                                double db = (item.CurrentQty * 100) / item.NeedTotalQty;
                                                int jd = (int)Math.Floor(db);
                                                SmallScreen3.Instance.SendFinishPercent(0, jd, item.OrderNo);
                                            }
                                        }
                                        string ff = string.Empty;
                                        if (result == 0)
                                            ff = "下";
                                        else
                                            ff = "上";
                                        MainToolUtil.VoiceMessage(item.Positon + "号" + ff + "、药筐已满");
                                        MainToolUtil.VoiceMessage(item.Positon + "号" + ff + "、药筐已满");
                                    });
                                }
                            }
                            else //数量计算
                            {
                                //int MaxSortNum = 0;
                                //MSysOrganization organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == pre.DepartmentID).FirstOrDefault();
                                //if (null != organization)
                                //{
                                //    MaxSortNum = organization.MaxSortNum;
                                //}
                                if (item.BasketCurrentQty < pre.MaxSortNum)
                                    isMax = false;
                                else
                                    isMax = true;
                                item.MaxSortNum = pre.MaxSortNum;
                                OwnerLog.Instance.SortLog.Info(string.Format("BasketCurrentQty:{0}MaxSortNum:{1}; ", item.BasketCurrentQty, pre.MaxSortNum));
                                //如果一个科室绑定了多个框，则需要判断框子中是否已经满了，如果满了，则执行下一个框子
                                if (item.BasketCurrentQty < pre.MaxSortNum && item.BasketId != "0") //篮子号必须存在，否在不分拣
                                {
                                    protocol = new SendProtocol();
                                    protocol.InstructionType = InstructionType.Sorting;
                                    protocol.Positon = item.Positon;
                                    protocol.BasketNo = item.BasketId;
                                    protocol.BagSize = SysMemory.Instance.SizeLengthDic[pre.SPEC];//药袋宽度;//
                                    //优先把Index与条码对应起来
                                    int indexNo = SysMemory.Instance.GetIndex();
                                    protocol.BagNo = indexNo; //药袋后两位
                                    SysMemory.Instance.DcitonaryIndex[indexNo] = pre;
                                    protocol.SizeLengthChange = SysMemory.Instance.SizeLengthDicChange[pre.SPEC];//药带宽度，主要是动态用户设置的宽度
                                    break;
                                }
                            }
                        }
                        if (protocol != null)
                        {
                            string Content = ConvertUtil.ByteToHexStr(protocol.ContentByte);
                            string InstructionType = protocol.InstructionType.GetEnumDescription();
                            string BasketNo = protocol.BasketNo;
                            string Positon = protocol.Positon + flag;
                            OwnerLog.Instance.SortLog.Info(string.Format("条码:{0}科室:{1} 篮号:{2} ", barcode, pre.DepartmentName, BasketNo, Positon));
                            OwnerLog.Instance.SortLog.Info(string.Format("发送:{0}类型:{1} 袋号:{2}", Content, InstructionType, protocol.BagNo));
                            SerialAgrMian.Instance.AddSendQueue(protocol);//发送分拣
                            pre.BaskeNo = Convert.ToInt32(protocol.BasketNo); //用于显示列表 篮子号
                            pre.Postion = Positon; //用于显示列表目标位置
                            pre.StatusMessage = (int)StatusMessage.PreparationForSorting;
                            string msg = string.Format("发送分拣:{0}", barcode);
                            PrintMessage(msg);
                        }
                        else
                        {
                            //篮子已经拿走或者已经满了,几率非常小
                            if (isMax)
                            {
                                pre.StatusMessage = (int)StatusMessage.UnBox;
                            }
                            else
                                pre.StatusMessage = (int)StatusMessage.BoxOut;
                            UnidentifiedSend("##");
                            PrintMessage(string.Format("篮子已经拿走发送##指令:{0}", barcode));
                        }
                        lock (locker)
                        {
                            //加入到列表中
                            if (!CurrentList.Contains(pre))
                            {
                                CurrentList.Add(pre);
                            }
                        }
                        this.Dispatcher.BeginInvoke((Action)delegate
                        {
                            dgvPre.Items.Refresh();
                        });

                    }
                    else //无可用框
                    {
                        //循环判断是否有绑定的篮子
                        string BaskeNo = "0";
                        foreach (var dic in SysMemory.Instance.DicBaseketDepartment)
                        {
                            if (pre.DepartmentID == dic.Value.DepartmentID && pre.DepartmentID != "0")
                            {
                                BaskeNo = dic.Value.BasketID;
                                break;
                            }
                        }
                        string msg = string.Format("科室[{0}]未绑定篮子号", pre.DepartmentName);
                        if (BaskeNo != "0")
                        {
                            UnidentifiedSend("##");
                            //PrintMessage(string.Format("科室篮子已拿走发送##指令:{0}", barcode));
                            PrintError(string.Format("科室[{0}]篮子已拿走", pre.DepartmentName));
                        }
                        else
                        {
                            //如果不在分拣队列，则需要创建一个队列
                            pre = new SsSortPrescription();
                            pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;
                            pre.SPEC = 250; //默认药袋宽度,查询不到药袋信息，所以按照这个标准
                            pre.StatusMessage = (int)StatusMessage.PreparationForSortExp;
                            msg = string.Format("科室{0}未绑定篮子号发送", pre.DepartmentName);
                            pre.FinishTime = DateTime.Now.ToString();
                            PrintError(msg);
                            //分拣异常区域
                            SortExpDepment(pre, barcode);
                            Task.Factory.StartNew(() => {

                                //写入异常记录
                                prescriptionBusiness.InsertExpPrescription(barcode);
                                //更新数据库状态
                                prescriptionBusiness.UpdateSsSortPrescription(barcode, "5"); //5表示分拣成功

                            });
                        }

                        //郑大附一医院要求，框子拿走，或者未绑定的，掉到异常框
                        if (ClinetAttribute == ClinetAttribute.ZhengzhouDiFrist)
                        {
                            pre.StatusMessage = (int)StatusMessage.UnDepmentBox;
                            pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;
                            //分拣异常区域
                            SortExpDepment(pre, barcode);
                        }
                    }
                }
                else //不在分拣队列中
                {
                    //如果不在分拣队列，则需要创建一个队列
                    pre = new SsSortPrescription();
                    pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;
                    pre.SPEC = 250; //默认药袋宽度,查询不到药袋信息，所以按照这个标准
                    pre.StatusMessage = (int)StatusMessage.PreparationForSortExp;
                    string msg = string.Format("条码[{0}]不是本批次溶媒", barcode);
                    pre.FinishTime = DateTime.Now.ToString();
                    PrintError(msg);
                    //分拣异常区域
                    SortExpDepment(pre, barcode);
                    //写入异常记录
                    prescriptionBusiness.InsertExpPrescription(barcode);
                }
            }
        }

        /// <summary>
        /// 手持扫描抢返回数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnHoldScanningEventArgs(object sender, ReceiveCode args)
        {
            string barcode = FilterBarCode(args.BarCode);
            SsSortPrescription pre = CurrentALLQueueList.FirstOrDefault(p => p.LabelBarCode == barcode);
            if (pre != null)
            {

                //if (ClinetAttribute == ClinetAttribute.ZhangZhouSY)
                //{
                    //更新扫描时间
                    prescriptionBusiness.UpdateSsSortScanning(pre.LabelBarCode);
                    //异步
                    WriteBack.Instance.AddQueue(pre);
                //}

                if (pre.StatusMessage == (int)StatusMessage.SortOK || pre.PrescriptionStatus == "5")
                {
                    PrintShowTip(barcode, pre.DepartmentName, "已经分拣过");
                    //return;
                }
                //更新数据库状态
                prescriptionBusiness.UpdateSsSortPrescription(pre.LabelBarCode, "5"); //5表示分拣成功
                //篮子号不能为0
                IEnumerable<SsDrawer> temps = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == pre.DepartmentID);

                if (temps == null || temps.Count() > 0)
                {
                    SsDrawer ssDrawer = temps.First();
                    //获取篮子科室信息
                    SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[ssDrawer.BasketId];
                    ssDrawer.CurrentQty++;
                    ssBasketDepart.CurrentQty++;
                    //当前分拣总数
                    CurrentIndexCount++;
                    //手持扫描枪加入回传功能
                    //CheckPrescription(pre);
                    //WriteBack.Instance.AddQueue(pre);
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        
                        //更新内层
                        SysMemory.Instance.UpdateSsDrawerControl(ssDrawer);
                        //分拣完成
                        pre.StatusMessage = (int)StatusMessage.SortOK;
                        lock (locker)
                        {
                            //分拣完成
                            if (CurrentList.Contains(pre))
                                CurrentList.Remove(pre);
                        }
                        this.lab_Cur.Content = CurrentIndexCount;

                    });

                    IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == ssDrawer.DepartmentID);

                    SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                    {
                        CurrentQty = x.Sum(s => s.CurrentQty),
                        BasketCurrentQty = x.Sum(s => s.BasketCurrentQty)
                    }).FirstOrDefault();

                    //如果数量大于或等于所有的数量则需要亮灯服务 目的是将所有的框子都亮灯
                    //if (tempDrawerBoxs.CurrentQty >= ssDrawer.NeedTotalQty)
                    if (tempDrawerBoxs.CurrentQty >= ssDrawer.NeedTotalQty && tempDrawerBoxs.CurrentQty > 0 && tempDrawerBoxs.BasketCurrentQty > 0)
                    {
                        foreach (SsDrawer item in iemnumerables)
                        {
                            this.Dispatcher.BeginInvoke((Action)delegate
                            {
                                //亮灯服务，绿色的灯，表示已经分拣完成
                                SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Chartreuse);
                            });
                        }
                    }

                    //权重方式 体积
                    if (ConfigUtil.Instance.IsAdaptiveScheduling)
                    {
                        //如果框子已经满了按照体积计算
                        if (ssDrawer.BasketCurrentCubage >= SysMemory.Instance.BasketBoxCubage)
                        {
                            this.Dispatcher.BeginInvoke((Action)delegate
                            {
                                //亮灯服务，框子已经满了则亮红色灯Red
                                SysMemory.Instance.UpSsDrawerControlColor(ssDrawer, Colors.Red);
                            });
                        }
                    }
                    else
                    {
                        int MaxSortNum = 0;
                        MSysOrganization organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == pre.DepartmentID).FirstOrDefault();
                        if (null != organization)
                        {
                            MaxSortNum = organization.MaxSortNum;
                        }
                        //如果框子已经满了则亮红色灯Red
                        if (ssDrawer.BasketCurrentQty >= MaxSortNum)
                        {
                            this.Dispatcher.BeginInvoke((Action)delegate
                            {
                                //亮灯服务，框子已经满了则亮红色灯Red
                                SysMemory.Instance.UpSsDrawerControlColor(ssDrawer, Colors.Red);
                            });
                        }
                    }

                    string msgpr = string.Format("手动分拣完成:{0} 篮号{1} 袋号：{2}  ", ssDrawer.Positon, ssDrawer.BasketId, pre.LabelBarCode);
                    PrintMessage(msgpr);
                    PrintShowTip(barcode, pre.DepartmentName, "手动分拣完成");
                }
                else
                {
                    //说明框子没有放回去，此种情况如何处理？
                    PrintShowTip(barcode, pre.DepartmentName, "无可用科室或者无可用框子");
                }
            }
            else
            {
                string msg = string.Format("手动扫描:{0} 不在分拣队列  ", barcode);
                PrintError(msg);
                //不在分拣队列
                //是否需要单独去数据查询数据
            }

            stopwatch.Restart();
        }
        private void UnidentifiedSend(string barcode)
        {
            SendProtocol protocol = new SendProtocol();
            protocol.InstructionType = InstructionType.Sorting;
            protocol.Positon = "66"; //固定
            protocol.BasketNo = "129";//固定
            protocol.BagSize = 1;//药袋宽度;//
            int indexNo = SysMemory.Instance.GetIndex();
            protocol.BagNo = indexNo; //药袋后两位

            SysMemory.Instance.DcitonaryIndex[indexNo] = null;
            SerialAgrMian.Instance.AddSendQueue(protocol);//发送虚拟的分拣任务给下位机

            OwnerLog.Instance.SortLog.Info(string.Format("条码:{0} 科室:固定 篮号:固定 ", barcode));
            string InstructionTypestr = protocol.InstructionType.GetEnumDescription();
            string Content = ConvertUtil.ByteToHexStr(protocol.ContentByte);
            OwnerLog.Instance.SortLog.Info(string.Format("发送:{0}类型:{1} 袋号:{2} ", Content, InstructionTypestr, protocol.BagNo));
        }
        /// <summary>
        /// 分拣异常框
        /// 只有未在分拣队列、科室篮子号未绑定的情况下走异常框流程 
        /// </summary>
        public void SortExpDepment(SsSortPrescription pre, string barcode)
        {
            //不在分拣队列中需要分拣到异常框中
            SsDrawer tempSsDrawer = SysMemory.Instance.ListDrawer.FirstOrDefault(p => p.DepartmentID == pre.DepartmentID);
            if (tempSsDrawer != null)
            {
                SendProtocol protocol = new SendProtocol();
                protocol.InstructionType = InstructionType.Sorting;
                protocol.Positon = tempSsDrawer.Positon;
                protocol.BasketNo = tempSsDrawer.BasketId;
                protocol.BagSize = SysMemory.Instance.SizeLengthDic[pre.SPEC];//药袋宽度;//
                string flag = tempSsDrawer.ArundFlag == "1" ? "上" : "下";
                //优先把Index与条码对应起来
                int indexNo = SysMemory.Instance.GetIndex();
                protocol.BagNo = indexNo; //药袋后两位
                SysMemory.Instance.DcitonaryIndex[indexNo] = pre;

                protocol.SizeLengthChange = SysMemory.Instance.SizeLengthDicChange[pre.SPEC];//药带宽度，主要是动态用户设置的宽度
                string Content = ConvertUtil.ByteToHexStr(protocol.ContentByte);
                string InstructionTypeStr = protocol.InstructionType.GetEnumDescription();
                string BasketNo = protocol.BasketNo;
                string Positon = protocol.Positon + flag;
                OwnerLog.Instance.SortLog.Info(string.Format("条码:{0}科室:{1} 篮号:{2} ", barcode, pre.DepartmentName, BasketNo, Positon));
                OwnerLog.Instance.SortLog.Info(string.Format("发送:{0}类型:{1}  袋号:{2} ", Content, InstructionTypeStr, protocol.BagNo));
                SerialAgrMian.Instance.AddSendQueue(protocol);//发送分拣
                pre.DepartmentID = pre.DepartmentID == null ? SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID : pre.DepartmentID;
                pre.DepartmentName = pre.DepartmentName == null ? SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].OrganizationName : pre.DepartmentName;
                pre.BaskeNo = Convert.ToInt32(protocol.BasketNo); //用于显示列表 篮子号
                pre.Postion = Positon; //用于显示列表目标位置

                pre.LabelBarCode = barcode;
                string msg = string.Format("发送异常分拣区:{0}", barcode);
                PrintMessage(msg);
                //加入到列表中
                SsSortPrescription tempPre = CurrentList.FirstOrDefault(p => p.LabelBarCode == pre.LabelBarCode);
                if (tempPre == null)
                {
                  
                    lock (locker)
                    {
                        //不存在则加入
                        CurrentList.Add(pre);
                    }
                }
                else
                {
                    //如果存在，则替换为最新的
                    SysMemory.Instance.DcitonaryIndex[indexNo] = tempPre;
                }
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    dgvPre.Items.Refresh();
                });

            }
            else
            {
                //异常篮子未绑定，则需要写默认值
                pre.DepartmentID = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID;
                pre.DepartmentName = SysMemory.Instance.DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].OrganizationName;
                pre.BaskeNo = 129; //用于显示列表 篮子号
                pre.Postion = "66"; //用于显示列表目标位置
                pre.LabelBarCode = barcode;
                //异常区域篮子号未绑定
                pre.StatusMessage = (int)StatusMessage.UnExpDepmentBox;


                UnidentifiedSend("##");
                PrintMessage(string.Format("异常篮不存在发送##指令:{0}", barcode));
            }

        }

        /// <summary>
        /// 设备初始化，返回信息委托
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnInitializeUnitEventArgs(object sender, ReceiveProtocol args)
        {
            string msg = string.Format("初始化单元:{0} 上[{1}] 下[{2}]", args.Positon, args.ReceiveUint.LeftBasketNo, args.ReceiveUint.RigthBasketNo);
            OwnerLog.Instance.SortLog.Info(msg);
            PrintMessage(msg);
            //一个位置两个框子
            IEnumerable<SsDrawer> LeftRigths = SysMemory.Instance.ListDrawer.Where(p => p.Positon == args.Positon);
            foreach (SsDrawer item in LeftRigths)
            {
                drawers.Add(item);
                if (item.ArundFlag == "1")
                {
                    if (args.ReceiveUint.LeftBasketNo.ToString() == "0")
                    {
                        //篮子被拿走
                        item.IsNullBasketNo = true;
                    }
                    else
                    {
                        item.IsNullBasketNo = false;
                        item.BasketId = args.ReceiveUint.LeftBasketNo.ToString();
                        item.BasketCurrentQty = args.ReceiveUint.LeftBasketQty;
                    }
                }
                else
                {
                    if (args.ReceiveUint.RigthBasketNo.ToString() == "0")
                    {
                        //篮子被拿走
                        item.IsNullBasketNo = true;
                    }
                    else
                    {
                        item.IsNullBasketNo = false;
                        item.BasketId = args.ReceiveUint.RigthBasketNo.ToString();
                        item.BasketCurrentQty = args.ReceiveUint.RigthBasketQty;
                    }
                }
                if (SysMemory.Instance.DicBaseketDepartment.ContainsKey(item.BasketId) && item.IsNullBasketNo == false)
                {
                    item.DepartmentName = SysMemory.Instance.DicBaseketDepartment[item.BasketId].OrganizationName;
                    item.DepartmentID = SysMemory.Instance.DicBaseketDepartment[item.BasketId].DepartmentID;
                    //必须赋值，否则换地方了，数量会清零
                    SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[item.BasketId];
                    item.TotalQty = ssBasketDepart.TotalQty;
                    item.CurrentQty = ssBasketDepart.CurrentQty;
                    List<SsSortPrescription> pres = CurrentALLQueueList.Where(x => x.PrescriptionStatus == "5" && x.DepartmentID== item.DepartmentID).ToList();
                    if (null != pres)
                        item.CurrentAllQty = pres.Count;
                    pres = CurrentALLQueueList.Where(x => x.DepartmentID == item.DepartmentID).ToList();
                    foreach(var v in pres)
                    {
                        v.isSM = false;
                    }
                    //item.BasketCurrentCubage = 0;
                    //item.isSend = false;
                    //item.isSound = false;
                    if (CurrentALLQueueList.Count > 0)
                    {
                        IEnumerable<SsSortPrescription> iemnumerables = CurrentALLQueueList.GroupBy(p => p.DepartmentID).Select(x => new SsSortPrescription
                        {
                            DepartmentID = x.First().DepartmentID,
                            GrupByDepartmentCount = x.Sum(s => s.Extended7),
                            NeedTotalQty = x.Sum(s => s.Extended7)

                        });
                        foreach (var iemnum in iemnumerables)
                        {
                            if (iemnum.DepartmentID == item.DepartmentID)
                            {
                                item.NeedTotalQty = iemnum.NeedTotalQty;
                            }
                        }
                    }
                }
                else
                {
                    item.DepartmentName = "";
                    item.DepartmentID = "0";
                    item.BasketCurrentQty = 0;
                    item.BasketCurrentCubage = 0;
                    item.isSend = false;
                    item.isSound = false;
                    item.BasketId = "";
                }
                string DepartmentName = string.IsNullOrEmpty(item.DepartmentName) ? (OwnerUser.Instance.SysOrganization == null ? ConfigurationManager.AppSettings["SmallDepartSentCount"].ToString() : OwnerUser.Instance.SysOrganization.OrganizationName) : item.DepartmentName;
                if (item.OrderNo <= 24)
                {
                    int result = item.OrderNo % 2;
                    if (result == 0)
                    {
                        SmallScreen2.Instance.SendDeptName(DepartmentName, item.OrderNo);
                        SmallScreen2.Instance.SendClear(item.OrderNo);
                    }
                    else
                    {
                        SmallScreen1.Instance.SendDeptName(DepartmentName, item.OrderNo);
                        SmallScreen1.Instance.SendClear(item.OrderNo);
                    }
                }
                else
                {
                    int result = item.OrderNo % 2;
                    if (result == 0)
                    {
                        SmallScreen4.Instance.SendDeptName(DepartmentName, item.OrderNo);
                        SmallScreen4.Instance.SendClear(item.OrderNo);
                    }
                    else
                    {
                        SmallScreen3.Instance.SendDeptName(DepartmentName, item.OrderNo);
                        SmallScreen3.Instance.SendClear(item.OrderNo);
                    }
                }
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    SysMemory.Instance.UpdateSsDrawerControlRef(item, false);
                });
                if (item.ArundFlag == "1" && null != item.UnitTime && !item.IsNullBasketNo && !ConfigUtil.Instance.IsAdaptiveScheduling)
                {
                    System.DateTime now = System.DateTime.Now;
                    int UnitTime = 3000;
                    if (!isSearched)
                    {
                        try
                        {
                            UnitTime = Convert.ToInt32(ConfigurationManager.AppSettings["UnitTime"].ToString());
                        }
                        catch { UnitTime = 3000; }
                    }
                    else
                        UnitTime = 60000;
                    TimeSpan timeDiff1 = DateTime.Now - item.UnitTime;
                    OwnerLog.Instance.SortLog.Info(string.Format("UnitTime{0};TotalSeconds:{1} ", item.UnitTime, timeDiff1.TotalSeconds));
                    if (timeDiff1.TotalMilliseconds >= UnitTime)//大于设置的时间范围会再次发生设置最大数指令
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            item.DepartmentName = SysMemory.Instance.DicBaseketDepartment[item.BasketId].OrganizationName;
                            item.DepartmentID = SysMemory.Instance.DicBaseketDepartment[item.BasketId].DepartmentID;

                            SendProtocol protocol = new SendProtocol();
                            protocol.InstructionType = InstructionType.InitializeUnit;
                            protocol.Positon = item.Positon;
                            protocol.BasketUint = new BasketUint();
                            if (ConfigUtil.Instance.IsAdaptiveScheduling)
                            {
                                protocol.BasketUint.UintType = UintType.Volume;
                                protocol.BasketUint.BoxMaxNum = 100;
                            }
                            else
                            {
                                int MaxSortNum = 32;
                                if (item.DepartmentID == "ExceptionDepartmentId")
                                    MaxSortNum = 32;
                                else
                                {
                                    MSysOrganization organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == item.DepartmentID).FirstOrDefault();
                                    if (null != organization)
                                    {
                                        MaxSortNum = organization.MaxSortNum;
                                    }
                                }
                                protocol.BasketUint.UintType = UintType.Number;
                                protocol.BasketUint.BoxMaxNum = MaxSortNum;
                            }

                            SerialAgrMian.Instance.AddSendQueue(protocol);
                            string Content = ConvertUtil.ByteToHexStr(protocol.ContentByte);
                            OwnerLog.Instance.SortLog.Info(string.Format("篮子{0}设置最大数:{1} ", protocol.Positon, protocol.BasketUint.BoxMaxNum));
                        }
                    }
                    item.UnitTime = System.DateTime.Now;
                }
             
            }
        }
        /// <summary>
        /// 分拣，返回信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnSortingEventArgs(object sender, ReceiveProtocol args)
        {
            //获取条码
            SsSortPrescription pre = SysMemory.Instance.DcitonaryIndex[args.ReceiveSorting.BagNo];
            if (pre == null)
            {
                return;
            }
            if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_STATUS_OK)
            {
                //获取分拣的位置药盒
                SsDrawer ssDrawer = SysMemory.Instance.ListDrawer.FirstOrDefault(p => p.Positon == args.Positon && p.BasketId == args.ReceiveSorting.BasketNo.ToString());
                if (ssDrawer.DepartmentID == "0")
                    return;
                //获取篮子科室信息
                SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[args.ReceiveSorting.BasketNo.ToString()];
                ssDrawer.TotalQty = ssBasketDepart.TotalQty;
                //该值为下位机保存的当前数量
                ssDrawer.BasketCurrentQty++;// = args.ReceiveSorting.Qty;
               
                //体积
               // ssDrawer.BasketCurrentCubage += SysMemory.Instance.SizeCubage[pre.SPEC];
                ssDrawer.CurrentQty++;
                ssBasketDepart.CurrentQty++;
                //当前分拣总数
                CurrentIndexCount++;
                //分拣完成
                pre.StatusMessage = (int)StatusMessage.SortOK;

                if (args.ReceiveSorting.BasketNo != ConfigUtil.Instance.ExpBasketNo)
                {
                    //更新数据库状态
                    prescriptionBusiness.UpdateSsSortPrescription(pre.LabelBarCode, "5"); //5表示分拣成功
                }
                SsSortPrescription itemP= CurrentALLQueueList.Where(x => x.PrescriptionID == pre.PrescriptionID).FirstOrDefault();
                if (null != itemP)
                    itemP.PrescriptionStatus = "5";
                lock (locker)
                {
                    List<SsSortPrescription> lstP = CurrentList.Where(x => x.LabelBarCode == pre.LabelBarCode).ToList();
                    foreach (var v in lstP)
                    {
                        //分拣完成
                        if (CurrentList.Contains(v))
                            CurrentList.Remove(v);
                    }
                 
                }
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    //更新内层
                  //  SysMemory.Instance.UpdateSsDrawerControl(ssDrawer);
                    SysMemory.Instance.UpdateSsDrawerControlRef(ssDrawer, false);
                    this.lab_Cur.Content = CurrentIndexCount;
                });
                //现在需要做亮灯(框子已满或者科室已经分捡完毕)需求，有的科室显示的多个篮，所以需要汇总总数
                //查询该科室是否绑定多个框；
                IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == ssDrawer.DepartmentID);

                //SelectStatus = SelectStatus.SecondSelect;
                // SsDrawer tempDrawerBoxs = new SsDrawer();

                SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                {
                    CurrentQty = x.Sum(s => s.CurrentQty),
                    BasketCurrentQty = x.Sum(s => s.BasketCurrentQty)
                }).FirstOrDefault();
                //因为改成了，绑定同一个科室的框，已分拣数为合并后的
                //SsDrawer tempDrawerBoxs = iemnumerables.FirstOrDefault();
                string machineNo = ConfigUtil.Instance.MachineNo.Right(1);
                string flag = ssDrawer.ArundFlag == "1" ? "上" : "下";
                string drawerNo = ssDrawer.Positon + flag;
                //如果数量大于或等于所有的数量则需要亮灯服务 目的是将所有的框子都亮灯 分拣完成
                // if (tempDrawerBoxs.CurrentQty >= ssDrawer.NeedTotalQty && tempDrawerBoxs.CurrentQty > 0 && tempDrawerBoxs.BasketCurrentQty > 0)
                OwnerLog.Instance.SortLog.Info("分拣完成返回科室：" + ssBasketDepart.OrganizationName + "；已贴数：" + tempDrawerBoxs.CurrentQty.ToString() + ";需要分拣数：" + ssDrawer.NeedTotalQty.ToString());
                if (tempDrawerBoxs.CurrentQty >= ssDrawer.NeedTotalQty && tempDrawerBoxs.CurrentQty > 0 && tempDrawerBoxs.BasketCurrentQty > 0)
                {
                    //异常框只闪烁，不播报
                    if (args.ReceiveSorting.BasketNo != ConfigUtil.Instance.ExpBasketNo)
                        MainToolUtil.VoiceMessage(ssDrawer.Positon + "号 "+ flag + " 分拣已完成.");
                    foreach (SsDrawer item in iemnumerables)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                //亮灯服务，绿色的灯，表示已经分拣完成
                                SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Chartreuse);
                            });
                            SendProtocol protocol = new SendProtocol();
                            protocol.InstructionType = InstructionType.BoxComplete;
                            protocol.Positon = item.Positon;
                            protocol.CurrentQty = item.CurrentQty;
                            if (item.ArundFlag == "1")
                                protocol.LightType = LightType.Left;
                            else
                                protocol.LightType = LightType.Right;
                            string Content = ConvertUtil.ByteToHexStr(protocol.ContentByte);
                            string InstructionTypeStr = protocol.InstructionType.GetEnumDescription();
                            string Positon = protocol.Positon;
                            OwnerLog.Instance.SortLog.Info(string.Format("科室:{0} 位置:{1} ", item.DepartmentName, Positon));
                            OwnerLog.Instance.SortLog.Info(string.Format("发送:{0} 类型:{1} ", Content, InstructionTypeStr));
                            Thread.Sleep(100);
                            SerialAgrMian.Instance.AddSendQueue(protocol);//发送分拣完成
                        });
                    }
                }
                //权重方式 体积
                if (ConfigUtil.Instance.IsAdaptiveScheduling)
                {
                    //如果框子已经满了按照体积计算
                    //if (ssDrawer.BasketCurrentCubage >= SysMemory.Instance.BasketBoxCubage)
                    //{
                    //    //MainToolUtil.VoiceMessage(ssDrawer.BasketId + " 号篮子体积已经满，请清空.");
                    //    Task.Factory.StartNew(() => {

                    //        Thread.Sleep(4000);
                    //        MainToolUtil.VoiceMessage(ssDrawer.Positon+"号"+ flag + "药筐已满");
                    //    });
                    //    this.Dispatcher.BeginInvoke((Action)delegate
                    //    {
                    //        //亮灯服务，框子已经满了则亮红色灯Red
                    //        SysMemory.Instance.UpSsDrawerControlColor(ssDrawer, Colors.Red);
                    //    });
                    //}
                }
                else
                {
                    int MaxSortNum = 0;
                    if (pre.DepartmentID == "ExceptionDepartmentId")
                        MaxSortNum = 35;
                    else
                    {
                        MSysOrganization organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == pre.DepartmentID).FirstOrDefault();
                        if (null != organization)
                        {
                            MaxSortNum = organization.MaxSortNum;
                        }
                    }
                    //如果框子已经满了则亮红色灯Red
                    if (ssDrawer.BasketCurrentQty >= MaxSortNum)
                    {
                        //MainToolUtil.VoiceMessage(ssDrawer.BasketId + " 号篮子数量已经满，请清空."); 
                        MainToolUtil.VoiceMessage(ssDrawer.Positon + "号" + flag + "药筐已满");
                        this.Dispatcher.BeginInvoke((Action)delegate
                        {
                            //亮灯服务，框子已经满了则亮红色灯Red
                            SysMemory.Instance.UpSsDrawerControlColor(ssDrawer, Colors.Red);
                        });
                    }
                }
                string msg = string.Format("分拣完成:{0} 篮号{1} 袋号：{2}  ", drawerNo, args.ReceiveSorting.BasketNo, pre.LabelBarCode);
                PrintMessage(msg);
            }
            //分拣信息已经处理
            else if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_STATUS_SORTINGPROCESS)
            {

                pre.StatusMessage = (int)StatusMessage.Processing;

                string msg = string.Format("正在处理:{0} 篮号{1} 袋号：{2}  ", args.Positon, args.ReceiveSorting.BasketNo, pre.LabelBarCode);
                PrintMessage(msg);
            }
            //分拣失败
            else if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_ALARM_SORTINGFAIL)
            {
                pre.StatusMessage = (int)StatusMessage.Failure;
                string msg = string.Format("分拣失败:{0} 篮号{1} 袋号：{2}  ", args.Positon, args.ReceiveSorting.BasketNo, pre.LabelBarCode);
                PrintMessage(msg);
            }
            //单元已屏蔽
            else if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_STATUS_SHIELD)
            {
                pre.StatusMessage = (int)StatusMessage.Status_Shield;
                string err = string.Format("位置：{0} 篮号{1} 错误：{2}", args.Positon, args.ReceiveSorting.BasketNo, args.ReceiveSorting.DrawerStatus.GetEnumDescription());
                PrintError(err);

            }
            //0x85 或者 0x80  f分拣超时和分拣堵料，需要发送清除指令单元复位命令
            else if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_ALARM_MOTORRUNOT || args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_ALARM_PUTTY)
            {
                SendProtocol protocol = new SendProtocol();
                protocol.InstructionType = InstructionType.ResetPositon;
                protocol.Positon = args.Positon;
                SerialAgrMian.Instance.AddSendQueue(protocol);
                string err = string.Format("位置：{0} 篮号{1} 错误：{2}", args.Positon, args.ReceiveSorting.BasketNo, args.ReceiveSorting.DrawerStatus.GetEnumDescription());
                if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_ALARM_PUTTY)
                {
                    err = string.Format("位置{0}{1}", args.Positon, "异常掉落!");
                    //写入异常记录
                    prescriptionBusiness.InsertExpPrescription(err + "(" + System.DateTime.Now.ToString("yyyyMMddhhMMss") + ")");
                    PrintError1(err);
                }
                else
                    PrintError(err);
            }
            else if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_ALARM_BAGLEN_ERR)
            {
                string msg = string.Format("位置{0}{1}", args.Positon, "溶媒间隔太短!");
                PrintError1(msg);


            }
            else if (args.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_ALARM_NODETEBAG) //扫描超时
            {
                string err = string.Format("位置：{0} 篮号{1} 条码：{2} 错误：{3}", args.Positon, args.ReceiveSorting.BasketNo, pre.LabelBarCode, args.ReceiveSorting.DrawerStatus.GetEnumDescription());
                PrintError(err);
            }
            else
            {
                string err = string.Format("位置：{0} 篮号{1} 错误：{2}", args.Positon, args.ReceiveSorting.BasketNo, args.ReceiveSorting.DrawerStatus.GetEnumDescription());
                PrintError(err);
            }
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                //刷新
                this.dgvPre.Items.Refresh();
            });
        }

        /// <summary>
        /// 数据回传
        /// 由于每个医院的回传方式不一样，所以需要根据不同的医院确定回传数据
        /// </summary>
        /// <param name="pre"></param>
        /// <param name="pre"></param>
        //public void CheckPrescription(SsSortPrescription pre)
        //{
        //    int errno = 1;
        //    string errmsg;
        //    string Result;
        //    switch (ClinetAttribute)
        //    {
        //        //郑州大学第一附属医院
        //        case ClinetAttribute.ZhengzhouDiFrist:
        //            string pUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            string pPreId = pre.HisPrescriptionID;
        //            int pPreStatus = 5;
        //            //回传数据
        //            sCheckPrescriptionBusiness.CheckPre(pPreId, pUserId, pPreStatus, out errno, out errmsg);
        //            PrintMessage(string.Format("回传参数：a-{0} b-{1} c-{2} ", pPreId, pUserId, pPreStatus));
        //            if (errno == 1)
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //            }
        //            else
        //            {
        //                string log = string.Format("<<PIVAS：{0} {1} {2}", pre.LabelBarCode, errno, errmsg);
        //                PrintMessage(log);
        //                OwnerLog.Instance.MainLog.Info(log);
        //            }
        //            break;
        //        //昆明儿童医院
        //        case ClinetAttribute.KunMinErtong:

        //            string UserGH = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            string RQ = pre.RefreshTime;//Convert.ToDateTime(pre.FinishTime).ToString("yyyy-mm-dd");//pre.FinishTime;
        //            string CurKeShiBH = pre.DepartmentID;
        //            string CurPiCiS = pre.ScheduleID;
        //            string HisBarCode = pre.LabelBarCode;
        //            PrintMessage(string.Format("U:{0} R:{1}KS:{2} PS:{3}BC:{4}", UserGH, RQ, CurKeShiBH, CurPiCiS, HisBarCode));
        //            Result = sCheckPrescriptionBusiness.CheckPre(UserGH, RQ, CurKeShiBH, CurPiCiS, HisBarCode);
        //            string plog = string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Result);
        //            PrintMessage(plog);
        //            break;
        //        //深圳儿童医院回传数据
        //        case ClinetAttribute.ShenzhenErtong:
        //            string bar = pre.LabelBarCode;
        //            string preId = pre.PrescriptionID;
        //            PrintMessage(string.Format("PreId:{0} Barcode:{1}", preId, bar));
        //            Result = sCheckPrescriptionBusiness.ProUpdatedybz(preId);
        //            PrintMessage(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Result));
        //            break;
        //        //孝感中心医院
        //        case ClinetAttribute.XiaoganCenter:
        //            string useTime = DateTime.Parse(pre.FinishTime).ToString("yyyy-MM-dd");
        //            string loginId = OwnerUser.Instance.CurrentLoginUser.EmployeeID.Remove(0, 1);
        //            string Msg;
        //            //回传数据
        //            sCheckPrescriptionBusiness.CheckPre(pre.ScheduleID, pre.DepartmentID, useTime, pre.LabelBarCode, loginId, out Result, out Msg);

        //            if (Result.Equals("1"))
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //                OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //            }
        //            else
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
        //                OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //            }

        //            break;

        //        //阳江医院
        //        case ClinetAttribute.YangjiangYY:
        //            //回传数据
        //            loginId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            sCheckPrescriptionBusiness.CheckPre(pre.PrescriptionID, loginId, out Result, out Msg);
        //            if (Result.Equals("1"))
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //                OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //            }
        //            else
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
        //                OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //            }
        //            break;

        //        //厦门弘爱医院
        //        case ClinetAttribute.XiamenHongAI:
        //            BackParameter parameter = new BackParameter();
        //            parameter.CallSource = "HaiChuan_2018";
        //            parameter.List = new List<BackParameterConnet>();
        //            BackParameterConnet infoList = new BackParameterConnet();
        //            infoList.PrescriptionID = pre.PrescriptionID;
        //            infoList.PresMainID = pre.LabelBarCode;
        //            infoList.EmployeeID = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            infoList.Status = "0";
        //            infoList.Scheduleshort = pre.ScheduleID;
        //            infoList.MachineType = "5";//  5=分拣机9=贴标机 
        //            infoList.Extended1 = "";
        //            infoList.Extended2 = "";
        //            infoList.Extended3 = "";
        //            parameter.List.Add(infoList);
        //            string jsonParam = JSON.ToJSON(parameter);
        //            // string  retParameter =webservice.UpdateMachineStatus(jsonParam) 同步，可能会受制于WebService请求导致分拣计数
        //            // 也可以考虑用队列方式异步处理，但是没必，直接用UpdateMachineStatusAsync函数即可
        //            webservice.UpdateMachineStatusAsync(jsonParam, pre.LabelBarCode);
        //            break;

        //        //顺德
        //        case ClinetAttribute.ShunDe:
        //            string Result2;
        //            string BarCode = pre.LabelBarCode;
        //            string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            sCheckPrescriptionBusiness.CheckPreSD(BarCode, PrintUserId, out Result2, out Msg);
        //            if (Result2.Equals("1"))
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //                OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
        //            }
        //            else
        //            {
        //                PrintMessage(string.Format("<<PIVAS：{0} 失败 {1}", pre.LabelBarCode, Result2));
        //                OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
        //            }
        //            break;
        //        //许昌市立医院
        //        case ClinetAttribute.XuChangHospital:
        //            XuChangCallBack(pre);
        //            break;

        //    }
        //}
        //许昌市立医院回传
        //void XuChangCallBack(SsSortPrescription pre)
        //{
        //    try
        //    {
        //        if (pre.PrescriptionID != null)
        //        {
        //            string callBackUrl = "http://128.128.128.37:8001/api/pivas/PivasService?MethodName=HaiChuan.DispatchOrder&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"2179af9b5088cfdf7259951774f3746e\",\"BarCode\": \"LabelBarCode\",\"OrderID\":\"PrescriptionID\",\"CabNo\":\"2\",\"CabLine\":\"AAA\",\"StartTime\":\"StartDateTime\",\"EndTime\":\"EndDateTime\"}";
        //            //回传url
        //            string url = callBackUrl.Replace("LabelBarCode", pre.LabelBarCode).Replace("EmployeeID", OwnerUser.Instance.CurrentLoginUser.EmployeeID).Replace("PrescriptionID", pre.PrescriptionID).Replace("StartDateTime", DateTime.Now.ToString("yyyy-MM-dd")).Replace("EndDateTime", DateTime.Now.ToString());
        //            string strReturn = DbHelperWebServer.GetJsonResult(url);
        //            //成功就返回一个“OK”
        //            if (!strReturn.Contains("成功"))
        //            {
        //                string message = string.Format("调用回传接口错误，返回值{0}；条码号是：{1}", strReturn, pre.LabelBarCode);
        //                PrintError(message);
        //                ServerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
        //            }
        //            else
        //            {
        //                string message = string.Format("条码号为：{0}，回传成功。", strReturn, pre.LabelBarCode);
        //                PrintMessage(message);
        //            }
        //        }
        //        else
        //        {
        //            string message = string.Format("{0} 不在分拣队，不回传。", pre.LabelBarCode);
        //            PrintError(message);
        //            ServerLog.Instance.MainLog.Info(message);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string message = Util.ReturnExceptInfo(ex);
        //        ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
        //    }
        //}

        /// <summary>
        /// 异步
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void webservice_UpdateMachineStatusCompleted(object sender, XiamenWeb.UpdateMachineStatusCompletedEventArgs e)
        {
            try
            {
                // {"IsSuccess":true,"Code":null,"Msg":"成功" }
                ResultParameter result = JSON.ToObject<ResultParameter>(e.Result);
                if (result != null)
                {
                    //条码，通过异步函数传入UserState
                    string LabelBarCode = e.UserState.ToString();

                    if (result.IsSuccess.Equals("true"))
                    {
                        PrintMessage(string.Format("<<PIVAS：{0} OK", LabelBarCode));
                        OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", LabelBarCode));
                    }
                    else
                    {
                        PrintMessage(string.Format("<<PIVAS：{0} {1}", LabelBarCode, result.Msg));
                        OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", LabelBarCode, result.Msg));
                    }
                }
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Info("webservice_UpdateMachineStatusCompleted");
            }
        }


        /// <summary>
        /// （主动上报）设置药箱返回信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnSetBoxNoEventArgs(object sender, ReceiveProtocol args)
        {
          
           
            string msg = string.Format("放入篮子号:{0} 上[{1}] 下[{2}]", args.Positon, args.ReceiveSetBasketNo.LeftBasketNo, args.ReceiveSetBasketNo.RigthBasketNo);
            OwnerLog.Instance.SortLog.Info(msg);
            PrintMessage(msg);
            //一个位置两个框子
            IEnumerable<SsDrawer> LeftRigths = SysMemory.Instance.ListDrawer.Where(p => p.Positon == args.Positon);
            foreach (SsDrawer item in LeftRigths)
            {
                if (item.ArundFlag == "1")
                {
                    item.BasketId = args.ReceiveSetBasketNo.LeftBasketNo.ToString();
                }
                else
                {
                    item.BasketId = args.ReceiveSetBasketNo.RigthBasketNo.ToString();
                }

                if (SysMemory.Instance.DicBaseketDepartment.ContainsKey(item.BasketId))
                {
                    item.DepartmentName = SysMemory.Instance.DicBaseketDepartment[item.BasketId].OrganizationName;
                    item.DepartmentID = SysMemory.Instance.DicBaseketDepartment[item.BasketId].DepartmentID;
                    //必须赋值，否则换地方了，数量会清零
                    SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[item.BasketId];
                    item.TotalQty = ssBasketDepart.TotalQty;
                    item.CurrentQty = ssBasketDepart.CurrentQty;
                    item.BasketCurrentQty = 0; //重新放置篮子时候，一定为0
                   // item.BasketCurrentCubage = 0;

                   

                }
                else //好像永远都不会进来
                {
                    item.DepartmentName = "";
                    item.DepartmentID = "0";
                    item.TotalQty = 0;
                    item.CurrentQty = 0;
                    item.BasketCurrentQty = 0;
                   // item.BasketCurrentCubage = 0;
                }
                //if (item.OrderNo <= 24)
                //{
                //    int result = item.OrderNo % 2;
                //    if (result == 0)
                //        SmallScreen2.Instance.SendDeptName(item.DepartmentName, item.OrderNo);
                //    else
                //        SmallScreen1.Instance.SendDeptName(item.DepartmentName, item.OrderNo);
                //}
                //else
                //{
                //    int result = item.OrderNo % 2;
                //    if (result == 0)
                //        SmallScreen4.Instance.SendDeptName(item.DepartmentName, item.OrderNo);
                //    else
                //        SmallScreen3.Instance.SendDeptName(item.DepartmentName, item.OrderNo);
                //}
                SysMemory.Instance.UpdateSsDrawerControl(item);
                SysMemory.Instance.UpdateSsDrawerControlRef(item, false);
               
               
            }
        }
        /// <summary>
        /// 复位信息，返回
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnResetPositonEventArgs(object sender, ReceiveProtocol args)
        {
        }
        public void OnConveyorBeltStartSotpEventArgs(object sender, ReceiveProtocol args)
        {
            if (args.DrawerStatus == DrawerStatus.MSG_STATUS_OK)
            {
                string msg = string.Format("设备状态:{0}", args.StartStop.GetEnumDescription());
                //说明现在已经开始转了，现在需要将
                if (args.StartStop == StartStop.Start)
                {
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        btnStart.IsEnabled = false;
                        btnStop.IsEnabled = true;
                    });
                }
                //说明发送的关闭指令执行，或者中途设备停止了
                else if (args.StartStop == StartStop.Stop)
                {
                    IsThread = false;
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        btnStart.IsEnabled = true;
                        btnSelectPre.IsEnabled = true;
                        btnGetUint.IsEnabled = true;
                        //SelectStatus = SelectStatus.ThreeSelect;
                        //btnSelectPre_Click(null, null);
                    });
                }
                SysMemory.Instance.RSetIndex();
                PrintMessage(msg);
            }
            else
            {
                PrintError(args.DrawerStatus.GetEnumDescription());
            }
        }
        /// <summary>
        /// 设备故障信息，返回
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void OnDeviceErrorEventArgs(object sender, ReceiveProtocol args)
        {
            //溶媒间隔太短  几号框异常掉落
            string msg = string.Format("位置{0} ,{1}", args.Positon, args.DrawerStatus.GetEnumDescription());
            if (args.DrawerStatus.GetEnumDescription().Contains("药袋长度异常"))
            {
                msg = string.Format("位置{0}{1}", args.Positon, "溶媒间隔太短!");
                PrintError1(msg);
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    MsgFrom frm = new MsgFrom();
                    frm.msg = msg;
                    frm.times = "5";
                    frm.Show();
                }));
            }
            else if (args.DrawerStatus.GetEnumDescription().Contains("堵料"))
            {
                msg = string.Format("位置{0}{1}", args.Positon, "异常掉落!");
                //写入异常记录
                prescriptionBusiness.InsertExpPrescription(msg + "(" + System.DateTime.Now.ToString("yyyyMMddhhMMss") + ")");
                SsSortPrescription pre = new SsSortPrescription();
                PrintError1(msg);
            }
            else
                PrintError(msg);

        }
        public void PrintMessage(string msg)
        {
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                string message = string.Format("{0}:{1}", DateTime.Now.ToString(), msg);
                int count = 100;
                int length = message.Length / count;
                int width = message.Length % count;
                Label tx;
                for (int i = 0; i < length; i++)
                {
                    tx = new Label();
                    tx.Margin = new Thickness(0);
                    tx.Padding = new Thickness(0);
                    tx.FontSize = 20;
                    tx.Foreground = System.Windows.Media.Brushes.LawnGreen;
                    tx.Content = message.Substring(i * count, count);
                    this.labMessage.Items.Insert(0, tx);
                }
                tx = new Label();
                tx.Margin = new Thickness(0);
                tx.Padding = new Thickness(0);
                tx.FontSize = 20;
                tx.Foreground = System.Windows.Media.Brushes.LawnGreen;
                tx.Content = message.Substring(length * count, width);
                this.labMessage.Items.Insert(0, tx);
                //如果消息大于12条，则删除最后一条
                if (labMessage.Items.Count > 12)
                {
                    labMessage.Items.RemoveAt(12);
                }
            });
        }
        public void PrintError(string err)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    string message = string.Format("{0}:{1}", DateTime.Now.ToString(), err);
                    OwnerLog.Instance.ErrorLog.Info(message);
                    //每行字节数
                    int lineChar = 58;
                    //分为几行
                    int count = message.Length / lineChar;
                    //剩下的char
                    int leaveChar = message.Length % lineChar;
                    Label tx;
                    for (int i = 0; i < count; i++)
                    {
                        tx = new Label();
                        tx.Margin = new Thickness(0);
                        tx.Padding = new Thickness(0);
                        tx.FontSize = 20;
                        tx.Foreground = System.Windows.Media.Brushes.Red;
                        tx.Content = message.Substring(i * lineChar, lineChar);
                        this.labError.Items.Insert(0, tx);
                    }
                    tx = new Label();
                    tx.Margin = new Thickness(0);
                    tx.Padding = new Thickness(0);
                    tx.FontSize = 20;
                    tx.Foreground = System.Windows.Media.Brushes.Red;
                    tx.Content = message.Substring(leaveChar * count, leaveChar);
                    this.labError.Items.Insert(0, tx);
                    //如果消息大于12条，则删除最后一条
                    if (labError.Items.Count > 12)
                    {
                        labError.Items.RemoveAt(12);
                    }
                }
                catch (Exception ex)
                {

                }
            }));
        }
        DateTime oldTime = DateTime.Now;
        public void PrintError1(string err)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    string message = string.Format("{0}:{1}", DateTime.Now.ToString(), err);
                    OwnerLog.Instance.ErrorLog.Info(message);
                    TimeSpan timeDiff = DateTime.Now - oldTime;
                    if (timeDiff.TotalSeconds > 2)
                    {

                        oldTime = DateTime.Now;
                        if (err.Contains("溶媒间隔太短"))
                        {
                            MainToolUtil.VoiceMessage("溶媒间隔太短");
                            PrintError(err);
                        }
                        else
                        {
                            OwnerLog.Instance.ErrorLog.Info(message);

                            //每行字节数
                            int lineChar = 58;
                            //分为几行
                            int count = message.Length / lineChar;
                            //剩下的char
                            int leaveChar = message.Length % lineChar;
                            Label tx;
                            for (int i = 0; i < count; i++)
                            {
                                tx = new Label();
                                tx.Margin = new Thickness(0);
                                tx.Padding = new Thickness(0);
                                tx.FontSize = 20;
                                tx.Foreground = System.Windows.Media.Brushes.Red;
                                tx.Content = message.Substring(i * lineChar, lineChar);
                                this.labError1.Items.Insert(0, tx);
                            }
                            tx = new Label();
                            tx.Margin = new Thickness(0);
                            tx.Padding = new Thickness(0);
                            tx.FontSize = 20;
                            tx.Foreground = System.Windows.Media.Brushes.Red;
                            tx.Content = message.Substring(leaveChar * count, leaveChar);
                            this.labError1.Items.Insert(0, tx);


                            MainToolUtil.VoiceMessage(err);
                            //如果消息大于12条，则删除最后一条
                            if (labError1.Items.Count > 3)
                            {
                                labError1.Items.RemoveAt(3);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {

                }
            }));
        }
        /// <summary>
        /// 错误信息只显示30秒队列
        /// </summary>
        public List<Label> RemoveAtPrintErrors = new List<Label>();
        private void OnRespondTimedEvent(Object source, ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                int second = 1000 * 30;
                List<Label> laexs = RemoveAtPrintErrors.Where(p => (e.SignalTime - Convert.ToDateTime(p.Tag)).TotalMilliseconds > second).ToList();
                foreach (var item in laexs)
                {
                    labError.Items.Remove(item);
                }
                RemoveAtPrintErrors.RemoveAll(p => (e.SignalTime - Convert.ToDateTime(p.Tag)).TotalMilliseconds > second);
            });
            //List<CommandRecord> record = RemoveAtPrintErrors.Values.Where(p => (e.SignalTime - p.CurrentTime).TotalMilliseconds > 2000).ToList();
        }

        /// <summary>
        /// 过滤条码信息
        /// </summary>
        /// <returns></returns>
        public string FilterBarCode(string barCode)
        {
            //return barCode.Replace("\r", "");
            return barCode.Replace("\r", "").Replace("[", "").Replace("]", "").Replace("<p>", "").Replace("</p>", "").Replace("\n","");
        }

        /// <summary>
        /// 深圳儿童医院独有的功能
        /// </summary>
        public void OnReviceWebService()
        {
            while (true)
            {
                try
                {
                    string barcode = SysMemory.Instance.QueueBarCode.Count > 0 ? SysMemory.Instance.QueueBarCode.Dequeue().ToString() : "";
                    if (barcode != "")
                    {
                        SsSortPrescription pre = CurrentALLQueueList.FirstOrDefault(p => p.LabelBarCode == barcode);

                        if (pre != null)
                        {
                            //篮子号不能为0
                            IEnumerable<SsDrawer> temps = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == pre.DepartmentID && p.BasketId != "0");

                            if (temps == null || temps.Count() > 0)
                            {
                                SsDrawer ssDrawer = temps.First();
                                //获取篮子科室信息
                                SsBasketDepart ssBasketDepart = SysMemory.Instance.DicBaseketDepartment[ssDrawer.BasketId];
                                ssDrawer.CurrentQty++;
                                ssBasketDepart.CurrentQty++;
                                //当前分拣总数
                                CurrentIndexCount++;

                                this.Dispatcher.BeginInvoke((Action)delegate
                                {
                                    //更新数据库状态
                                    prescriptionBusiness.UpdateSsSortPrescription(pre.LabelBarCode, "5"); //5表示分拣成功
                                    //更新内层
                                    SysMemory.Instance.UpdateSsDrawerControl(ssDrawer);
                                    //分拣完成
                                    pre.StatusMessage = (int)StatusMessage.SortOK;
                                    lock (locker)
                                    {
                                       
                                        if (CurrentList.Contains(pre))
                                            CurrentList.Remove(pre);
                                    }
                                    this.lab_Cur.Content = CurrentIndexCount;

                                });
                                IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == ssDrawer.DepartmentID);
                                SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                                {
                                    CurrentQty = x.Sum(s => s.CurrentQty)

                                }).FirstOrDefault();

                                //如果数量大于或等于所有的数量则需要亮灯服务 目的是将所有的框子都亮灯
                                if (tempDrawerBoxs.CurrentQty >= ssDrawer.NeedTotalQty)
                                {
                                    foreach (SsDrawer item in iemnumerables)
                                    {
                                        this.Dispatcher.BeginInvoke((Action)delegate
                                        {
                                            //亮灯服务，绿色的灯，表示已经分拣完成
                                            SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Chartreuse);
                                        });
                                    }
                                }

                                string msgpr = string.Format("WebService:{0}  ", pre.LabelBarCode);
                                PrintMessage(msgpr);
                            }
                            else
                            {
                                //说明框子没有放回去，此种情况如何处理？
                                PrintShowTip(barcode, pre.DepartmentName, "Web 无可用科室或者无可用框子");
                            }
                        }
                        else
                        {
                            string msg = string.Format("WebService:{0} 不在分拣队列  ", barcode);
                            PrintError(msg);
                            //因为是他们传入的数据，我们这边如果不在分拣队列也把数据库修改了
                            //更新数据库状态
                            prescriptionBusiness.UpdateSsSortPrescription(barcode, "5"); //5表示分拣成功
                        }
                    }
                }
                catch (Exception ex)
                {
                    OwnerLog.Instance.MainLog.Info(ex.Message + ex.Source + ex.StackTrace);
                }

                Thread.Sleep(2000);

            }


        }
     
        public void PrintShowTip(string barCode, string dept, string msg)
        {
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                FlyoutTip.Header = "扫码【" + barCode + "】确认信息";
                FlyoutTip.IsOpen = true;
                txtTipBar.Text = "科室：" + dept;
                txtTipInfo.Foreground = System.Windows.Media.Brushes.GreenYellow;
                txtTipInfo.Text = "消息：" + msg;

            });
        }
        /// <summary>
        /// 秒表，计时
        /// </summary>
        public Stopwatch stopwatch = new Stopwatch();
        /// <summary>
        /// 定时器
        /// </summary>
        public void Tick(object sender, EventArgs e)
        {
            if (stopwatch.Elapsed.Seconds > 5)
            {
                FlyoutTip.IsOpen = false;
            }
        }
        //厦门回传对象
        public class BackParameter
        {
            //访问权限秘钥
            public string CallSource { get; set; }
            //传输对象
            public List<BackParameterConnet> List { get; set; }
        }
        //厦门回传对象明细
        public class BackParameterConnet
        {
            //HIS处方ID
            public string PrescriptionID { get; set; }
            //静配唯一标识
            public string PresMainID { get; set; }
            //员工ID
            public string EmployeeID { get; set; }
            //状态
            public string Status { get; set; }
            //批次
            public string Scheduleshort { get; set; }

            /// <summary>
            /// //设备类型	5=分拣机9=贴标机 
            /// </summary>
            public string MachineType { get; set; }
            public string Extended1 { get; set; }
            public string Extended2 { get; set; }
            public string Extended3 { get; set; }
        }

        /// <summary>
        /// 厦门回传WebService返回的结果参数
        /// </summary>
        public class ResultParameter
        {
            /// <summary>
            /// true 或者 false
            /// </summary>
            public bool IsSuccess { set; get; }
            /// <summary>
            /// 代码
            /// </summary>
            public int Code { set; get; }
            /// <summary>
            /// 错误消息
            /// </summary>
            public string Msg { set; get; }
        }

    }
}
