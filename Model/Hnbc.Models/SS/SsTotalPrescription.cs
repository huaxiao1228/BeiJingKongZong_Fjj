using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 统计打印对象
    /// </summary>
    public class SsTotalPrescription : SsPrescription
    {
       
        /// <summary>
        ///科室名称
        /// </summary>
        public string OrganizationName { set; get; }
        /// <summary>
        /// 简称
        /// </summary>
        public string OrgName { set; get; }

        /// <summary>
        /// 总数：所需分拣
        /// </summary>
        public int TotalQty { get; set; }
        /// <summary>
        /// 已经分拣总数
        /// </summary>
        public int CurrentTotalQty { get; set; }
      
        /// <summary>
        /// 未分拣数量
        /// </summary>
        public int NotSortTotalQty { set; get; }
        /// <summary>
        /// 扫描数量
        /// </summary>
        public int ScanningTotalQty { get; set; }
        /// <summary>
        /// 未扫码数量
        /// </summary>
        public int UnScanningTotalQty { get; set; }
        /// <summary>
        /// 住院号
        /// </summary>
        public string PatientNo { get; set; }
        /// <summary>
        /// 回传失败
        /// </summary>
        public int UnBackTotalQty { get; set; }
    }
}
