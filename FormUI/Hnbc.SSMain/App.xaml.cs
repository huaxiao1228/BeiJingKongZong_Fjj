
using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.SS;
using Hnbc.Protocol.SerialCode.SS;
using Hnbc.SSMain.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Hnbc.SSMain
{

    /// <summary>
    /// 首页
    /// </summary>
    public partial class App : Application
    {

        MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        /// <summary>
        /// 1、构造函数，初始换一个线程，去读取用户，将所有的用户读取出来放入内存。用于指纹匹配
        /// 2、读取上架表信息，放在
        /// </summary>
        public App()
        {
           
            
            if (LoadMachine())
            {
                //for(int i=0;i<100; i++)
                //{
                //    //Task.Factory.StartNew(() =>
                //    Task.Factory.StartNew(() => {

                //    int result = 17 % 2;
                //        int tiems = 1300;
                //        if (result == 0)
                //            tiems = (17 / 2) * 1300;
                //        else
                //            tiems = ((17 + 1) / 2) * 1300;
                //        OwnerLog.Instance.SortLog.Info(string.Format("Positon:{0};延时:{1} ", "9", tiems));
                //         Task.Delay(tiems);
                       
                //        // SysMemory.Instance.UpSsDrawerControlColor(item, Colors.Red);

                //        MainToolUtil.VoiceMessage("1号上、药筐已满");

                //    });
                   
                //}
               

                Thread thread = new Thread(MianStart);
                thread.IsBackground = true;
                thread.Start();
                //初始化小屏串口
                SmallScreen1.Instance.PortName = ConfigUtil.Instance.SmallDisplayPortName1;
                SmallScreen1.Instance.BaudRate = 9600;
                SmallScreen1.Instance.time =string.IsNullOrEmpty(ConfigurationManager.AppSettings["ScreenTime"]) ? 100:Convert.ToInt32(ConfigurationManager.AppSettings["ScreenTime"].ToString());
                SmallScreen1.Instance.Start();

                SmallScreen2.Instance.PortName = ConfigUtil.Instance.SmallDisplayPortName2;
                SmallScreen2.Instance.BaudRate = 9600;
                SmallScreen2.Instance.time = string.IsNullOrEmpty(ConfigurationManager.AppSettings["ScreenTime"]) ? 100 : Convert.ToInt32(ConfigurationManager.AppSettings["ScreenTime"].ToString());
                SmallScreen2.Instance.Start();

                SmallScreen3.Instance.PortName = ConfigUtil.Instance.SmallDisplayPortName3;
                SmallScreen3.Instance.BaudRate = 9600;
                SmallScreen3.Instance.time = string.IsNullOrEmpty(ConfigurationManager.AppSettings["ScreenTime"]) ? 100 : Convert.ToInt32(ConfigurationManager.AppSettings["ScreenTime"].ToString());

                SmallScreen3.Instance.Start();

                SmallScreen4.Instance.PortName = ConfigUtil.Instance.SmallDisplayPortName4;
                SmallScreen4.Instance.time = string.IsNullOrEmpty(ConfigurationManager.AppSettings["ScreenTime"]) ? 100 : Convert.ToInt32(ConfigurationManager.AppSettings["ScreenTime"].ToString());

                SmallScreen4.Instance.BaudRate = 9600;
                SmallScreen4.Instance.Start();

                //SmallScreen1.Instance.SendFinishState("完成", 43);
                //double db = (100 * 100) / 100;
                //int jd = (int)Math.Floor(db);
                //SmallScreen1.Instance.SendFinishPercent(2, jd, 43);

                //SmallScreen1.Instance.SendSortQty("100", 43);
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        public bool LoadMachine()
        {
            try
            {
                //获取机器型号
                OwnerUser.Instance.CurrentMachine = sysFramBusiness.GetSysMachine(ConfigUtil.Instance.MachineNo);
                if (OwnerUser.Instance.CurrentMachine == null)
                {
                    MessageBox.Show("配置文件中的机器编号未能匹配到数据库中机器编号，请联系管理员或者技术负责人!");
                    return false;
                }
                //系统参数字典
                SysMemory.Instance.SysConfigDictioary = sysFramBusiness.GetSysConfingDictionary();

                OwnerUser.Instance.SysOrganization = sysFramBusiness.GetSysOrganization();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.Source);
            }
            return true;
        }

        /// <summary>
        /// 有线程先去读取默认的数据
        /// 1、用户数据
        /// 2、机器类型
        /// </summary>
        public void MianStart()
        {
            try
            {
                //用户数据
                OwnerUser.Instance.SysListUser = sysFramBusiness.GetSysFramUserList(OwnerUser.Instance.CurrentMachine.MachineID);
                //获取药盒信息
                 SysMemory.Instance.GetSysMemory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.Source + ex.StackTrace);
            }
        }

        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            //MessageBox.Show("我们很抱歉，当前应用程序遇到一些问题.." + e.Exception,
            //"意外的操作", MessageBoxButton.OK, MessageBoxImage.Information);//这里通常需要给用户一些较为友好的提示，并且后续可能的操作
            e.Handled = true;//使用这一行代码告诉运行时，该异常被处理了，不再作为UnhandledException抛出了。
            //记录日志
          //  OwnerLog.Instance.MainLog.Error("系统全局异常：" + e.Exception.Message + e.Exception.Source +" "+ e.Exception.StackTrace);
        }
        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            //MessageBox.Show("我们很抱歉，当前应用程序遇到一些问题.请联系管理员." + e.ExceptionObject, "意外的操作", MessageBoxButton.OK, MessageBoxImage.Information);
            //记录日志,MessageShow 发布版本时可以先取消掉
            //OwnerLog.Instance.MainLog.Error("系统全局异常：" + e.ExceptionObject);

            
        }


        /// <summary>
        /// 以下为，只运行一个实例的方案
        /// </summary>
        static System.Threading.Mutex mutex;
        protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            Application.Current.DispatcherUnhandledException += Application_DispatcherUnhandledException;

            mutex = new System.Threading.Mutex(true, "Main");
            if (!mutex.WaitOne(0, false))
            {
                Application.Current.Shutdown();
            }
            else
            {
                //启动主程序
                mutex.ReleaseMutex();
            }
        }

    }
}
