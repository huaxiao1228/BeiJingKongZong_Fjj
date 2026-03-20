using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    ///静配处方信息
    /// </summary>
    [Serializable]
    public partial class SsPrescription
    {
        public SsPrescription()
        { }
        #region Model
        private string _prescriptionid;
        private string _receiptid;
        private string _doctorid;
        private DateTime _createtime;
        private string _finishtime;
        private string _diagnostic;
        private string _standingorder;
        private string _bedno;
        private string _warkareaid;
        private string _warkareaname;
        private string _departmentid;
        private string _executedepartmentid;
        private string _prescriptionstatus;
        private string _pharmacology;
        private string _state;
        private string _scheduleid;
        private string _schedulename;
        private int _schedulesort;
        private string _labelbarcode;
        private string _isdistribut;
        private string _drugspecies;
        private string _disadjustname;
        private string _disreviewname;
        private string _disconfigname;
        private string _infusionmode;
        private string _statuserror = "0";
        private DateTime _refreshtime;
        private string _extended1;
        private string _extended2;
        private string _patientName;
        private string _scanStatus;
        /// <summary>
        /// 处方id
        /// </summary>
        public string PrescriptionID
        {
            set { _prescriptionid = value; }
            get { return _prescriptionid; }
        }
        /// <summary>
        /// 收据
        /// </summary>
        public string ReceiptID
        {
            set { _receiptid = value; }
            get { return _receiptid; }
        }
        /// <summary>
        /// 医生id 
        /// </summary>
        public string DoctorID
        {
            set { _doctorid = value; }
            get { return _doctorid; }
        }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime
        {
            set { _createtime = value; }
            get { return _createtime; }
        }
        /// <summary>
        /// 用药时间
        /// </summary>
        public string FinishTime
        {
            set { _finishtime = value; }
            get { return _finishtime; }
        }
        /// <summary>
        /// 诊断
        /// </summary>
        public string Diagnostic
        {
            set { _diagnostic = value; }
            get { return _diagnostic; }
        }
        /// <summary>
        /// 状态1、长期医嘱、2、临时医嘱   默认2
        /// </summary>
        public string Standingorder
        {
            set { _standingorder = value; }
            get { return _standingorder; }
        }
        /// <summary>
        /// 床号
        /// </summary>
        public string BedNo
        {
            set { _bedno = value; }
            get { return _bedno; }
        }
        /// <summary>
        /// 病区id 
        /// </summary>
        public string WarkAreaID
        {
            set { _warkareaid = value; }
            get { return _warkareaid; }
        }
        /// <summary>
        /// 病区名称
        /// </summary>
        public string WarkAreaName
        {
            set { _warkareaname = value; }
            get { return _warkareaname; }
        }
        /// <summary>
        /// 科室Id 
        /// </summary>
        public string DepartmentID
        {
            set { _departmentid = value; }
            get { return _departmentid; }
        }
        public string MenstruumName { get; set; }
        public string MainName { get; set; }
        public string PatientName
        {
            set { _patientName = value; }
            get { return _patientName; }
        }
        /// <summary>
        /// 执行科室id 
        /// </summary>
        public string ExecuteDepartmentID
        {
            set { _executedepartmentid = value; }
            get { return _executedepartmentid; }
        }
        /// <summary>
        /// ---------贴标--------------------
        ///0、贴标初始化
        ///1、贴标失败
        ///2、贴标成功
        ///3、贴标备用
        ///4、贴标备用
        ///-------- -分拣------------------
        ///2、分拣机初始化（分拣机单独使用初始化）
        ///5、分拣成功
        ///6、分拣失败
        /// </summary>
        public string PrescriptionStatus
        {
            set { _prescriptionstatus = value; }
            get { return _prescriptionstatus; }
        }
        /// <summary>
        /// 1普通药物,2抗生素,3化疗,4高营养输液（TPN）
        /// </summary>
        public string Pharmacology
        {
            set { _pharmacology = value; }
            get { return _pharmacology; }
        }
        /// <summary>
        /// 1、正常（已计费）  2、退药（作废）
        /// </summary>
        public string State
        {
            set { _state = value; }
            get { return _state; }
        }
        /// <summary>
        /// 静配输液批次ID
        /// </summary>
        public string ScheduleID
        {
            set { _scheduleid = value; }
            get { return _scheduleid; }
        }
        /// <summary>
        /// 批次名称
        /// </summary>
        public string ScheduleName
        {
            set { _schedulename = value; }
            get { return _schedulename; }
        }
        /// <summary>
        /// 排序
        /// </summary>
        public int ScheduleSort
        {
            set { _schedulesort = value; }
            get { return _schedulesort; }
        }
        /// <summary>
        /// 二维码标签（唯一）
        /// </summary>
        public string LabelBarCode
        {
            set { _labelbarcode = value; }
            get { return _labelbarcode; }
        }
        /// <summary>
        /// 是否自配
        /// </summary>
        public string ISDistribut
        {
            set { _isdistribut = value; }
            get { return _isdistribut; }
        }
        /// <summary>
        /// 输液类型:静滴，静推 ,皮下注射
        /// </summary>
        public string DrugSpecies
        {
            set { _drugspecies = value; }
            get { return _drugspecies; }
        }

        /// <summary>
        /// --------贴标-----------------
        ///0、无错误
        ///1、贴标缺纸
        ///2、药品数量过多
        ///3、错贴
        ///4、贴标异常
        ///5、贴标预留1
        ///6、贴标预留2
        ///-------分拣-------------------
        ///7、分拣异常
        ///8、无分拣槽位
        ///9、分拣预留
        ///10、分拣预留
        /// </summary>
        public string StatusError
        {
            set { _statuserror = value; }
            get { return _statuserror; }
        }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime RefreshTime
        {
            set { _refreshtime = value; }
            get { return _refreshtime; }
        }
        public string ScanStatus
        {
            set { _scanStatus = value; }
            get { return _scanStatus; }
        }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string BackErrMsg { get; set; }
        #endregion Model

    }

}
