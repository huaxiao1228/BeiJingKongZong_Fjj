using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using Hnbc.Tools.Serial;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Timers;

namespace Hnbc.Protocol.SerialCode.SS
{    /// <summary>
    /// 串口协议启动解析类，为静态或者单例模式类
    /// 所有的事件都采用委托，不采用事件操作
    /// 主要防止注册多个事件，导致数据重复
    /// </summary>
    public class SerialAgrMian
    {
        /// <summary>
        /// 设备初始化，返回信息委托
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public InitializeUnitEventArgs OnInitializeUnitEventArgs;
        /// <summary>
        /// 分拣，返回信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public SortingEventArgs OnSortingEventArgs;
        /// <summary>
        /// （主动上报）设置药箱返回信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public SetBoxNoEventArgs OnSetBoxNoEventArgs;
        /// <summary>
        /// 复位信息，返回
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public ResetPositonEventArgs OnResetPositonEventArgs;
        /// <summary>
        /// 设备启动关闭，返回信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public ConveyorBeltStartSotpEventArgs OnConveyorBeltStartSotpEventArgs;
        /// <summary>
        /// 设备故障信息，返回
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public DeviceErrorEventArgs OnDeviceErrorEventArgs;
        /// <summary>
        /// 标定信息返回
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public CalibratedEventArgs OnCalibratedEventArgs;

        /// <summary>
        /// 读取模组信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public ReadUnitEventArgs OnReadUnitEventArgs;



        /// <summary>
        /// 此委托不受任何指令支配，他接受所有的协议上传，
        /// 到主界面用于记录日志，和显示状态栏。
        /// 表示所有的全局的委托。
        /// </summary>
        /// <param name="sender">this</param>
        /// <param name="args">协议返回参数</param>
        public EveryALLEventArgs OnEveryALLEventArgs;
        /// <summary>
        /// 串口打开时候 事件 是否打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="status"></param>
        public OpenSerialEventArgs OnOpenSerialEventArgs;
        /// <summary>
        /// 串口数据日志类型
        /// </summary>
        public Logger SerialLog { set; get; }

        public Logger SendLog { set; get; }
        /// <summary>
        /// 串口服务类
        /// </summary>
        private SerialPortService SerialPortService;
        private static SerialAgrMian instance;
        private static object _lock = new object();
        /// <summary>
        /// 单例模式
        /// </summary>
        public static SerialAgrMian Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new SerialAgrMian();
                        }
                    }
                }
                return instance;
            }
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
        private string portName = "COM10"; //默认值
        /// <summary>
        /// COM口
        /// </summary>
        public string PortName
        {
            get { return portName; }
            set { portName = value; }
        }
        /// <summary>
        /// 串口是否打开
        /// </summary>
        public bool IsOpen { set; get; }
        System.Timers.Timer timer = null;
        Thread thread;
        /// <summary>
        /// 串口开启
        /// </summary>
        public void Start()
        {
            /// <summary>
            /// 串口数据日志类型
            /// </summary>
            SerialLog = new Logger(@"\log", "SerialPort", true, (uint)Logger.Level.All);
            SerialLog.Start();

            /// <summary>
            /// 串口数据日志类型
            /// </summary>
            SendLog = new Logger(@"\log", "SendLog", true, (uint)Logger.Level.All);
            SendLog.Start();

            SerialPortService = new SerialPortService();
            SerialPortService.Agreement = new Agreement(7, 0xFA); //如果此参数为null,则 数据为原始数据
            SerialPortService.BaudRate = BaudRate;
            SerialPortService.PortName = PortName;
            SerialPortService.DtrEnable = false;
            SerialPortService.OnOpenClose += new SerialOpenClosedEvent(SerialPortService_OnOpenClose);
            SerialPortService.OnSerialRevice += new SerialReviceEventArgsEvent(SerialPortService_OnSerialRevice);
            SerialPortService.Start();
            IsOpen = SerialPortService.IsOpend;
            //发送对列线程
            //thread = new Thread(QueueSendPro);
            //// thread.
            //thread.IsBackground = true;
            //thread.Start();

            //启动下位机无响应定时扫描器 
            //timer = new System.Timers.Timer(1000);
            //timer.Elapsed += OnRespondTimedEvent;
            //timer.Start();
        }
        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Stop()
        {
            SerialPortService.Stop();
        }

        /// <summary>
        /// 发送对列
        /// </summary>
        private Queue SendProQueue = Queue.Synchronized(new Queue());
        /// <summary>
        /// 发送指令装入对列
        /// </summary>
        /// <param name="sendProtocol"></param>
        public void AddSendQueue(SendProtocol sendProtocol)
        {
            try
            {
                if (sendProtocol != null)
                {
                    SerialPortService.Send(sendProtocol.ContentByte);
                    SerialLog.Info("发送指令:" + sendProtocol.Content);
                }
            }
            catch (Exception ex)
            {
                SerialLog.Info("发送异常:" + ex.Source + ex.Message);
            }
        }

        public AutoResetEvent autoResetEvent = new AutoResetEvent(true);
        /// <summary>
        /// 线程执行
        /// </summary>
        private void QueueSendPro()
        {
            while (true)
            {
                try
                {
                    autoResetEvent.WaitOne();
                    SendProtocol sendProtocol = SendProQueue.Count > 0 ? (SendProtocol)SendProQueue.Dequeue() : null;
                    if (sendProtocol != null)
                    {
                        if (sendProtocol.InstructionType == InstructionType.Sorting)
                        {
                            CommandRecord command = new CommandRecord();
                            command.Numer = sendProtocol.Numer;
                            command.Protocol = sendProtocol;
                            command.RepeatCount = 3;
                            command.CurrentTime = DateTime.Now;
                            //SendLog.Info(Index +":"+ sendProtocol.Content);
                            //Index++;
                            // DicCommandRecord.Add(sendProtocol.Numer, command);
                        }
                        SerialPortService.Send(sendProtocol.ContentByte);
                        SerialLog.Info("发送指令:" + sendProtocol.Content);
                    }
                }
                catch (Exception ex)
                {
                    SerialLog.Info("发送异常:" + ex.Source + ex.Message);
                }

                //否则就发生死锁
                //Thread.Sleep(10); //暂时定位200，担心下位机处理不过来。
                 Console.WriteLine("QueueSendPro:" + DateTime.Now);
            }
        }
        /// <summary>
        /// 检查校验码是否一致
        /// </summary>
        /// <param name="byterevice"></param>
        /// <returns></returns>
        bool CalcationReceiveData(byte[] byterevice)
        {
            //接收到的校验码
            byte CheckData = byterevice[4];
            //接收到消息体计算后的检验码
            byte buff = byterevice.CalcationCheckout(7);

            if (CheckData == buff)
            {
                return true;
            }
            return false;
        }

        public int LastSerialNumber = -1;
        private string ElecIdKey = string.Empty;
        public string ElecId = string.Empty;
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

                byte[] byterevice = args.ReviceBytes;
                //Hex 16进制 字符串
                string byteHexStr = args.ReviceString;

                if ((int)byterevice[6] <= 0)
                {
                    SerialLog.Info("回复确认:" + byteHexStr);
                    return;
                }
                if (CalcationReceiveData(byterevice))
                {
                    ReceiveProtocol receivePro = new ReceiveProtocol();

                    receivePro.ReviceBytes = byterevice;
                    receivePro.ReviceHexString = byteHexStr;
                    //流水号
                    receivePro.SerialNumber = Convert.ToInt32(byterevice[2]);
                    //命令类型
                    receivePro.InstructionType = (InstructionType)Convert.ToInt32(byterevice[3]);
                    receivePro.Calcation = byterevice[4].ToString();
                    receivePro.Status = byterevice[5];
                    receivePro.DataLength = (int)byterevice[6];
                    receivePro.Positon = byterevice[7].ToString();

                    SerialLog.Info("回复指令:" + byteHexStr + " ");
                    //收到消息之后需要做出应答
                    SendReceiveResult(receivePro);

                    if (LastSerialNumber == receivePro.SerialNumber)
                    {
                        //重复数据过滤掉
                        return;
                    }
                    //LastSerialNumber = receivePro.SerialNumber;

                    switch (receivePro.InstructionType)
                    {
                        //初始化回复
                        case InstructionType.InitializeUnit:
                            receivePro.ReceiveUint = new ReceiveUint();
                            receivePro.ReceiveUint.LeftBasketNo = Convert.ToInt32(byterevice[8]);

                            if (Convert.ToInt32(byterevice[9].ToString()) > 127)
                            {
                                receivePro.ReceiveUint.LeftStatus = (DrawerStatus)Convert.ToInt32(byterevice[9].ToString());
                                receivePro.ReceiveUint.LeftBasketQty = 0;
                            }
                            else
                            {
                                receivePro.ReceiveUint.LeftStatus = DrawerStatus.MSG_STATUS_OK; 
                                receivePro.ReceiveUint.LeftBasketQty = Convert.ToInt32(byterevice[9].ToString());
                            }
                            receivePro.ReceiveUint.RigthBasketNo = Convert.ToInt32(byterevice[10]);
                            if (Convert.ToInt32(byterevice[11].ToString()) > 127)
                            {
                                receivePro.ReceiveUint.RigthStatus = (DrawerStatus)Convert.ToInt32(byterevice[11].ToString());
                                receivePro.ReceiveUint.RigthBasketQty = 0;
                            }
                            else
                            {
                                receivePro.ReceiveUint.RigthStatus = DrawerStatus.MSG_STATUS_OK;
                                receivePro.ReceiveUint.RigthBasketQty = Convert.ToInt32(byterevice[11].ToString());
                            }

                            receivePro.ReceiveUint.UintStatus = (UintStatus)byterevice[12];
                            if (OnInitializeUnitEventArgs != null)
                            {
                                OnInitializeUnitEventArgs(this, receivePro);
                            }
                            break;

                        //分拣回复
                        case InstructionType.Sorting:
                            receivePro.ReceiveSorting = new ReceiveSorting();
                            receivePro.ReceiveSorting.BasketNo = Convert.ToInt32(byterevice[8]);
                            receivePro.ReceiveSorting.DrawerStatus = (DrawerStatus)byterevice[9];
                            string sn = byterevice[10].ToString("X2") + byterevice[11].ToString("X2");

                            receivePro.ReceiveSorting.BagNo = Convert.ToInt32(byterevice[11]);
                            receivePro.ReceiveSorting.Qty = Convert.ToInt32(byterevice[12]);

                            if (receivePro.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_STATUS_SORTINGPROCESS)
                            {
                                byte Number = Convert.ToByte(receivePro.SerialNumber);
                                DicCommandRecord.Remove(Number);
                            }

                            if (OnSortingEventArgs != null)
                            {
                                OnSortingEventArgs(this, receivePro);
                            }

                            if (receivePro.ReceiveSorting.DrawerStatus == DrawerStatus.MSG_STATUS_OK)
                            {
                                LastSerialNumber = receivePro.SerialNumber;
                            }
                            break;

                        //设置箱子号（注：篮子放入时，主动上报的篮子号信息）
                        case InstructionType.SetBoxNo:
                            receivePro.ReceiveSetBasketNo = new ReceiveSetBasketNo();
                            receivePro.ReceiveSetBasketNo.LeftBasketNo = Convert.ToInt32(byterevice[8]);
                            receivePro.ReceiveSetBasketNo.LeftStatus = (BasketNoStatus)byterevice[9];
                            receivePro.ReceiveSetBasketNo.RigthBasketNo = Convert.ToInt32(byterevice[10]);
                            receivePro.ReceiveSetBasketNo.RigthStatus = (BasketNoStatus)byterevice[8];

                            if (OnSetBoxNoEventArgs != null)
                            {
                                OnSetBoxNoEventArgs(this, receivePro);
                            }
                            break;
                        //复位信息
                        case InstructionType.ResetPositon:
                            receivePro.Status = byterevice[8]; //好像没什么卵用，先预留
                            receivePro.DrawerStatus = (DrawerStatus)byterevice[9];
                            if (OnResetPositonEventArgs != null)
                            {
                                OnResetPositonEventArgs(this, receivePro);
                            }
                            break;


                        //设备启动信息
                        case InstructionType.ConveyorBeltStartSotp:
                            receivePro.StartStop = (StartStop)Convert.ToInt32(byterevice[8]);

                            SendProQueue.Clear();
                            DicCommandRecord.Clear();

                            if (OnConveyorBeltStartSotpEventArgs != null)
                            {
                                OnConveyorBeltStartSotpEventArgs(this, receivePro);
                            }

                            break;
                        //设备故障信息
                        case InstructionType.DeviceError:
                            receivePro.DrawerStatus = (DrawerStatus)byterevice[9];
                            if (OnDeviceErrorEventArgs != null)
                            {
                                OnDeviceErrorEventArgs(this, receivePro);
                            }
                            break;
                        //标定信息
                        case InstructionType.Calibrated:
                            receivePro.DrawerStatus = (DrawerStatus)byterevice[8];
                            if (OnCalibratedEventArgs != null)
                            {
                                OnCalibratedEventArgs(this, receivePro);
                            }
                            break;
                        //读取模组屏蔽
                        case InstructionType.ReadUnit:
                            if (OnReadUnitEventArgs != null)
                            {
                                OnReadUnitEventArgs(this, receivePro);
                            }
                            break;
                    }
                    if (OnEveryALLEventArgs != null)
                    {
                        OnEveryALLEventArgs(this, receivePro);
                    }
                }
            }

            //3、串口中代码异常错误
            if (args.EventType == EventType.SerialServiceError)
            {
                SerialLog.Info(args.ExceptionEventArgs.Exception.Message + " " + args.ExceptionEventArgs.Exception.StackTrace);
                //记录日志即可
            }
        }

        public void SerialPortService_OnOpenClose(object sender, OpenCloseEventArgs args)
        {
            if (OnOpenSerialEventArgs != null)
                OnOpenSerialEventArgs(this, args.IsOpen);
        }



        private void SendReceiveResult(ReceiveProtocol receivePro)
        {
            byte[] buff = new byte[7];
            buff[0] = 0xFA; //协议头
            buff[1] = 0xF5; //协议头
            buff[2] = Convert.ToByte(receivePro.SerialNumber);   //流水号
            buff[3] = Convert.ToByte(receivePro.InstructionType); //指令类型
            buff[4] = 0x00;//校验位置
            buff[5] = 0xFF;//命令接受无无误 （运行状态）
            buff[6] = 0x00;//长度
            SerialPortService.Send(buff);

            SerialLog.Info("发送应答:" + ConvertUtil.ByteToHexStr(buff));
        }



        private int index = 128;
        /// <summary>
        /// 流水号
        /// </summary>
        public byte GetNumer()
        {

            if (index >= 255)
            {
                index = 128;
            }
            index++;
            return Convert.ToByte(index);
        }


        private void OnRespondTimedEvent(Object source, ElapsedEventArgs e)
        {
            Console.WriteLine(thread.ThreadState.ToString() + "  SendProQueue.Count " + SendProQueue.Count);


            if (thread.ThreadState != ThreadState.Running)
            {
            }
        }

        /// <summary>
        /// 超时机制
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        //private void OnRespondTimedEvent(Object source, ElapsedEventArgs e)
        //{
        //    ///如果超过300毫秒，需要重新发送
        //    List<CommandRecord> record = DicCommandRecord.Values.Where(p => (e.SignalTime - p.CurrentTime).TotalMilliseconds > 1500).ToList();
        //    if (record.Count > 0)
        //    {
        //        foreach (CommandRecord cmd in record)
        //        {
        //            if (cmd.RepeatCount < 4 && cmd.RepeatCount > 0)
        //            {
        //                SerialPortService.Send(cmd.Protocol.ContentByte);
        //                cmd.CurrentTime = DateTime.Now; //重新计时
        //                cmd.RepeatCount--;
        //            }
        //            //重发次数已经到
        //            if (cmd.RepeatCount <= 0)
        //            {
        //                DicCommandRecord.Remove(cmd.Numer);
        //            }
        //        }
        //    }
        //}




        /// <summary>
        /// 需要重发的数据
        /// </summary>
        public Dictionary<int, CommandRecord> DicCommandRecord = new Dictionary<int, CommandRecord>();


        /// <summary>
        /// Repeat重复
        /// </summary>
        public class CommandRecord
        {
            /// <summary>
            /// 流水号
            /// </summary>
            public byte Numer { get; set; }
            /// <summary>
            /// 发送时的时间
            /// </summary>
            public DateTime CurrentTime { get; set; }
            /// <summary>
            /// 命令内容
            /// </summary>
            public SendProtocol Protocol { get; set; }
            /// <summary>
            /// 重发次数
            /// </summary>
            public int RepeatCount { get; set; }
        }
    }
}

