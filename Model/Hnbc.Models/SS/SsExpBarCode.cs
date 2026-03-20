using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 分拣处方
    /// </summary>
    [Serializable]
    public class SsExpBarCode
    {
        /// <summary>
        /// 条码
        /// </summary>
        public string LabelBarCode { set; get; }
        /// <summary>
        /// 扫描时间
        /// </summary>
        public string ExpSortTime { set; get; }
        /// <summary>
        /// 患者
        /// </summary>
        public string PatientName { set; get; }
        /// <summary>
        /// 医嘱ID
        /// </summary>
        public string PrescriptionID { set; get; }
        /// <summary>
        /// 用药时间
        /// </summary>
        public string FinishTime { set; get; }
        /// <summary>
        /// 批次ID
        /// </summary>
        public string ScheduleID { set; get; }
        /// <summary>
        /// 批次名
        /// </summary>
        public string ScheduleName { set; get; }
        /// <summary>
        /// 科室ID
        /// </summary>
        public string WarkAreaID { set; get; }
        /// <summary>
        /// 批次名
        /// </summary>
        public string WarkAreaName { set; get; }
        /// <summary>
        /// 处方状态 1正常，0退药
        /// </summary>
        public string State { set; get; }

        /// <summary>
        /// 计费状态 1、已计费  0、未计费
        /// </summary>
        public string Config { set; get; }
    }
}
