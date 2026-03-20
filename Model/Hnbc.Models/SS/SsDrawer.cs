using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{

    /// <summary>
    /// 分拣机上架信息
    /// </summary>
    [Serializable]
    public partial class SsDrawer
    {
        public SsDrawer()
        { }
        /// <summary>
        /// Id位置
        /// </summary>
        public string DrawerId { set; get; }
        /// <summary>
        /// 机器Id
        /// </summary>
        public string MachineId { set; get; }
        /// <summary>
        /// 位置信息坐标
        /// </summary>
        public string Positon { set; get; }
        /// <summary>
        /// 上下位置 1上，0下
        /// </summary>
        public string ArundFlag { set; get; }


        public int OrderNo
        {
            get
            {
                int no = 1;
                int.TryParse(Positon, out no);
                if (ArundFlag=="1")
                    no = 2 * no - 1;
                else
                    no = 2 * no;
                return no;
            }
        }


        /**扩展字段****************************************************/
        /// <summary>
        /// 篮子号
        /// </summary>
        public string BasketId { set; get; }

        /// <summary>
        /// 科室编号
        /// </summary>
        public string DepartmentID { get; set; }
        /// <summary>
        /// 科室名称
        /// </summary>
        public string DepartmentName { set; get; }
        /// <summary>
        /// 总数
        /// </summary>
        public int TotalQty { get; set; }
        /// <summary>
        /// 需要分拣的总数
        /// </summary>
        public int NeedTotalQty { get; set; }
        /// <summary>
        /// 当前数量(系统内层)
        /// </summary>
        public int CurrentQty { get; set; }

        public int CurrentAllQty { get; set; }
        /// <summary>
        /// 当前下位机数量(主要用于判断篮子是否为满)
        /// </summary>
        public int BasketCurrentQty { get; set; }
        public int MaxSortNum { get; set; }

        /// <summary>
        /// 位置 Key
        /// </summary>
        public string PositonKey { get; set; }
        /// <summary>
        /// 初始化时间
        /// </summary>
        public DateTime UnitTime { get; set; }

        /// <summary>
        /// 是否被屏蔽
        /// </summary>
        public bool IsShield { set; get; }



        /// <summary>
        /// 累计体积
        /// </summary>
        public int BasketCurrentCubage { get; set; }

        /// <summary>
        /// 篮子是否被拿走了
        /// </summary>
        public bool IsNullBasketNo { get; set; }
        public bool isSend { get; set; }
        public bool isSound { get; set; }
    }
}
