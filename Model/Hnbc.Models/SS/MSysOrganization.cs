using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 科室信息
    /// </summary>
    [Serializable]
    public partial class MSysOrganization
    {
        public MSysOrganization()
        { }
        #region Model
        private string _organizationid;
        private string _hisorganizationid;
        private string _organizationname;
        private int _organizationtype;
        private string _ParentID;
        private string _flooraddress;
        private int _sortno;
        private string _orgdesc;
        private string _orgNameAbbreviation;
        private bool _isenable = true;
        private int _maxSortNum;

        public int MaxSortNum
        {
            set { _maxSortNum = value; }
            get { return _maxSortNum; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string OrganizationID
        {
            set { _organizationid = value; }
            get { return _organizationid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string HISOrganizationID
        {
            set { _hisorganizationid = value; }
            get { return _hisorganizationid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string OrganizationName
        {
            set { _organizationname = value; }
            get { return _organizationname; }
        }
        /// <summary>
        /// 
        /// </summary>
        public int OrganizationType
        {
            set { _organizationtype = value; }
            get { return _organizationtype; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string ParentID
        {
            set { _ParentID = value; }
            get { return _ParentID; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string FloorAddress
        {
            set { _flooraddress = value; }
            get { return _flooraddress; }
        }
        /// <summary>
        /// 
        /// </summary>
        public int SortNO
        {
            set { _sortno = value; }
            get { return _sortno; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string OrgDesc
        {
            set { _orgdesc = value; }
            get { return _orgdesc; }
        }
        /// <summary>
        /// 
        /// </summary>
        public bool IsEnable
        {
            set { _isenable = value; }
            get { return _isenable; }
        }

        #endregion Model
        public string OrgNameAbbreviation
        {
            set { _orgNameAbbreviation = value; }
            get { return _orgNameAbbreviation; }
        }

        /// <summary>
        /// 分拣机扩展属性
        /// 内存中使用
        /// 篮子号如: 25,12
        /// </summary>
        public string BaskNoString { set; get; }

        public string Nos { get; set; }
    }
}
