using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using Hnbc.Tools.Serial;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;

namespace Hnbc.Protocol.SerialCode.SS
{
    /// <summary>
    /// 扫描抢串口事件
    /// </summary>
    public class ScanningMain
    {

        /// <summary>
        /// 扫描抢打开状态
        /// </summary>
        public ScanningOpenClosed OnScanningOpenClosed;

        /// <summary>
        /// 扫描抢扫到数据返回事件
        /// </summary>
        public ScanningEventArgs OnScanningEventArgs;
        //  public event ScanningEventArgs OnScanningEventArgs;
        /// <summary>
        /// 串口数据日志类型
        /// </summary>
        public Logger ScanningLog { set; get; }

        private static ScanningMain instance;
        private static object _lock = new object();
        /// <summary>
        /// 单例模式
        /// </summary>
        public static ScanningMain Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new ScanningMain();
                        }
                    }
                }
                return instance;
            }
        }

        private Thread thread = null;
        public ScanningMain()
        {
            thread = new Thread(QueueReceiveCode);
            thread.IsBackground = true;
            //开启线程，等待数据
            thread.Start();
            /// <summary>
            /// 串口数据日志类型
            /// </summary>
            ScanningLog = new Logger(@"\log", "ScanningLog", true, (uint)Logger.Level.All);
            ScanningLog.Start();
        }


        private int baudRate = 9600;//默认值
        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate
        {
            get { return baudRate; }
            set { baudRate = value; }
        }

        /// <summary>
        /// COM
        /// </summary>
        public string[] PortNames { set; get; }

        /// <summary>
        /// 类型
        /// </summary>
        public string BarScanningType { set; get; }
        /// <summary>
        /// 串口是否打开
        /// </summary>
        public bool IsOpen { set; get; }

        public List<SerialPort> SerialPortList = new List<SerialPort>();
        /// <summary>
        /// 串口开启
        /// </summary>
        public void Start()
        {
            //单扫描枪
            if (PortNames.Length == 1)
            {
                foreach (string comName in PortNames)
                {
                    SerialPort comm = new SerialPort();
                    switch (BarScanningType)
                    {
                        case "1":
                            comm.DataReceived += comm_DataReceivedJES;
                            break;
                        case "2":
                            comm.DataReceived += comm_DataReceivedHK;
                            break;
                        default:
                            comm.DataReceived += comm_DataReceivedJES;
                            break;
                    }
                    //comm.ErrorReceived += comm_ErrorReceived;

                    comm.PortName = comName;
                    comm.BaudRate = BaudRate;
                    //comm.DtrEnable = DtrEnable;

                    comm.RtsEnable = true;
                    comm.DataBits = 8;
                    comm.Parity = Parity.None;
                    comm.StopBits = StopBits.One;
                    comm.DtrEnable = true;

                    //加入集合，便于下一步操作
                    SerialPortList.Add(comm);

                    try
                    {
                        comm.Open();

                        if (OnScanningOpenClosed != null)
                        {
                            OnScanningOpenClosed(true);
                        }
                    }
                    catch (Exception ex)
                    {
                        //打开失败了
                        if (OnScanningOpenClosed != null)
                        {
                            OnScanningOpenClosed(false);
                        }
                    }
                }
            }
            //双扫描枪
            if (PortNames.Length == 2)
            {
                for (int i = 0; i < PortNames.Length; i++)
                {
                    SerialPort comm = new SerialPort();
                    //第一个扫描枪返回事件
                    if (i == 0)
                    {
                        comm.DataReceived += comm_DataReceivedX1;
                    }
                    else
                    {
                        comm.DataReceived += comm_DataReceivedX2;
                    }
                    comm.PortName = PortNames[i];
                    comm.BaudRate = BaudRate;
                    //comm.DtrEnable = DtrEnable;
                    comm.RtsEnable = true;
                    comm.DataBits = 8;
                    comm.Parity = Parity.None;
                    comm.StopBits = StopBits.One;
                    comm.DtrEnable = true;

                    //加入集合，便于下一步操作
                    SerialPortList.Add(comm);

                    try
                    {
                        comm.Open();

                        if (OnScanningOpenClosed != null)
                        {
                            OnScanningOpenClosed(true);
                        }
                    }
                    catch (Exception ex)
                    {
                        //打开失败了
                        if (OnScanningOpenClosed != null)
                        {
                            OnScanningOpenClosed(false);
                        }
                    }
                }
            }
        }
        public bool getIsOpen()
        {
            bool isOp = false;
            foreach (SerialPort comm in SerialPortList)
            {
                try
                {
                    isOp = comm.IsOpen;
                }
                catch (Exception ex)
                {
                   
                }
            }
            return isOp;
        }
        /// <summary>
        /// 检查串口是否关闭二次打开
        /// </summary>
        public void Open()
        {

            foreach (SerialPort comm in SerialPortList)
            {

                try
                {
                    if (comm.IsOpen == false)
                    {
                        comm.Open();
                    }
                    if (OnScanningOpenClosed != null)
                    {
                        OnScanningOpenClosed(true);
                    }

                }
                catch (Exception ex)
                {
                    ;
                }
            }
        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Close()
        {
            foreach (SerialPort comm in SerialPortList)
            {
                try
                {
                    if (comm.IsOpen)
                    {
                        comm.Close();
                    }
                    //打开失败了
                    if (OnScanningOpenClosed != null)
                    {
                        OnScanningOpenClosed(false);
                    }
                }
                catch (Exception ex)
                {
                    ;
                }
            }
        }

        public List<byte> buffer = new List<byte>(1024);
        /// <summary>
        /// 事件返回-基恩士
        /// </summary>
        void comm_DataReceivedJES(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort comm = sender as SerialPort;
            int i = (sender as SerialPort).BytesToRead;
            byte[] buf = new byte[i];
            comm.Read(buf, 0, i);

            foreach (var by in buf)
            {
                if (by == 0x5b)
                {
                    buffer.Add(by);
                }
                else if (by == 0x5d)
                {
                    buffer.Add(by);
                    //datalogic
                    // string barCode = Encoding.ASCII.GetString(buffer.ToArray());
                    //基恩士
                    string barCode = Encoding.Default.GetString(buffer.ToArray());
                    ByteRest.Enqueue(barCode);
                    buffer.Clear();
                }
                else
                {
                    buffer.Add(by);
                }
            }
        }

        /// <summary>
        /// 事件返回-海康
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void comm_DataReceivedHK(object sender, SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(50);
            SerialPort comm = sender as SerialPort;
            int i = (sender as SerialPort).BytesToRead;
            byte[] buf = new byte[i];
            comm.Read(buf, 0, i);
            string barCode = Encoding.ASCII.GetString(buf.ToArray());
            ByteRest.Enqueue(barCode);
            //ScanningLog.Info("解析 barCode:" + barCode+" 时间：" + DateTime.Now);
        }
        //是否发送过，状态标识位
        public bool IsSend = false;
        //双扫描枪资源锁
        public object locker = new object();
        /// <summary>
        /// 双扫描枪X1 扫描枪
        /// </summary>
        void comm_DataReceivedX1(object sender, SerialDataReceivedEventArgs e)
        {
            lock (locker)
            {
                Thread.Sleep(50);
                SerialPort comm = sender as SerialPort;
                int i = (sender as SerialPort).BytesToRead;
                byte[] buf = new byte[i];
                comm.Read(buf, 0, i);

                //如果发送过，则直接返回，不处理了。
                if (IsSend == true)
                {
                    IsSend = false;
                }
                else if (IsSend == false) //如果没发直接发送
                {
                    IsSend = true;
                    string barCode = Encoding.ASCII.GetString(buf);
                    ByteRest.Enqueue(barCode);
                }
            }
        }

        /// <summary>
        /// 双扫描枪X2 扫描枪
        /// </summary>
        void comm_DataReceivedX2(object sender, SerialDataReceivedEventArgs e)
        {
            lock (locker)
            {
                Thread.Sleep(50);
                SerialPort comm = sender as SerialPort;
                int i = (sender as SerialPort).BytesToRead;
                byte[] buf = new byte[i];
                comm.Read(buf, 0, i);

                //如果发送过，则直接返回，不处理了。
                if (IsSend == true)
                {
                    IsSend = false;
                }
                else if (IsSend == false) //如果没发直接发送
                {
                    IsSend = true;
                    string barCode = Encoding.ASCII.GetString(buf);
                    ByteRest.Enqueue(barCode);
                }
            }
        }

        int Index = 1;
        /// <summary>
        /// 条码队列
        /// </summary>
        private Queue ByteRest = Queue.Synchronized(new Queue());
        /// <summary>
        /// 线程执行
        /// </summary>
        private void QueueReceiveCode()
        {
            while (true)
            {
                try
                {
                    string barCode = ByteRest.Count > 0 ? (string)ByteRest.Dequeue() : null;
                    if (barCode != null)
                    {
                        if (OnScanningEventArgs != null)
                        {
                            //实例化数据
                            ReceiveCode receive = new ReceiveCode();
                            receive.ReviceBytes = null;
                            receive.SerialPort = null;
                            receive.BarCode = barCode;
                            ScanningLog.Info(Index + ":" + barCode);
                            Index++;
                            if (receive.BarCode.Contains("ERROR"))
                            {
                                receive.BarCode = "[##]";
                            }
                            OnScanningEventArgs(this, receive);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ScanningLog.Info("OnScanningEventArgs:" + ex.Message + ex.StackTrace);
                }
                //否则就发生死锁
                Thread.Sleep(10);
            }
        }
    }
}
