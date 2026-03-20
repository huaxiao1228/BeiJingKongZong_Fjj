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
    public class SsSortPrescription
    {

        /// <summary>
        /// 科室Id
        /// </summary>
        public string DepartmentID { set; get; }

        /// <summary>
        /// 科室Id，最原始的科室Id
        /// 孝感医院使用此Id
        /// </summary>
        public string OriginalDepartmentID { set; get; }

        /// <summary>
        /// 科室名称
        /// </summary>
        public string DepartmentName { set; get; }

        /// <summary>
        /// 条码
        /// </summary>
        public string LabelBarCode { set; get; }

        /// <summary>
        /// 位置
        /// </summary>
        public string Postion { set; get; }
        /// <summary>
        /// 篮子号
        /// </summary>
        public int BaskeNo { set; get; }


        /// <summary>
        /// 读取的时候，截取处理，存储为
        /// 50、100、250、500
        /// 默认为250
        /// </summary>
        public int SPEC { set; get; }

        /// <summary>
        /// 1准备分拣
        /// 2分拣框已满
        /// 3不在分拣队列
        /// 4科室未绑定篮号
        /// 5篮已满或篮已拿走
        /// 6分拣失败
        /// </summary>
        public int StatusMessage { set; get; }

        /// <summary>
        /// 此属性仅现与汇总使用，其他地方不适用
        /// </summary>
        public int GrupByDepartmentCount { set; get; }
        //需要分拣的总数
        public int NeedTotalQty { set; get; }

        /// <summary>
        ///此属性仅限于汇总已经分拣的数量
        /// </summary>
        public int GrupPreStatusCurrentQty { set; get; }

        /// <summary>
        /// 新增处方Id
        /// </summary>
        public string PrescriptionID { get; set; }

        public string PrescriptionStatus { set; get; }
        /// <summary>
        /// HISID
        /// </summary>
        public string HisPrescriptionID { get; set; }

        /// <summary>
        /// 处方完成时间
        /// </summary>
        public string FinishTime { get; set; }
        public int Extended7 { get; set; }

        /// <summary>
        /// 批次
        /// </summary>
        public string ScheduleID { get; set; }
        public int MaxSortNum { get; set; }
        public string RefreshTime { get; set; }
        //药理分类，厦门需要显示所有总数，在过滤掉
        //3	【普】    
        //4	【抗】
        //1	【化】
        //2	【营】
        public string Pharmacology { get; set; }
        /// <summary>
        /// 收费状态(1.已计费； 0.未计费；)
        /// </summary>
        public string IsConfig { get; set; }
        public bool isSM { get; set; }

        public string ScanningTime { get; set; }
    }
}
