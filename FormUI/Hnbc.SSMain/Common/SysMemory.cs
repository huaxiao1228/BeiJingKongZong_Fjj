using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.SS;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.SS;
using Hnbc.Tools.Analy;
using Libarcsoft;
//using Libarcsoft;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Hnbc.SSMain.Common
{
    public class SysMemory
    {
        private static SysMemory instance;
        /// <summary>
        /// 单例
        /// </summary>
        public static SysMemory Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SysMemory();
                }
                return instance;
            }
        }
        private SsDrawerBusiness dgDrawerBusiness = new SsDrawerBusiness();
        public Priority Pr = null;
        private MSysUserFramBusiness mSysUserFramBusiness = new MSysUserFramBusiness();
        public List<MSysOrganization> Orglist = new List<MSysOrganization>();
        public void GetSysMemory()
        {
            ListDrawer = dgDrawerBusiness.GetDrawerByMachineId(OwnerUser.Instance.CurrentMachine.MachineID, (int)ConfigUtil.Instance.TypeSs);
            foreach(var v in ListDrawer)
            {
                v.UnitTime = System.DateTime.Now;
                v.isSend = false;
                v.isSound = false;
            }
            DicBaseketDepartment = dgDrawerBusiness.GetBasketDepartmentDictionary(OwnerUser.Instance.CurrentMachine.MachineID);
            //获取字典
            CategoryDictionary = mSysUserFramBusiness.GetMSysDictionary();
            //药袋参数
            SizeLengthDicInit();
            //创建异常框子
            CreateExceptionDepartment();
            for (int i = 1; i < 255; i++)
            {
                //主要用于药袋号相同
                DcitonaryIndex.Add(i, null);
            }
            Orglist = mSysUserFramBusiness.GetALLSysOrganization();
           BasketBoxCubage = Convert.ToInt32((Convert.ToInt32(ConfigurationManager.AppSettings["VA"]) * Convert.ToInt32(ConfigurationManager.AppSettings["VB"]) * Convert.ToInt32(ConfigurationManager.AppSettings["VH"]) * double.Parse(ConfigurationManager.AppSettings["YZ"])).ToString());

        }
        /// <summary>
        /// 由于药袋号相同的概率比较高，需要上位机做对应关系，默认为255个大小
        /// </summary>
        public Dictionary<int, SsSortPrescription> DcitonaryIndex = new Dictionary<int, SsSortPrescription>();
        /// <summary>
        /// 系统参数
        /// </summary>
        public Dictionary<string, string> SysConfigDictioary = new Dictionary<string, string>();

        /// <summary>
        /// 字典
        /// </summary>
        public Dictionary<string, Dictionary<string, MSysDictionary>> CategoryDictionary = new Dictionary<string, Dictionary<string, MSysDictionary>>();

        /// <summary>
        /// 1、内存主要上架信息
        /// </summary>
        public List<SsDrawer> ListDrawer = new List<SsDrawer>();

       
        /// <summary>
        /// 篮子号与科室绑定号码
        /// Key：篮子号
        /// Value：科室名称
        /// </summary>
        public Dictionary<string, SsBasketDepart> DicBaseketDepartment = new Dictionary<string, SsBasketDepart>();
        /// <summary>
        /// 获取最新数据
        /// </summary>
        public void RefreshDicBaseketDepartment()
        {
            DicBaseketDepartment = dgDrawerBusiness.GetBasketDepartmentDictionary(OwnerUser.Instance.CurrentMachine.MachineID);
            CreateExceptionDepartment();
        }

        /// <summary>
        /// Key 规格 100,50 ，250 ，500 ML
        /// Value 长度
        /// /// 药袋大小对应关系
        /// 0、50ML 对应的药袋长度
        /// 1、100ML对应的药袋长度
        /// 2、250ML对应的药袋长度
        /// 3、500ML对应的药袋长度
        /// </summary>
        /// </summary>
        public Dictionary<int, int> SizeLengthDic = new Dictionary<int, int>();
        /// <summary>
        /// 长度变化值，可以根据医院自己定义
        /// </summary>
        public Dictionary<int, int> SizeLengthDicChange = new Dictionary<int, int>();
        /// <summary>
        /// 体积，计算的体积
        /// 动态计算
        /// </summary>
        public Dictionary<int, int> SizeCubage = new Dictionary<int, int>();

        /// <summary>
        /// 篮子体积
        /// 480*280*330
        /// 实际测得数据为
        /// </summary>
        public int BasketBoxCubage = 400 * 250 * 280;

        public void SizeLengthDicInit()
        {
            SizeLengthDic.Add(50, 0);
            SizeLengthDic.Add(100, 1);
            SizeLengthDic.Add(150, 1);
            SizeLengthDic.Add(250, 2);
            SizeLengthDic.Add(500, 3);
            SizeLengthDicChange.Add(50, ConfigUtil.Instance.SizeParameter50);
            SizeLengthDicChange.Add(100, ConfigUtil.Instance.SizeParameter100);
            SizeLengthDicChange.Add(150, ConfigUtil.Instance.SizeParameter150);
            SizeLengthDicChange.Add(250, ConfigUtil.Instance.SizeParameter250);
            SizeLengthDicChange.Add(500, ConfigUtil.Instance.SizeParameter500);

            SizeCubage.Add(50, ConfigUtil.Instance.SizeLength50 * ConfigUtil.Instance.SizeHeight50 * ConfigUtil.Instance.SizeWidth50);
            SizeCubage.Add(100, ConfigUtil.Instance.SizeLength100 * ConfigUtil.Instance.SizeHeight100 * ConfigUtil.Instance.SizeWidth100);
            SizeCubage.Add(150, ConfigUtil.Instance.SizeLength150 * ConfigUtil.Instance.SizeHeight150 * ConfigUtil.Instance.SizeWidth150);
            SizeCubage.Add(250, ConfigUtil.Instance.SizeLength250 * ConfigUtil.Instance.SizeHeight250 * ConfigUtil.Instance.SizeWidth250);
            SizeCubage.Add(500, ConfigUtil.Instance.SizeLength500 * ConfigUtil.Instance.SizeHeight500 * ConfigUtil.Instance.SizeWidth500);
        }

        /// <summary>
        /// 初始化创建异常框子
        /// </summary>
        public void CreateExceptionDepartment()
        {
            //修改分拣区设置异常的区域
            if (ConfigUtil.Instance.ExpBasketNo != 0 && DicBaseketDepartment.ContainsKey(ConfigUtil.Instance.ExpBasketNo.ToString()))
            {
                DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].DepartmentID = "ExceptionDepartmentId";
                DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].OrganizationName = "异常分拣区";
                DicBaseketDepartment[ConfigUtil.Instance.ExpBasketNo.ToString()].TotalQty = 100;
            }
        }
        /// <summary>
        /// 界面创建的位置信息模块内存
        /// </summary>
        public Dictionary<string, IDrawerControl> BasketBoxControlMenory = new Dictionary<string, IDrawerControl>();
        /// <summary>
        /// 更新内存
        /// </summary>
        /// <param name="drawer"></param>
        public void UpdateSsDrawerControl(SsDrawer drawer)
        {
            if (BasketBoxControlMenory.ContainsKey(drawer.PositonKey))
            {
                IDrawerControl drawerControl = BasketBoxControlMenory[drawer.PositonKey];
                drawerControl.SetData(drawer);
                IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == drawer.DepartmentID);
                SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                {
                    CurrentAllQty = x.First().CurrentAllQty,
                    CurrentQty = x.Sum(s => s.CurrentQty),
                    BasketCurrentQty = x.Sum(s => s.BasketCurrentQty),
                    //SMCurrentQty = x.Sum(s => s.SMCurrentQty)
                }).FirstOrDefault();
            }
        }
        /// <summary>
        /// 更新内存
        /// </summary>
        /// <param name="drawer"></param>
        public void UpdateSsDrawerControlRef(SsDrawer drawer,bool isFlash)
        {
            if (BasketBoxControlMenory.ContainsKey(drawer.PositonKey))
            {
              
                IDrawerControl drawerControl = BasketBoxControlMenory[drawer.PositonKey];
                drawerControl.SetData(drawer);
                IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == drawer.DepartmentID);
                SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                {
                    CurrentAllQty = x.First().CurrentAllQty,
                    CurrentQty = x.Sum(s => s.CurrentQty),
                    BasketCurrentQty = x.Sum(s => s.BasketCurrentQty),
                    //SMCurrentQty = x.Sum(s => s.SMCurrentQty)
                }).FirstOrDefault();
                MSysOrganization organization = null;
                //权重方式 体积
                if (ConfigUtil.Instance.IsAdaptiveScheduling)
                {
                    //如果框子已经满了按照体积计算
                    if ((drawer.BasketCurrentCubage >= SysMemory.Instance.BasketBoxCubage) && drawer.isSend)
                    {
                        UpSsDrawerControlColor(drawer, Colors.Red);
                    }
                }
                else
                {
                    //organization = SysMemory.Instance.Orglist.Where(x => x.OrganizationID == drawer.DepartmentID).FirstOrDefault();
                    //if (null != organization)
                    //{
                        //如果框子已经满了则亮红色灯Red
                        if (drawer.BasketCurrentQty >= drawer.MaxSortNum && drawer.BasketCurrentQty >0)
                        {
                            UpSsDrawerControlColor(drawer, Colors.Red);
                        }
                    //}
                }
                OwnerLog.Instance.SortLog.Info("科室：" + drawer.DepartmentName + "DepartmentID:"+ drawer.DepartmentID + "CurrentQty：" + tempDrawerBoxs.CurrentQty + "；NeedTotalQty：" + drawer.NeedTotalQty.ToString() + ";drawer.BasketCurrentQty：" + drawer.BasketCurrentQty.ToString());
                if (string.IsNullOrEmpty(drawer.DepartmentName))
                {
                    if (drawer.OrderNo <= 24)
                    {
                        int result = drawer.OrderNo % 2;
                        if (result == 0)
                        {
                            SmallScreen2.Instance.SendSortQty("0", drawer.OrderNo);
                            SmallScreen2.Instance.SendFinishState("", drawer.OrderNo);
                            SmallScreen2.Instance.SendFinishPercent(1, 0, drawer.OrderNo);
                        }
                        else
                        {
                            SmallScreen1.Instance.SendSortQty("0", drawer.OrderNo);
                            SmallScreen1.Instance.SendFinishState("", drawer.OrderNo);
                            SmallScreen1.Instance.SendFinishPercent(1, 0, drawer.OrderNo);
                        }
                    }
                    else
                    {
                        int result = drawer.OrderNo % 2;
                        if (result == 0)
                        {
                            SmallScreen4.Instance.SendSortQty("0", drawer.OrderNo);
                            SmallScreen4.Instance.SendFinishState("", drawer.OrderNo);
                            SmallScreen4.Instance.SendFinishPercent(1, 0, drawer.OrderNo);
                        }
                        else
                        {
                            SmallScreen3.Instance.SendSortQty("0", drawer.OrderNo);
                            SmallScreen3.Instance.SendFinishState("", drawer.OrderNo);
                            SmallScreen3.Instance.SendFinishPercent(1, 0, drawer.OrderNo);
                        }
                    }
                }
                else
                {
                    //如果框子已经满了按照体积计算
                    if (ConfigUtil.Instance.IsAdaptiveScheduling)
                    {
                        if (drawer.OrderNo <= 24)
                        {
                            int result = drawer.OrderNo % 2;
                            if (result == 0)
                            {
                                SmallScreen2.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                //SmallScreen2.Instance.SendFinishState("未完成", drawer.OrderNo);
                                //double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                //int jd = (int)Math.Floor(db);
                                //SmallScreen2.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                            }
                            else
                            {
                                SmallScreen1.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                //SmallScreen1.Instance.SendFinishState("未完成", drawer.OrderNo);
                                //double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                //int jd = (int)Math.Floor(db);
                                //SmallScreen1.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                            }
                        }
                        else
                        {
                            int result = drawer.OrderNo % 2;
                            if (result == 0)
                            {
                                SmallScreen4.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                //double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                //int jd = (int)Math.Floor(db);
                                //SmallScreen4.Instance.SendFinishState("未完成", drawer.OrderNo);

                                //SmallScreen4.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                            }
                            else
                            {
                                SmallScreen3.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                //SmallScreen3.Instance.SendFinishState("未完成", drawer.OrderNo);
                                //double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                //int jd = (int)Math.Floor(db);
                                //SmallScreen3.Instance.SendFinishPercent(2, jd, drawer.OrderNo);

                            }
                        }
                        if (tempDrawerBoxs.CurrentQty > 0 && drawer.NeedTotalQty > 0 && tempDrawerBoxs.CurrentQty < drawer.NeedTotalQty )
                        {
                           
                            if(!drawer.isSend)
                            {
                                if (drawer.OrderNo <= 24)
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen2.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen2.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                    else
                                    {

                                        SmallScreen1.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen1.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                }
                                else
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen4.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        SmallScreen4.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen3.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen3.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                }
                            }
                            else
                            {

                                if (drawer.OrderNo <= 24)
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen2.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen2.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen1.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen1.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                }
                                else
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen4.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen4.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen3.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen3.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                }
                            }
                        }
                        else if (tempDrawerBoxs.CurrentQty == 0 && drawer.NeedTotalQty > 0)
                        {
                            if (drawer.OrderNo <= 24)
                            {
                                int result = drawer.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen2.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen2.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen2.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                                else
                                {
                                    SmallScreen1.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen1.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen1.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                            }
                            else
                            {
                                int result = drawer.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen4.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen4.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen4.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                                else
                                {
                                    SmallScreen3.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen3.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen3.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                            }
                        }
                        else if (tempDrawerBoxs.CurrentQty >= drawer.NeedTotalQty && drawer.NeedTotalQty > 0 && tempDrawerBoxs.CurrentQty > 0)
                        {
                            foreach (var item in iemnumerables)
                            {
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
                    }
                    else
                    {
                        if (tempDrawerBoxs.CurrentQty >= drawer.NeedTotalQty && drawer.NeedTotalQty > 0)
                        {
                            foreach (var item in iemnumerables)
                            {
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
                        else if (tempDrawerBoxs.CurrentQty > 0 && drawer.NeedTotalQty > 0 && tempDrawerBoxs.CurrentQty < drawer.NeedTotalQty)
                        {
                            //if (null == organization)
                            //    return;
                            //如果框子已经满了则亮红色灯Red
                            if (drawer.BasketCurrentQty >= drawer.MaxSortNum && drawer.BasketCurrentQty > 0 && tempDrawerBoxs.CurrentQty < drawer.NeedTotalQty)
                            {
                                UpSsDrawerControlColor(drawer, Colors.Red);
                                if (drawer.OrderNo <= 24)
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen2.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen2.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen2.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen1.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen1.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen1.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                }
                                else
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen4.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen4.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen4.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen3.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen3.Instance.SendFinishState("满篮", drawer.OrderNo);
                                        // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen3.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                    }
                                }
                            }
                            else
                            {
                                if (drawer.OrderNo <= 24)
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen2.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen2.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen2.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen1.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen1.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen1.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                }
                                else
                                {
                                    int result = drawer.OrderNo % 2;
                                    if (result == 0)
                                    {
                                        SmallScreen4.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen4.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen4.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                    else
                                    {
                                        SmallScreen3.Instance.SendSortQty(drawer.BasketCurrentQty.ToString(), drawer.OrderNo);
                                        SmallScreen3.Instance.SendFinishState("未完成", drawer.OrderNo);
                                        double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                        int jd = (int)Math.Floor(db);
                                        SmallScreen3.Instance.SendFinishPercent(2, jd, drawer.OrderNo);
                                    }
                                }

                            }
                           
                        }
                        else if (tempDrawerBoxs.CurrentQty == 0 && drawer.NeedTotalQty > 0)
                        {
                            if (drawer.OrderNo <= 24)
                            {
                                int result = drawer.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen2.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen2.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen2.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                                else
                                {
                                    SmallScreen1.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen1.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen1.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                            }
                            else
                            {
                                int result = drawer.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen4.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen4.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen4.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                                else
                                {
                                    SmallScreen3.Instance.SendSortQty("0", drawer.OrderNo);
                                    SmallScreen3.Instance.SendFinishState("未完成", drawer.OrderNo);
                                    SmallScreen3.Instance.SendFinishPercent(2, 0, drawer.OrderNo);
                                }
                            }
                        }
                    }
                    
                }
                if (drawer.TotalQty > 0)
                {
                    //IEnumerable<SsDrawer> iemnumerables = SysMemory.Instance.ListDrawer.Where(p => p.DepartmentID == drawer.DepartmentID);
                    //SsDrawer tempDrawerBoxs = iemnumerables.GroupBy(p => p.DepartmentID).Select(x => new SsDrawer
                    //{
                    //    CurrentQty =x.Sum(s => s.CurrentQty),
                    //    BasketCurrentQty = x.Sum(s => s.BasketCurrentQty)
                    //}).FirstOrDefault();
                    //如果数量大于或等于所有的数量则需要亮灯服务 目的是将所有的框子都亮灯
                    //if (tempDrawerBoxs.CurrentQty >= drawer.NeedTotalQty && tempDrawerBoxs.CurrentQty > 0)
                    // OwnerLog.Instance.SortLog.Info("显示屏信息【 科室：" + drawer.DepartmentName + "；已分拣数：" + tempDrawerBoxs.CurrentQty.ToString() + ";需要分拣数：" + drawer.NeedTotalQty.ToString() + ";BasketCurrentQty:" + tempDrawerBoxs.BasketCurrentQty.ToString()+"】");
                    //如果框子已经满了则亮红色灯Red
                    //权重方式 体积
                    if (!ConfigUtil.Instance.IsAdaptiveScheduling)
                    {
                        //如果框子已经满了按照体积计算
                        if (drawer.BasketCurrentQty >= drawer.MaxSortNum && drawer.BasketCurrentQty > 0 && tempDrawerBoxs.CurrentQty < drawer.NeedTotalQty)
                        {
                            UpSsDrawerControlColor(drawer, Colors.Red);
                            if (drawer.OrderNo <= 24)
                            {
                                int result = drawer.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen2.Instance.SendFinishState("满篮", drawer.OrderNo);
                                    // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                    double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                    int jd = (int)Math.Floor(db);
                                    SmallScreen2.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                }
                                else
                                {
                                    SmallScreen1.Instance.SendFinishState("满篮", drawer.OrderNo);
                                    // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                    double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                    int jd = (int)Math.Floor(db);
                                    SmallScreen1.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                }
                            }
                            else
                            {
                                int result = drawer.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen4.Instance.SendFinishState("满篮", drawer.OrderNo);
                                    // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                    double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                    int jd = (int)Math.Floor(db);
                                    SmallScreen4.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                }
                                else
                                {
                                    SmallScreen3.Instance.SendFinishState("满篮", drawer.OrderNo);
                                    // SmallScreenX.Instance.SendFinishPercent(0, 100, drawer.OrderNo);
                                    double db = (drawer.CurrentQty * 100) / drawer.NeedTotalQty;
                                    int jd = (int)Math.Floor(db);
                                    SmallScreen3.Instance.SendFinishPercent(0, jd, drawer.OrderNo);
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(drawer.DepartmentName) && drawer.DepartmentName !="机构" && tempDrawerBoxs.CurrentAllQty >= drawer.NeedTotalQty && tempDrawerBoxs.CurrentAllQty > 0 && drawer.NeedTotalQty>0)
                    {
                        foreach (SsDrawer item in iemnumerables)
                        {
                            //亮灯服务，绿色的灯，表示已经分拣完成
                            SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Chartreuse);
                            if (item.OrderNo <= 24)
                            {
                                int result = item.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen2.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen2.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                                else
                                {
                                    SmallScreen1.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen1.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                            }
                            else
                            {
                                int result = item.OrderNo % 2;
                                if (result == 0)
                                {
                                    SmallScreen4.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen4.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                                else
                                {
                                    SmallScreen3.Instance.SendFinishState("完成", item.OrderNo);
                                    SmallScreen3.Instance.SendFinishPercent(1, 100, item.OrderNo);
                                }
                            }
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 是否开灯
        /// </summary>
        /// <param name="drawer"></param>
        /// <param name="IsColor"></param>
        public void UpSsDrawerControlColor(SsDrawer drawer, Color color)
        {
            if (BasketBoxControlMenory.ContainsKey(drawer.PositonKey))
            {
                IDrawerControl drawerControl = BasketBoxControlMenory[drawer.PositonKey];

                drawerControl.SetDoubleAnimation(drawer, color);
            }
        }
        private int index = 0;
        /// <summary>
        /// 流水号
        /// </summary>
        public int GetIndex()
        {

            if (index >= 254)
            {
                index = 0;
            }
            index++;
            return index;
        }
        public void RSetIndex()
        {
            index = 0;
        }

        /// <summary>
        /// WCF队列数据
        /// 深圳儿童医院使用
        /// </summary>
        public Queue QueueBarCode = Queue.Synchronized(new Queue());


        public static bool addFlag = true;
        public int dltimes = 1;
        public bool Flag = false;
        public bool IsFace = false;
        public DateTime LastTime = DateTime.Now;
        public void prepare()
        {
            if (ConfigUtil.Instance.EnableFaceLogin)
            {
                try
                {
                    if (null != Pr)
                        return;
                    Pr = new Priority();
                    List<MSysFramUser> ulist = new MSysUserFramBusiness().GetSysFramList(OwnerUser.Instance.CurrentMachine.MachineID);
                    Dictionary<string, byte[]> ufs = new Dictionary<string, byte[]>();
                    for (int i = 0; i < ulist.Count; i++)
                    {
                        if (ulist[i].fbs > 0)
                        {
                            if (!ufs.ContainsKey(ulist[i].EmployeeID + "," + ulist[i].fbs))
                                ufs.Add(ulist[i].EmployeeID + "," + ulist[i].fbs, ulist[i].fb);
                        }
                    }
                    if (ufs.Count > 0)
                    {
                        Pr.InitEngines();
                        Pr.Fes(ufs); OwnerLog.Instance.MainLog.Error("111.");
                        IsFace = true;
                    }
                }
                catch (Exception e)
                {
                    OwnerLog.Instance.MainLog.Error("prepare" + e.ToString());
                }
            }
        }
    }
}
