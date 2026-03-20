
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using Hnbc.Tools.Serial;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;


namespace Hnbc.Protocol.SerialCode.SS
{
    public class SmallScreen1
    {
         #region<<单例>>
        private static SmallScreen1 instance;
        public static SmallScreen1 Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SmallScreen1();
                }
                return instance;
            }
        }
        #endregion

        #region Properties
        private int baudRate = 9600;//默认值
        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate
        {
            get { return baudRate; }
            set { baudRate = value; }
        }
        private string portName = "COM1"; //默认值
        /// <summary>
        /// COM口
        /// </summary>
        public string PortName
        {
            get { return portName; }
            set { portName = value; }
        }
        /// <summary>
        /// 串口服务类
        /// </summary>
        private SerialPortService SerialPortService;
        /// <summary>
        /// 串口打开时候 事件 是否打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="status"></param>
        public event OpenSerialEventArgs OnOpenSerialEventArgs;
        /// <summary>
        /// 串口通信异常上报
        /// </summary>
        public event ReceiveSerialError OnReceiveSerialError;
        public int time = 100;
        //汉字字符控制指令
        byte CFontModeCmd = 0;
        //西文字符控制指令
        byte EFontModeCmd = 0;
        //当前打印机状态
        int currState = 0;
        /// <summary>
        /// 串口数据日志类型
        /// </summary>
        public Logger SerialLog { set; get; }

        public Logger SendLog { set; get; }
        #endregion

        private SmallScreen1()
        {
        }
        public void Start()
        {
            /// <summary>
            /// 串口数据日志类型
            /// </summary>
            SerialLog = new Logger(@"\log", "SerialPort", true, (uint)Logger.Level.All);
           // SerialLog.Start();

            /// <summary>
            /// 串口数据日志类型
            /// </summary>
            SendLog = new Logger(@"\log", "SendLog", true, (uint)Logger.Level.All);
           // SendLog.Start();
            SerialPortService = new SerialPortService();
            SerialPortService.Agreement = null; //如果此参数为null,则 数据为原始数据
            SerialPortService.BaudRate = 9600;
            SerialPortService.PortName = PortName;
            SerialPortService.DtrEnable = false;
            SerialPortService.OnOpenClose += new SerialOpenClosedEvent(SerialPortService_OnOpenClose);
            SerialPortService.OnSerialRevice += new SerialReviceEventArgsEvent(SerialPortService_OnSerialRevice);
            SerialPortService.Start();
            //发送对列线程
            Thread thread = new Thread(QueueSendPro);
            thread.IsBackground = true;
            thread.Start();
        }
        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Stop()
        {
            if (SerialPortService != null)
                SerialPortService.Stop();
        }
        /// <summary>
        /// 发送对列
        /// </summary>
        private Queue SendProQueue = Queue.Synchronized(new Queue());

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="maxNo"></param>
        public void Init(int maxNo) 
        {
            //for (int i = 1; i < maxNo; i++) 
            //{
            //    if (i == ConfigUtil.Instance.ExpDrawerNo)
            //        break;              
            //    SmallScreenD.Instance.SendDeptName(null, i);
            //    SmallScreenD.Instance.SendFinishState(null, DeptFinishState.Unfinished,i);
            //    SmallScreenD.Instance.SendFullBox(null, false, i);
            //    SmallScreenD.Instance.SendSortQty(null, 0, i);
            //}
            //LogManager.Instance.SortLog.Info("小屏初始化执行:小");
        }

        ///// <summary>
        ///// 发送科室信息
        ///// </summary>
        ///// <param name="drawer"></param>
        //public void SendDeptName(SsDrawer drawer=null,int no=0) 
        //{
        //    string info = string.Format("page{0}.ta0.txt=\"{1}\"", no, " ");
        //    int orderNo = 0;
        //    if (drawer != null)
        //        orderNo = drawer.OrderNo;
        //    string drawerInfo = string.Format("发送科室信息-编号:{0}", orderNo);
        //    if (drawer != null)
        //    {
        //        info = string.Format("page{0}.ta0.txt=\"{1}\"", drawer.OrderNo, drawer.DepartmentName);
        //    }
        //    LogManager.Instance.SortLog.Info(drawerInfo + ":" + info);
        //    byte[] buffers = ConvertUtil.StrToGB(info);
        //    int count= Convert.ToInt32(ConfigUtil.Instance.SmallDepartSentCount);
        //    if (count >0)
        //    {
        //        for(int i=0;i<count;i++)
        //        {
        //            SendContent(buffers);
        //        }
        //    }
        //    else
        //        SendContent(buffers);
        //    LogManager.Instance.SortLog.Info("小屏部门发送次数:" + count.ToString());
        //}

        ///// <summary>
        ///// 发送工位
        ///// </summary>
        ///// <param name="drawer"></param>
        //public void SendWorkLocation(SsDrawer drawer=null,int no=0)
        //{
        //    int orderNo = no;
        //    if (drawer != null)
        //        orderNo = drawer.OrderNo;
        //    string info = string.Format("page{0}.ta4.txt=\"{1}\"", orderNo, orderNo);
        //    string drawerInfo = string.Format("发送工位信息-药盒编号:{0}",orderNo);
        //    if(drawer!=null)
        //        drawerInfo = string.Format("发送工位信息-药盒:{0}-位置:{1}", drawer.Positon, drawer.PositonLevel.ToDescription());
        //    LogManager.Instance.SortLog.Info(drawerInfo + ":" + info);
        //    byte[] buffers = ConvertUtil.StrToGB(info);
        //    SendContent(buffers);
        //}

        ///// <summary>
        ///// 发送分拣数量
        ///// </summary>
        ///// <param name="drawer"></param>
        ///// <param name="qty"></param>
        //public void SendSortQty(SsDrawer drawer=null,int qty=0,int no=0)
        //{
        //    int orderNo = no;
        //    if (drawer != null)
        //        orderNo = drawer.OrderNo;
        //    string info = string.Format("page{0}.ta5.txt=\"{1}\"", orderNo, qty);
        //    string drawerInfo = string.Format("发送分拣数量-药盒编号:{0}", no);
        //    if (drawer != null)
        //    {
        //        info = string.Format("page{0}.ta5.txt=\"{1}\"", drawer.OrderNo, qty);
        //        drawerInfo = string.Format("发送分拣数量-药盒:{0}-位置:{1}", drawer.Positon, drawer.PositonLevel.ToDescription());
        //    }
        //    LogManager.Instance.SortLog.Info(drawerInfo + ":" + info);
        //    byte[] buffers = ConvertUtil.StrToGB(info);
        //    SendContent(buffers);
        //}

        ///// <summary>
        ///// 发送完成状态
        ///// </summary>
        ///// <param name="drawer"></param>
        ///// <param name="state"></param>
        //public void SendFinishState(SsDrawer drawer=null, DeptFinishState state= DeptFinishState.Finished,int no=0)
        //{
        //    string stateName = "未完成";
        //    if (state == DeptFinishState.Finished)
        //        stateName = "完成";
        //    int orderNo = no;
        //    bool needSend = true;
        //    if (drawer != null)
        //        orderNo = drawer.OrderNo;
        //    string info = string.Format("page{0}.ta3.txt=\"{1}\"", orderNo, stateName);
        //    string drawerInfo = string.Format("发送完成状态-药盒编号:{0}", no);
        //    if(state== DeptFinishState.Unfinished)
        //        info = string.Format("page{0}.ta3.txt=\"{1}\"", orderNo, " ");
        //    if (drawer != null)
        //    {
        //        if (state == DeptFinishState.Finished && !string.IsNullOrEmpty(drawer.DepartmentID) && drawer.DepartmentID == Constants.ExpDeptId)
        //            needSend = false;
        //        drawerInfo = string.Format("发送完成状态-药盒:{0}-位置:{1}", drawer.Positon, drawer.PositonLevel.ToDescription());
        //    }
        //    if (needSend)
        //    {
        //        LogManager.Instance.SortLog.Info(drawerInfo + ":" + info);
        //        byte[] buffers = ConvertUtil.StrToGB(info);
        //        SendContent(buffers);
        //    }
        //}

        ///// <summary>
        ///// 发送满桶
        ///// </summary>
        ///// <param name="drawer"></param>
        //public void SendFullBox(SsDrawer drawer=null,bool full=true,int no=1) 
        //{
        //    int orderNo = no;
        //    if (drawer != null)
        //        orderNo = drawer.OrderNo;
        //    string drawerInfo = string.Format("发送满桶-药盒编号:{0}", orderNo);
        //    //满桶发送红色
        //    string info = string.Format("page{0}.j0.pco={1}", orderNo, 63488);
        //    if (!full) 
        //    {
        //        info = string.Format("page{0}.j0.pco={1}", orderNo, 2016);
        //    }
        //    LogManager.Instance.SortLog.Info(drawerInfo + ":" + info);
        //    byte[] buffers = ConvertUtil.StrToGB(info);
        //    SendContent(buffers);
        //}

        ///// <summary>
        ///// 发送分拣百分比
        ///// </summary>
        ///// <param name="drawer"></param>
        ///// <param name="qty"></param>
        //public void SendFinishPercent(SsDrawer drawer,int qty)
        //{
        //    int maxQty = ConfigUtil.Instance.MaxSortNum;
        //    int percent = 0;
        //    if (maxQty != 0)
        //        percent = (int)(100 * Math.Round((decimal)qty / maxQty,2));
        //    //满桶发送红色
        //    string info = string.Format("page{0}.j0.val={1}", drawer.OrderNo, percent);
        //    byte[] buffers = ConvertUtil.StrToGB(info);
        //    SendContent(buffers);
        //}
        /// <summary>
        /// 发送科室信息 
        /// </summary>
        /// <param name="drawer"></param>
        public void SendDeptName(string msg, int postion)
        {

            string strBody = "EE";
            string hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody += hexString + " B1 10 00 00 ";
            strBody += "00 01 ";//科室位置
            string strCRC = " B1 10 " + hexString + " ";
            strCRC += "00 01 ";//科室位置
            //校验值

            byte[] buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(msg)).ToArray();

            //byte[] byteCRC = CRCCalc(buff, 1, buff.Length);
            //buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(msg)).Concat(byteCRC).ToArray();
            strBody = buff.ByteToHexStr() + " FF FC FF FF";
            //  LogManager.Instance.SortLog.Info("科室:" + strBody);
            byte[] buffers = strBody.StrToToHexByte();
            int count = Convert.ToInt32(ConfigurationManager.AppSettings["SmallDepartSentCount"]);
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    SendContent(buffers);
                }
            }
            else
                SendContent(buffers);

        }

        /// <summary>
        /// 发送工位
        /// </summary>
        /// <param name="drawer"></param>
        public void SendWorkLocation(string msg, int postion)
        {

            string strBody = "EE";
            string hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody += hexString + " B1 10 00 00 ";
            strBody += "00 05 ";//工位地址

            byte[] buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(msg)).ToArray();
            strBody = buff.ByteToHexStr() + " FF FC FF FF";
            byte[] buffers = strBody.StrToToHexByte();
            SendContent(buffers);
        }

        /// <summary>
        /// 发送分拣数量
        /// </summary>
        /// <param name="drawer"></param>
        /// <param name="qty"></param>
        public void SendSortQty(string qty, int postion)
        {
            string strBody = "EE";
            string hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody += hexString + " B1 10 00 00 ";
            strBody += "00 06 ";//数量地址

            byte[] buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(qty)).ToArray();
            //byte[] byteCRC = CRCCalc(buff, 1, buff.Length);
            //buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(qty)).Concat(byteCRC).ToArray();
            strBody = buff.ByteToHexStr() + " FF FC FF FF";
            //LogManager.Instance.SortLog.Info("数量:" + strBody);
            byte[] buffers = strBody.StrToToHexByte();
            SendContent(buffers);
        }

        /// <summary>
        /// 发送完成状态
        /// </summary>
        /// <param name="drawer"></param>
        /// <param name="state"></param>
        public void SendFinishState(string statues, int postion)
        {
            string strBody = "EE";
            string hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody += hexString + " B1 10 00 00 ";
            strBody += "00 04 ";//数量地址


            byte[] buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(statues)).ToArray();
            //byte[] byteCRC = CRCCalc(buff, 1, buff.Length);
            //buff = strBody.StrToToHexByte().Concat(ConvertUtil.StrToGB(statues)).Concat(byteCRC).ToArray();
            strBody = buff.ByteToHexStr() + " FF FC FF FF";
            // LogManager.Instance.SortLog.Info("状态:" + strBody);
            byte[] buffers = strBody.StrToToHexByte();
            SendContent(buffers);
        }

        /// <summary>
        /// 发送进度条颜色  0红色满蓝  1绿色完成  2黄色正常
        /// </summary>
        /// <param name="drawer"></param>
        /// <param name="qty"></param>
        public void SendFinishPercent(int type, int jd, int postion)
        {
            string strBody = "EE";
            string hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody += hexString + " B1 19 00 00 ";
            strBody += "00 07 ";//进度条地址


            if (type == 0)
            {
                strBody += "F8 00 ";
            }
            else if (type == 1)
            {
                strBody += "07 E0 ";
            }
            else
                strBody += "FF E0 ";
            // byte[] buff = strBody.StrToToHexByte();
            //byte[] byteCRC = CRCCalc(buff, 1, buff.Length);
            //buff = strBody.StrToToHexByte().Concat(byteCRC).ToArray();
            // strBody = buff.ByteToHexStr();
            strBody += "FF FC FF FF";
            byte[] buffers = strBody.StrToToHexByte();
            SendContent(buffers);


            strBody = string.Empty;
            strBody = "EE" + hexString + " B1 10 00 00 ";
            strBody += "00 07 ";//进度条地址
            strBody += " 00 00";
            hexString = Convert.ToString(jd, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody = strBody + hexString;
            // buff = strBody.StrToToHexByte();
            //byteCRC = CRCCalc(buff, 1, buff.Length);
            //buff = strBody.StrToToHexByte().Concat(byteCRC).ToArray();
            strBody = strBody + hexString + " FF FC FF FF";
            // LogManager.Instance.SortLog.Info("进度条:" + strBody);
            buffers = strBody.StrToToHexByte();
            SendContent(buffers);
        }
        public void SendClear(int postion)
        {
            string strBody = string.Empty;
            string hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody = "EE " + hexString + " B1 10 00 00 ";
            strBody += "00 06 ";//数量地址


            //byte[] buff = strBody.StrToToHexByte();
            //byte[] byteCRC = CRCCalc(buff, 1, buff.Length);
            strBody += " FF FC FF FF";
            byte[] buffers = strBody.StrToToHexByte();
            SendContent(buffers);

            strBody = string.Empty;
            hexString = Convert.ToString(postion, 16).ToUpper();
            if (hexString.Length == 1)
                hexString = "00 0" + hexString;
            if (hexString.Length == 2)
                hexString = "00 " + hexString;
            if (hexString.Length == 3)
                hexString = "0" + hexString;
            strBody = "EE " + hexString + "B1 10 00 00";
            strBody += "00 04 ";//数量地址

            //  buff = strBody.StrToToHexByte();
            // byteCRC = CRCCalc(buff, 1, buff.Length);
            strBody += " FF FC FF FF";
            buffers = strBody.StrToToHexByte();
            SendContent(buffers);
            SendFinishPercent(1, 0, postion);
        }
        /// <summary>
        /// 发送打印内容,打印一行自动换行
        /// </summary>
        /// <param name="Content"></param>
        public void SendContent(byte[] Content)
        {
            AddSendQueue(Content);
        }

        /// <summary>
        /// 发送指令装入对列
        /// </summary>
        /// <param name="sendProtocol"></param>
        public void AddSendQueue(byte[] sendMsg)
        {
            SendProQueue.Enqueue(sendMsg);
        }

        /// <summary>
        /// 线程执行
        /// </summary>
        private void QueueSendPro()
        {
            while (true)
            {
                try
                {
                    byte[] sendMsg = SendProQueue.Count > 0 ? (byte[])SendProQueue.Dequeue() : null;
                    if (sendMsg != null)
                    {
                        SerialPortService.Send(sendMsg);
                        byte[] srcArray = new byte[] { 0xFF, 0xFF, 0xFF };
                        SerialPortService.Send(srcArray);
                    }
                }
                catch (Exception ex)
                {
                    SerialLog.Info("小屏发送异常:" + ex);
                }
                //否则就发生死锁
                Thread.Sleep(time); //暂时定位200，担心下位机处理不过来。
            }
        }
        /// <summary>
        /// 串口返回数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void SerialPortService_OnSerialRevice(object sender, ReviceEventArgs args)
        {
            //1、串口收到数据
            if (args.EventType == EventType.SerialRevice)
            {
                //二进制协议已经解析
                byte[] byterevice = args.ReviceBytes;
                if (byterevice == null)
                {
                    return;
                }
                byte cmd = byterevice[0];
                int state = 0;
                //缺纸 0x20
                if ((cmd & 0x20) > 1)
                {
                    state = (int)StatusFlag.POS_PS_PAPEROUT;
                }
                //上盖打开 0x04
                if ((cmd & 0x04) > 1)
                {
                    state = (int)StatusFlag.POS_PS_DOOROPEN;
                }
                //错误 0x40
                if ((cmd & 0x40) > 1)
                {
                    state = (int)StatusFlag.POS_PS_Error;
                }
            }
            else if (args.EventType == EventType.SerialError || args.EventType == EventType.SerialServiceError)
            {
                if (OnReceiveSerialError != null)
                {
                    OnReceiveSerialError();
                }
            }
        }
        public void SerialPortService_OnOpenClose(object sender, OpenCloseEventArgs args)
        {
            if (OnOpenSerialEventArgs != null)
                OnOpenSerialEventArgs(this, args.IsOpen);
        }
    }
}
