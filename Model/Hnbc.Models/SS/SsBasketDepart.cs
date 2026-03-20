using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 篮子号与科室绑定关系对象表
    /// </summary>
    public class SsBasketDepart
    {
        /// <summary>
        /// 篮子号（唯一主键） 框子上的号码
        /// </summary>
        public string BasketID { set; get; }
     
       

        private string departmentID;
        /// <summary>
        /// 科室Id(病区Id)
        /// </summary>
        public string DepartmentID
        {
            get { return departmentID; }
            set 
            {

                IsSelect = value != "0" ? true : false;
                departmentID = value; 
            }
        }

        /// <summary>
        /// 科室名称
        /// </summary>
        public string OrganizationName { set; get; }

        /// <summary>
        /// 选择
        /// </summary>
        public bool IsSelect
        {
            set;
            get;
        }



        /**数量跟篮子号变化儿变化*************************/
        /// <summary>
        /// 总数
        /// </summary>
        public int TotalQty { get; set; }
        /// <summary>
        /// 当前数量
        /// </summary>
        public int CurrentQty { get; set; }
             
     
    }
}
