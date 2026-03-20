using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Protocol.SerialCode.SS
{
    /// <summary>
    /// 接收协议类型
    /// </summary>
    public class ReceiveProtocol
    {
        private InstructionType instructionType;
        /// <summary>
        /// 指令类型
        /// </summary>
        public InstructionType InstructionType
        {
            get { return instructionType; }
            set { instructionType = value; }
        }

        private byte[] reviceBytes;
        /// <summary>
        /// 二进制协议已经解析（原始协议）
        /// </summary>
        public byte[] ReviceBytes
        {
            get { return reviceBytes; }
            set { reviceBytes = value; }
        }

        /// <summary>
        /// Hex 16进制 字符串(原始协议)
        /// </summary>
        public string ReviceHexString { set; get; }

        /// <summary>
        /// 地址位置
        /// </summary>
        public string Positon { set; get; }
      
        /// <summary>
        /// 单元获取信息类
        /// </summary>
        public ReceiveUint ReceiveUint { set; get; }

        /// <summary>
        /// 分拣信息
        /// </summary>
        public ReceiveSorting ReceiveSorting {set;get; }

        /// <summary>
        /// 料想号返回信息
        /// </summary>
        public ReceiveSetBasketNo ReceiveSetBasketNo { set; get; }

        /// <summary>
        /// 设置启动状态
        /// </summary>
        public StartStop StartStop { set; get; }
     

        /// <summary>
        /// 流水号
        /// </summary>
        public int SerialNumber { get; set; }
        /// <summary>
        /// 校验码
        /// </summary>
        public string Calcation { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public byte Status { get; set; }

        public int DataLength { get; set; }

        /// <summary>
        /// 槽位状态
        /// </summary>
        public DrawerStatus DrawerStatus { get; set; }




    }

    public class ReceiveSetBasketNo
    {
        /// <summary>
        /// 左边箱子号
        /// </summary>
        public int LeftBasketNo { set; get; }

          /// <summary>
        ///  左边状态
        /// </summary>
        public   BasketNoStatus LeftStatus{set;get;}

        /// <summary>
        /// 右边箱子号
        /// </summary>
        public int RigthBasketNo { set; get; }

        /// <summary>
        /// 右边状态
        /// </summary>
        public   BasketNoStatus RigthStatus{set;get;}
    }



    /// <summary>
    /// 分拣回复信息
    /// </summary>
    public class ReceiveSorting 
    {
        /// <summary>
        /// 箱子号
        /// </summary>
        public int BasketNo { set; get; }
        /// <summary>
        /// MSG_ALARM_SORTINGFAIL =87 分拣失败，
        /// MSG_STATUS_OK =00  分拣OK
        /// </summary>
        public DrawerStatus DrawerStatus { set; get; }

        /// <summary>
        /// 料袋编号，没有实际什么卵用
        /// </summary>
        public int  BagNo { set; get; }
        /// <summary>
        /// 已分拣数（篮子拿出归零）
        /// </summary>
        public int Qty { set; get; }

    }


    /// <summary>
    /// 单元获取信息类
    /// </summary>
    public class ReceiveUint
    {
        /// <summary>
        /// 左边箱子号
        /// </summary>
        public int LeftBasketNo { set; get; }
        /// <summary>
        /// 左边药篮状态
        /// </summary>
        public DrawerStatus LeftStatus { set; get; }
        /// <summary>
        /// 左边数量
        /// </summary>
        public int LeftBasketQty { set; get; }
        /// <summary>
        /// 右边箱子号
        /// </summary>
        public int  RigthBasketNo { set; get; }
        /// <summary>
        /// 右边篮状态
        /// </summary>
        public DrawerStatus RigthStatus { set; get; }
        /// <summary>
        /// 右边篮子数量
        /// </summary>
        public int RigthBasketQty { set; get; }
        /// <summary>
        /// 初始化单元信息时候状态
        /// 标定与未标定状态
        /// </summary>
        public UintStatus UintStatus { set; get; }
    }
}
