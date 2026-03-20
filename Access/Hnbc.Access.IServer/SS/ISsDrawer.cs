using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.IServer.SS
{
    /// <summary>
    /// 上架信息显示
    /// </summary>
    public interface ISsDrawer
    {

        /// <summary>
        /// 上架信息显示显示为位置
        /// </summary>
        /// <param name="machineid">机器号</param>
        /// <param name="TypeSs">传入的值为16、24、32 这个有机器的槽位决定
        /// 如果最少两节组合为16(32个框子)，三节为24（48个框子）,四节为32（64个框，）
        /// </param>
        /// <returns></returns>
        List<SsDrawer> GetDrawerByMachineId(string machineid, int TypeSs);

    
        /// <summary>
        /// 获取篮子号绑定科室数据
        /// key：篮子号
        /// value：科室名称
        /// </summary>
        /// <param name="machineid">机器Id</param>
        /// <returns></returns>
        Dictionary<string, SsBasketDepart> GetBasketDepartmentDictionary(string machineid);

 
    }
}
