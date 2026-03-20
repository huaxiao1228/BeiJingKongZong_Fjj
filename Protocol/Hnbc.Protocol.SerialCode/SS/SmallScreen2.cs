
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
    /// <summary>
    /// 小屏幕显示串口服务
    /// </summary>
    public class SmallScreen2
    {
        #region<<单例>>
        private static SmallScreen2 instance;
        public static SmallScreen2 Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SmallScreen2();
                }
                return instance;
            }
        }
        #endregion
        /// <summary>
        /// 串口数据日志类型
        /// </summary>
        public Logger SerialLog { set; get; }

        public Logger SendLog { set; get; }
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
        public int time = 100;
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
        //汉字字符控制指令
        byte CFontModeCmd = 0;
        //西文字符控制指令
        byte EFontModeCmd = 0;
        //当前打印机状态
        int currState = 0;
        #endregion

        private SmallScreen2()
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
            SerialPortService.BaudRate = BaudRate;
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
            //for (int i = 1; i <= maxNo; i++) 
            //{
            //    int  positon =ConfigUtil.Instance.ExpDrawerNo;
            //    if (ConfigUtil.Instance.ExpDrawerPositonType == PositonLevelType.Above)
            //        positon = 2 * positon - 1;
            //    else
            //        positon = 2 * positon;
            //    if (i != positon)
            //    {
            //        if (i <= 24)
            //        {
            //            SmallScreenX.Instance.SendDeptName(null, i);
            //            SmallScreenX.Instance.SendFinishState(null, DeptFinishState.Unfinished, i);
            //            SmallScreenX.Instance.SendFullBox(null, false, i);
            //            SmallScreenX.Instance.SendSortQty(null, 0, i);
            //        }
            //        else
            //        {
            //            SmallScreenD.Instance.SendDeptName(null, i);
            //            SmallScreenD.Instance.SendFinishState(null, DeptFinishState.Unfinished, i);
            //            SmallScreenD.Instance.SendFullBox(null, false, i);
            //            SmallScreenD.Instance.SendSortQty(null, 0, i);
            //        }
            //    }
            //}
            
        }
        
        public static byte[] CRCCalc(byte[] data)  //[]
        {
            //1 初始化一个16位的寄存器地址 用作初始值
            int crc = 0xffff;
 
            //2 遍历数据字节
            for(int i = 0; i < data.Length; i++)
            {
                //3将数据字节与寄存器异或
                crc = crc ^ data[i];
                //4对寄存器进行8次迭代，每一次迭代将寄存器右移一位
                for(int j = 0; j < 8; j++)
                {
                    int temp;
                    temp = crc & 1;
                    crc = crc >> 1;//每一次迭代将寄存器右移一位
                    crc = crc & 0x7fff;
                    //5 如果最低位位1，将寄存器与生成多项式0x8005异或，否则只进行右移操作
                    if (temp == 1)
                    {
                        crc = crc ^ 0xa001;
                    }
                    crc = crc & 0xffff;
 
                }
            }
            byte[] crc16 = new byte[2];// crc寄存器的高低为进行互换
            crc16[0] =(byte)((crc>>8) & 0xff); //crc寄存器高八位变成了八低位
            crc16[1] = (byte)(crc & 0xff);// crc寄存器低八位变成了高低位
            return crc16;
        }

        /// <summary>
        /// CRC校验，参数为空格或逗号间隔的字符串
        /// </summary>
        /// <param name="data">校验数据，逗号或空格间隔的16进制字符串(带有0x或0X也可以),逗号与空格不能混用</param>
        /// <returns>字节0是高8位，字节1是低8位</returns>
        ///"01 03 00 03 00 01"
        public static byte[] CRCCalc(string data)
        {
            //分隔符是空格还是逗号进行分类，并去除输入字符串中的多余空格
            IEnumerable<string> datac = data.Contains(",") ? data.Replace(" ", "").Replace("0x", "").Replace("0X", "").Trim().Split(',') : data.Replace("0x", "").Replace("0X", "").Split(' ').ToList().Where(u => u != "");
            List<byte> bytedata = new List<byte>();
            foreach (string str in datac)
            {
                bytedata.Add(byte.Parse(str, System.Globalization.NumberStyles.AllowHexSpecifier));
            }
            byte[] crcbuf = bytedata.ToArray();
            //crc计算赋初始值
            return CRCCalc(crcbuf);
        }

        /// <summary>
        ///  CRC校验，截取data中的一段进行CRC16校验
        /// </summary>
        /// <param name="data">校验数据，字节数组</param>
        /// <param name="offset">从头开始偏移几个byte</param>
        /// <param name="length">偏移后取几个字节byte</param>
        /// <returns>字节0是高8位，字节1是低8位</returns>
        public static byte[] CRCCalc(byte[] data, int offset, int length)
        {
            byte[] Tdata = data.Skip(offset).Take(length).ToArray();
            return CRCCalc(Tdata);
        }
       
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
            strBody +=  hexString + " B1 10 00 00 ";
            strBody += "00 01 ";//科室位置
            string strCRC=" B1 10 " + hexString + " ";
            strCRC+= "00 01 ";//科室位置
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
            strBody +=  " FF FC FF FF";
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
                    SerialLog.Info("小屏发送异常:" + ex.Source + ex.Message);
                }
                //否则就发生死锁
                Thread.Sleep(time); //担心下位机处理不过来。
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
                SerialLog.Info("小屏串口打开失败");
               // LogManager.Instance.MainLog.Error("小屏串口打开失败");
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
