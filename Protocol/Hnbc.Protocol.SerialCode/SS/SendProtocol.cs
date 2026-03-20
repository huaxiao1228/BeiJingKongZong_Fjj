using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Protocol.SerialCode.SS
{
    public class SendProtocol
    {
        public SendProtocol()
        {
            Numer = SerialAgrMian.Instance.GetNumer();
        }

        public byte Numer { get; set; }
        private string content;
        /// <summary>
        /// 发送指令内容
        /// 用于打印
        /// </summary>
        public string Content
        {
            get { return content; }
            set { content = value; }
        }


        private byte[] contentByte;
        /// <summary>
        /// 协议类容数组
        /// </summary>
        public byte[] ContentByte
        {
            get
            {
                try
                {


                    switch (InstructionType)
                    {
                        //初始化
                        case InstructionType.InitializeUnit:

                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] = Numer;                                    //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = 0x06;                                     //内容长度  
                            contentByte[7] = Convert.ToByte(Positon);                  //位置
                            contentByte[8] = Convert.ToByte(BasketUint.BoxMaxNum);     //药蓝最大值                                //送蓝标志
                            contentByte[9] = Convert.ToByte(BasketUint.BoxMaxNum);     //药蓝最大值                           //预留窗口
                            contentByte[10] = Convert.ToByte(BasketUint.UintType);     //体积与数量 
                            contentByte[11] = 0x00;
                            contentByte[12] = 0x00;


                            break;
                        //分拣
                        case InstructionType.Sorting:
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] =Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = Convert.ToByte(Positon);                  //位置                                 
                            contentByte[8] = Convert.ToByte(BasketNo);                 //篮子号                               
                            contentByte[9] = Convert.ToByte(BagSize);                  //药袋的大小             
                            contentByte[10] = Convert.ToByte(BagNo);                    //药袋编号（最后两位）


                            byte[] tempbytes = BitConverter.GetBytes(SizeLengthChange); //本函数返回字节长度为4，只需要取两位；
                            contentByte[11] = tempbytes[1];
                            contentByte[12] = tempbytes[0];
                            break;

                        //LED亮灯
                        case InstructionType.LEDTwinkle:
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] = Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = Convert.ToByte(Positon);                  //位置  
                            switch (LightType)
                            {
                                case LightType.ALLCLose:
                                    contentByte[8] = Convert.ToByte(0);                     //左右都关闭                                           
                                    contentByte[9] = Convert.ToByte(0);                     //左右都关闭   
                                    break;
                                case LightType.ALLOpen: //全开
                                    contentByte[8] = Convert.ToByte(1);
                                    contentByte[9] = Convert.ToByte(1);
                                    break;
                                case LightType.Left:    //左开右关闭
                                    contentByte[8] = Convert.ToByte(1);
                                    contentByte[9] = Convert.ToByte(0);
                                    break;
                                case LightType.Right:  //左关又开
                                    contentByte[8] = Convert.ToByte(0);
                                    contentByte[9] = Convert.ToByte(1);
                                    break;
                            }
                            contentByte[10] = 0x00;
                            contentByte[11] = 0x00;
                            contentByte[12] = 0x00;
                            break;

                        //设备启动与关闭
                        case InstructionType.ConveyorBeltStartSotp: //设备启动与停止
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] = Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = 0x00;                                     //预留（）

                            if (StartStop == StartStop.Start)
                            {
                                contentByte[8] = 0x01;                                     //01启动 00停止
                                contentByte[9] = 0x01;                                     //01堵料检测 00关闭堵料检测(固定为01任何时候都需要堵料检测)
                            }
                            else
                            {
                                contentByte[8] = 0x00;                                     //01启动 00停止
                                contentByte[9] = 0x00;                                     //01堵料检测 00关闭堵料检测
                            }
                            contentByte[10] = 0x00;                                    //预留
                            contentByte[11] = 0x00;                                    //预留
                            contentByte[12] = 0x00;                                    //预留
                            break;
                        case InstructionType.Calibrated: // 设备启动三圈测距，标定
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] = Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = 0x00;                                     //预留（）
                            contentByte[8] = 0x01;                                     //01暂时不知（老版本固定的）
                            contentByte[9] = 0x01;                                     //01暂时不知（老版本固定的）
                            contentByte[10] = 0x00;                                    //预留
                            contentByte[11] = 0x00;                                    //预留
                            contentByte[12] = 0x00;
                            break;

                        case InstructionType.ResetPositon:
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] = Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = Convert.ToByte(Positon);                  //位置  
                            contentByte[8] = 0x02;                                     //0:清除数据复位，1:保留数据复位，2:不复位，只清除数据，固定写死，由于老版本固定为2，估计0与1用不上
                            contentByte[9] = 0x00;                                     //预留
                            contentByte[10] = 0x00;                                    //预留
                            contentByte[11] = 0x00;                                    //预留
                            contentByte[12] = 0x00;
                            break;


                        case InstructionType.ShieldUnit:
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] = Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = Convert.ToByte(Positon);                  //位置 25 -32 
                            contentByte[8] = ShieldUnitByte[3];                                     //预留 17-24
                            contentByte[9] = ShieldUnitByte[2];                                     //预留 9-16
                            contentByte[10] = ShieldUnitByte[1];                                    //预留 1-8
                            contentByte[11] = ShieldUnitByte[0];                                    //预留
                            contentByte[12] = 0x00;
                            break;

                        case InstructionType.ReadUnit:
                            contentByte = new byte[13];
                            contentByte[0] = HeadFrist;                                //协议头
                            contentByte[1] = HeadSecond;                               //协议头
                            contentByte[2] =Numer;        //流水号码                             
                            contentByte[3] = Convert.ToByte(InstructionType);          //命令类型  
                            contentByte[4] = 0x00;                                     //校验码
                            contentByte[5] = 0x00;                                     //运行状态 
                            contentByte[6] = Convert.ToByte(6);                        //内容长度 
                            contentByte[7] = Convert.ToByte(Positon);                         //位置 25 -32 
                            contentByte[8] = 0x00;                                            //预留 17-24
                            contentByte[9] = 0x00;                                            //预留 9-16
                            contentByte[10] = 0x00;                                           //预留 1-8
                            contentByte[11] = 0x00;                                           //预留
                            contentByte[12] = 0x00;
                            break;
                        case InstructionType.BoxComplete:
                            this.contentByte = new byte[13];
                            this.contentByte[0] = this.HeadFrist;
                            this.contentByte[1] = this.HeadSecond;
                            this.contentByte[2] = this.Numer;
                            this.contentByte[3] = Convert.ToByte((object)InstructionType);
                            this.contentByte[4] = (byte)0;
                            this.contentByte[5] = (byte)0;
                            this.contentByte[6] = Convert.ToByte(6);
                            this.contentByte[7] = Convert.ToByte(Positon);
                            switch (this.LightType)
                            {
                                case LightType.Left:
                                    this.contentByte[8] = Convert.ToByte(1);
                                    this.contentByte[9] = Convert.ToByte(0);
                                    this.contentByte[10] = Convert.ToByte(CurrentQty);
                                    this.contentByte[11] = Convert.ToByte(0);
                                    break;
                                case LightType.Right:
                                    this.contentByte[8] = Convert.ToByte(0);
                                    this.contentByte[9] = Convert.ToByte(1);
                                    this.contentByte[10] = Convert.ToByte(0);
                                    this.contentByte[11] = Convert.ToByte(CurrentQty);
                                    break;
                            }
                            this.contentByte[12] = (byte)0;
                            break;
                    }

                    contentByte[4] = contentByte.CalcationCheckout(7);//效验码从第7位开始

                    //判断，用于打印用的字符串
                    if (Content == null || Content == "")
                    {
                        Content = ConvertUtil.ByteToHexStr(contentByte);
                    }
                    return contentByte;
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
            set
            {
                contentByte = value;
            }
        }

        /// <summary>
        /// 协议头一
        /// </summary>
        private byte HeadFrist = 0xFA;

        /// <summary>
        /// 协议头二
        /// </summary>
        private byte HeadSecond = 0xF5;

        private InstructionType instructionType;
        /// <summary>
        /// 指令类型
        /// </summary>
        public InstructionType InstructionType
        {
            get { return instructionType; }
            set { instructionType = value; }
        }

        /// <summary>
        /// 位置
        /// </summary>
        public string Positon { get; set; }
        /// <summary>
        /// 篮子号（RFID号码）
        /// </summary>
        public string BasketNo { set; get; }

        /// <summary>
        /// 亮灯类型
        /// 总计四种
        /// 0 左闪烁关闭	0 右闪烁关闭	
        /// 1 左闪烁开启	1 右闪烁开启	
        /// ##左边开右边关；右边开左边关；全开；全关
        /// 
        /// </summary>
        public LightType LightType { set; get; }

        /// <summary>
        /// 0:清除数据复位
        /// 1:保留数据复位
        /// 2:不复位，只清除数据
        /// </summary>
        public RestType RestType { set; get; }

        /// <summary>
        /// 设置权重值，
        /// 权重信息
        /// </summary>
        public BasketUint BasketUint { set; get; }

        /// <summary>
        /// 设备启动与关闭
        /// </summary>
        public StartStop StartStop { set; get; }

        /// <summary>
        /// 药袋大小对应关系
        /// 0、50ML 对应的药袋长度
        /// 1、100ML对应的药袋长度
        /// 2、250ML对应的药袋长度
        /// 3、500ML对应的药袋长度
        /// </summary>
        public int BagSize { set; get; }

        /// <summary>
        /// 输液袋流水号
        /// 目前只能截取条码最后两位
        /// </summary>
        public int BagNo { get; set; }

        /// <summary>
        /// 长度可变化值
        /// 发送分拣指令时需要，将两个字节传入
        /// </summary>
        public int SizeLengthChange { set; get; }

        /// <summary>
        /// 屏蔽单元模组的信息数组
        /// 只有在屏蔽单元模组时候使用，其他地方不用
        /// </summary>
        public byte[] ShieldUnitByte { set; get; }
        public int CurrentQty { set; get; }
       
    }
    /// <summary>
    /// 权重信息
    /// </summary>
    public class BasketUint
    {
        /// <summary>
        /// 药篮的最大容量（体积，药袋数量）
        /// </summary>
        public int BoxMaxNum { set; get; }
        /// <summary>
        /// 权重类型
        /// 体积与数量
        /// </summary>
        public UintType UintType { set; get; }
    }




}

