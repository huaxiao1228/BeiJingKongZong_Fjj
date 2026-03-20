using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.SSMain
{
    /// <summary>
    /// 主要用于日志类使用
    /// </summary>
    public class OwnerLog
    {
        /// <summary>
        /// 主程序错误日志
        /// </summary>
        //public static  
        public Logger MainLog { set; get; }
        /// <summary>
        /// 分拣流程日志
        /// </summary>
        public Logger SortLog { set; get; }

        public Logger ErrorLog { set; get; }

      

        private static OwnerLog instance;// = new OwnerUser();
        private static object _lock = new object();
        public static OwnerLog Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new OwnerLog();
                        }
                    }
                }
                return instance;
            }
        }

        public OwnerLog()
        {
            /// <summary>
            /// 主程序错误日志
            /// </summary>
            MainLog = new Logger(@"\log", "Main", true, (uint)Logger.Level.All);
            MainLog.Start();

            //日志分拣日志
            SortLog = new Logger(@"\log", "SortLog", true, (uint)Logger.Level.All);
            SortLog.Start();


            //分拣错误日志
            ErrorLog = new Logger(@"\log", "ErrorLog", true, (uint)Logger.Level.All);
            ErrorLog.Start();
        }




    }

 
    
}
