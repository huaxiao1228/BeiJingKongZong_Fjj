using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 获取自动更新的数据软件的
    /// </summary>
    public class MSysAutoupdate
    {
        /// <summary>
        /// 机器类型
        /// </summary>
        public string MachineType { set; get; }
        /// <summary>
        /// 版本号码
        /// </summary>
        public string Version { set; get; }
        /// <summary>
        /// 备注
        /// </summary>
        public string MachineRemark { set; get; }
        /// <summary>
        /// FTP地址
        /// </summary>
        public string FtpURL { set; get; }
        /// <summary>
        /// 扩展参数
        /// </summary>
        public string Extend1 { set; get; }
        /// <summary>
        /// 扩展参数2
        /// </summary>
        public string Extend2 { set; get; }
        /// <summary>
        /// 扩展参数3
        /// </summary>
        public string Extend3 { set; get; }

    }
}
