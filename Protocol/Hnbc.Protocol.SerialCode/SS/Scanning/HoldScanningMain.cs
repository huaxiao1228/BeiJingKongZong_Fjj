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
    /// 手持扫描抢设备处理
    /// </summary>
    public class HoldScanningMain
    {
        /// <summary>
        /// 扫描抢打开状态
        /// </summary>
        public ScanningOpenClosed OnScanningOpenClosed;

        /// <summary>
        /// 扫描抢扫到数据返回事件
        /// </summary>
        public ScanningEventArgs OnScanningEventArgs;


        private static HoldScanningMain instance;
        private static object _lock = new object();
        /// <summary>
        /// 单例模式
        /// </summary>
        public static HoldScanningMain Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new HoldScanningMain();
                        }
                    }
                }
                return instance;
            }
        }

        private Thread thread = null;
        public HoldScanningMain()
        {
            thread = new Thread(QueueReceiveCode);
            thread.IsBackground = true;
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
        public string PortName { set; get; }


        /// <summary>
        /// 串口是否打开
        /// </summary>
        public bool IsOpen { set; get; }

        public SerialPort comm = new SerialPort();
        /// <summary>
        /// 串口开启
        /// </summary>
        public void Start()
        {
            thread.Start();

            comm.DataReceived += comm_DataReceived;
            //comm.ErrorReceived += comm_ErrorReceived;
            comm.PortName = PortName;
            comm.BaudRate = BaudRate;
            //comm.DtrEnable = DtrEnable;

            comm.RtsEnable = true;
            comm.DataBits = 8;
            comm.Parity = Parity.None;
            comm.StopBits = StopBits.One;
            comm.DtrEnable = true;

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

        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Stop()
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


        /// <summary>
        /// 条码队列
        /// </summary>
        private Queue ByteRest = Queue.Synchronized(new Queue());
        /// <summary>
        /// 事件返回
        /// </summary>
        void comm_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(50);
            SerialPort comm = sender as SerialPort;
            int i = (sender as SerialPort).BytesToRead;
            byte[] buf = new byte[i];
            comm.Read(buf, 0, i);

            //1，基恩士(价格太高，弃用)
            // string barCode = Encoding.Default.GetString(buf).Replace("[", "").Replace("]", "");

            //2、Datalogic
            string barCode = Encoding.ASCII.GetString(buf);
            //条码不能是空字符串，且长度大于5（根据实际情况而定）
            if (!string.IsNullOrEmpty(barCode) && barCode.Length > 5)
            {
                ReceiveCode receive = new ReceiveCode();
                receive.ReviceBytes = buf;
                receive.SerialPort = comm;
                receive.BarCode = barCode;
                //加入队列
                ByteRest.Enqueue(receive);
            }

        }



        /// <summary>
        /// 线程执行
        /// </summary>
        private void QueueReceiveCode()
        {
            while (true)
            {
                try
                {
                    ReceiveCode receive = ByteRest.Count > 0 ? (ReceiveCode)ByteRest.Dequeue() : null;
                    if (receive != null)
                    {

                        if (OnScanningEventArgs != null)
                        {
                            OnScanningEventArgs(this, receive);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ;
                }
                //否则就发生死锁
                Thread.Sleep(10);
            }
        }





    }
}
