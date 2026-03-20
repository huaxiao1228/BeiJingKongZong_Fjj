using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace Hnbc.Protocol.SerialCode.SS
{
    /// <summary>
    /// 返回条码信息
    /// </summary>
    public class ReceiveCode
    {
        /// <summary>
        /// 条码信息
        /// </summary>
        public string BarCode { set; get; }

        /// <summary>
        /// 原始数据
        /// </summary>
        public byte[] ReviceBytes { set; get; }

        /// <summary>
        /// COM对象
        /// </summary>
        public SerialPort SerialPort { set; get; }
    }
}
