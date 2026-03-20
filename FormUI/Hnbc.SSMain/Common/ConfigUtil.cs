using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Hnbc.SSMain.Common
{
    /// <summary>
    /// 读取配置文件
    /// 单例模式读取
    /// </summary>
    public class ConfigUtil
    {
        public ConfigUtil()
        {
            MachineNo = ConfigurationManager.AppSettings["MachineNo"];
            portName = ConfigurationManager.AppSettings["PortName"];
            baudRate = ConfigurationManager.AppSettings["BaudRate"];

        }


        private static ConfigUtil instance;
        private static object _lock = new object();
        public static ConfigUtil Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new ConfigUtil();
                        }
                    }
                }
                return instance;
            }
        }
        private string isDoubleLock;
        /// <summary>
        /// 双人双锁判断
        /// </summary>
        public bool IsDoubleLock
        {
            get
            {
                try
                {
                    if (isDoubleLock.IsNullOrEmpty())
                    {
                        isDoubleLock = ConfigurationManager.AppSettings["IsDoubleLock"];
                    }
                    return Convert.ToBoolean(isDoubleLock);
                }
                catch
                {
                    return false;
                }

            }

        }
        /// <summary>
        /// 小屏串口-大编号25-48
        /// </summary>
        public string SmallDisplayPortName1
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallDisplayPortName1"];
                }
                catch
                {
                    return "";
                }
            }
        }
        /// <summary>
        /// 小屏串口-小编号1-24
        /// </summary>
        public string SmallDisplayPortName2
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallDisplayPortName2"];
                }
                catch
                {
                    return "";
                }
            }
        }

        /// <summary>
        /// 小屏串口-小编号1-24
        /// </summary>
        public string SmallDisplayPortName3
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallDisplayPortName3"];
                }
                catch
                {
                    return "";
                }
            }
        }
        /// <summary>
        /// 小屏串口-小编号1-24
        /// </summary>
        public string SmallDisplayPortName4
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallDisplayPortName4"];
                }
                catch
                {
                    return "";
                }
            }
        }
        private string enableFaceLogin;
        /// 启用人脸识别
        /// <summary>
        /// </summary>
        public bool EnableFaceLogin
        {
            get
            {
                try
                {
                    enableFaceLogin = ConfigurationManager.AppSettings["IsCaptureLogin"];
                    return Convert.ToBoolean(enableFaceLogin);
                }
                catch
                {
                    return false;
                }
            }

        }
        private string isUserNameLogin;
        public bool IsUserNameLogin
        {
            get
            {
                try
                {
                    isUserNameLogin = ConfigurationManager.AppSettings["IsUserNameLogin"];
                    return Convert.ToBoolean(isUserNameLogin);
                }
                catch
                {
                    return false;
                }
            }
        }
        private string machineNo;
        /// <summary>
        /// 本地机器Id
        /// </summary>
        public string MachineNo
        {
            get { return machineNo; }
            set { machineNo = value; }
        }

        string fpengineLevel;
        /// <summary>
        /// 指纹级别。从30-60，有指纹厂商提供
        /// </summary>
        public int FpengineLevel
        {
            get
            {
                try
                {

                    if (fpengineLevel.IsNullOrEmpty())
                    {
                        fpengineLevel = ConfigurationManager.AppSettings["FpengineLevel"];
                    }

                    return Convert.ToInt32(fpengineLevel);
                }
                catch
                {
                    return 60;
                }

            }
        }
        string unidentifiedIsSendAbnormal;
        public int UnidentifiedIsSendAbnormal
        {
            get
            {
                try
                {

                    if (unidentifiedIsSendAbnormal.IsNullOrEmpty())
                    {
                        unidentifiedIsSendAbnormal = ConfigurationManager.AppSettings["UnidentifiedIsSendAbnormal"];
                    }

                    return Convert.ToInt32(unidentifiedIsSendAbnormal);
                }
                catch
                {
                    return 0;
                }

            }
        }

        private string videoUrl;
        /// <summary>
        /// 本地视频存储地址
        /// </summary>
        public string LaoctionVideoUrl
        {
            get
            {
                try
                {
                    if (videoUrl.IsNullOrEmpty())
                    {
                        videoUrl = ConfigurationManager.AppSettings["VideoUrl"] + ":\\";
                    }

                    //获取系统盘符。
                    string[] drives = System.IO.Directory.GetLogicalDrives();
                    //判断盘符是否存在，
                    if (drives.Contains(videoUrl))
                    {
                        return videoUrl;
                    }
                    else
                    {
                        //如果盘符不存在，则需要自动获取盘符。
                        return AppDomain.CurrentDomain.BaseDirectory;
                    }

                }
                catch (Exception ex)
                {
                    //如果盘符不存在，则需要自动获取盘符。
                    return AppDomain.CurrentDomain.BaseDirectory;
                }

            }
        }


        private string portName;
        /// <summary>
        /// 下位机串口号
        /// </summary>
        public string PortName
        {
            get { return portName; }
            set { portName = value; }
        }


        private string baudRate;
        /// <summary>
        /// 下位机波特率
        /// </summary>
        public int BaudRate
        {
            get
            {
                try
                {
                    return Convert.ToInt32(baudRate);
                }
                catch
                {
                    return 9600;
                }

            }

        }


        public string[] BarScanningPorts
        {
            get
            {
                try
                {
                    string portsStr = ConfigurationManager.AppSettings["BarScanningPort"].ToString();
                    string[] barScanningPorts = portsStr.Split(new char[] { ',' }, StringSplitOptions.None);

                    return barScanningPorts;
                }
                catch
                {
                    return new string[] { "COM2" };
                }
            }
        }

        public int BarScanningBaudRate
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["BarScanningBaudRate"].ToString());

                }
                catch
                {
                    return 9600;
                }
            }
        }
        public string BarScanningType
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["BarScanningType"].ToString();
                }
                catch
                {
                    return "1";
                }
            }
        }


        public ClinetAttribute ClinetAttribute
        {
            get
            {
                try
                {
                    int clinetAttribute = Convert.ToInt32(ConfigurationManager.AppSettings["ClinetAttribute"]);
                    return (ClinetAttribute)clinetAttribute;
                }
                catch
                {
                    return ClinetAttribute.Default;
                }

            }

        }


        public TypeSs typeSs;
        /// <summary>
        ///   分拣机结构类型：
        ///   2-表示2节组合总计16*2=32个药篮；
        ///   3表示3节结构组合总计24*2=48个药篮； 
        ///   4表示4节组合结构32*2=64个篮 
        /// </summary>
        public TypeSs TypeSs
        {
            get
            {
                try
                {
                    TypeSs retType = TypeSs.Second;

                    int type = Convert.ToInt32(ConfigurationManager.AppSettings["TypeSs"].ToString());
                    if (type == 1)
                    {
                        retType = TypeSs.Frist;
                    }
                    else if (type == 2)
                    {
                        retType = TypeSs.Second;
                    }
                    else if (type == 3)
                    {
                        retType = TypeSs.Third;
                    }
                    else if (type == 4)
                    {
                        retType = TypeSs.Fourth;
                    }

                    return retType;
                }
                catch
                {
                    return TypeSs.Second;
                }
            }

            set { typeSs = value; }
        }



        //private int maxSortNum;

        ///// <summary>
        ///// 7、 框最大分拣数默认为32，也可以进入系统之后修改
        ///// </summary>
        //public int MaxSortNum
        //{
        //    get
        //    {
        //        try
        //        {
        //            return Convert.ToInt32(ConfigurationManager.AppSettings["MaxSortNum"].ToString());
        //        }
        //        catch
        //        {
        //            return 32;
        //        }
        //    }
        //    set
        //    {
        //        maxSortNum = value;
        //    }
        //}

        private int expBasketNo;

        /// <summary>
        /// 7、 异常框篮子号
        /// </summary>
        public int ExpBasketNo
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["ExpBasketNo"].ToString());
                }
                catch
                {
                    return 32;
                }
            }
            set
            {
                expBasketNo = value;
            }
        }

        private bool isCheckReturn;
        /// <summary>
        /// 8、 是否复核 true 表示需要复核，回传查询  false 不需要回传复核
        /// </summary>
        public bool IsCheckReturn
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsCheckReturn"].ToString());
                }
                catch
                {
                    return false;
                }


            }
            set { isCheckReturn = value; }
        }



        private bool isAutoLogin;
        /// <summary>
        /// 9、 是否自动登录 true 表示自动登录admin， false 需要填写账号密码
        /// </summary>
        public bool IsAutoLogin
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsAutoLogin"].ToString());
                }
                catch
                {
                    return false;
                }


            }
            set { isAutoLogin = value; }
        }

        private bool isCaptureLogin;
        /// <summary>
        /// 10、 是否启用人脸识别登录 true启用人脸，false不启用
        /// </summary>
        public bool IsCaptureLogin
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsCaptureLogin"].ToString());
                }
                catch
                {
                    return false;
                }


            }
            set { isCaptureLogin = value; }
        }
        /// <summary>
        /// 手持扫描抢串口
        /// </summary>
        public string HoldScanningPort
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["HoldScanningPort"].ToString();



                }
                catch
                {
                    return "COM5";
                }
            }
        }

        /// <summary>
        /// 扫描枪波特率
        /// </summary>
        public int HoldScanningBaudRate
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["HoldScanningBaudRate"].ToString());

                }
                catch
                {
                    return 9600;
                }
            }
        }

        /// <summary>
        /// 药理分类查询条件
        /// </summary>
        public string SelectPharmacology
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SelectPharmacology"].ToString();

                }
                catch
                {
                    return "('1','2')";
                }
            }
        }

        


        private int sizeLength50;
        /// <summary>
        /// 8、 输液袋长度SizeLength1-50ML 长度单位毫米
        /// </summary>
        public int SizeLength50
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeLength50"].ToString());
                }
                catch
                {
                    return 150;
                }


            }
            set { sizeLength50 = value; }
        }


        private int sizeLength100;
        /// <summary>
        /// 输液袋长度SizeLength2-100ML 长度单位毫米,
        /// </summary>
        public int SizeLength100
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeLength100"].ToString());
                }
                catch
                {
                    return 190;
                }


            }
            set { sizeLength100 = value; }
        }

        private int sizeLength150;
        /// <summary>
        /// 输液袋长度SizeLength2-150ML 长度单位毫米,
        /// </summary>
        public int SizeLength150
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeLength150"].ToString());
                }
                catch
                {
                    return 190;
                }


            }
            set { sizeLength150 = value; }
        }

        private int sizeLength250;
        /// <summary>
        /// 输液袋长度SizeLength3-250ML 长度单位毫米
        /// </summary>
        public int SizeLength250
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeLength250"].ToString());
                }
                catch
                {
                    return 240;
                }


            }
            set { sizeLength250 = value; }
        }


        private int sizeLength500;
        /// <summary>
        /// 输液袋长度SizeLength3-500ML 长度单位毫米,
        /// </summary>
        public int SizeLength500
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeLength500"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeLength500 = value; }
        }

        private int sizeWidth50;
        public int SizeWidth50
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeWidth50"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeWidth50 = value; }
        }
        private int sizeWidth150;
        public int SizeWidth150
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeWidth150"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeWidth150 = value; }
        }

        private int sizeWidth250;
        public int SizeWidth250
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeWidth250"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeWidth250 = value; }
        }

        private int sizeWidth500;
        public int SizeWidth500
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeWidth500"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeWidth500 = value; }
        }

        private int sizeWidth100;
        public int SizeWidth100
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeWidth100"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeWidth100 = value; }
        }






        private int sizeHeight50;
        public int SizeHeight50
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeHeight50"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeHeight50 = value; }
        }

        private int sizeHeight100;
        public int SizeHeight100
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeHeight100"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeHeight100 = value; }
        }


        private int sizeHeight150;
        public int SizeHeight150
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeHeight150"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeHeight150 = value; }
        }


        private int sizeHeight250;
        public int SizeHeight250
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeHeight250"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeHeight250 = value; }
        }



        private int sizeHeight500;
        public int SizeHeight500
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeHeight500"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeHeight500 = value; }
        }


        private bool isAdaptiveScheduling;
        /// <summary>
        /// true 表示 体积权重， false 表示数量权重
        /// </summary>
        public bool IsAdaptiveScheduling
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsAdaptiveScheduling"].ToString());
                }
                catch
                {
                    return false;
                }


            }
            set { isAdaptiveScheduling = value; }
        }


        private int sizeParameter50;
        public int SizeParameter50
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeParameter50"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeParameter50 = value; }
        }

        private int sizeParameter100;
        public int SizeParameter100
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeParameter100"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeParameter100 = value; }
        }


        private int sizeParameter150;
        public int SizeParameter150
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeParameter150"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeParameter150 = value; }
        }


        private int sizeParameter250;
        public int SizeParameter250
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeParameter250"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeHeight250 = value; }
        }



        private int sizeParameter500;
        public int SizeParameter500
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SizeParameter500"].ToString());
                }
                catch
                {
                    return 280;
                }
            }
            set { sizeParameter500 = value; }
        }

    }
}
