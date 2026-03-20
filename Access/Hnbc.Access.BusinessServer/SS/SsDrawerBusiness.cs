using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.SS
{
    public class SsDrawerBusiness : Business
    {
        public ISsDrawer server = null;
        public SsDrawerBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("SS.SsDrawerServer")) as ISsDrawer;
        }

        /// <summary>
        /// 获取药盒
        /// </summary>
        /// <param name="machineid"></param>
        /// <param name="DicDrawer"></param>
        /// <returns></returns>
        public List<SsDrawer> GetDrawerByMachineId(string machineid, int TypeSs)
        {
            try
            {
                return server.GetDrawerByMachineId(machineid, TypeSs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

            /// <summary>
        /// 获取篮子号绑定科室数据
        /// key：篮子号
        /// value：科室名称
        /// </summary>
        /// <param name="machineid">机器Id</param>
        /// <returns></returns>
        public Dictionary<string, SsBasketDepart> GetBasketDepartmentDictionary(string machineid)
        {
            try
            {
                return server.GetBasketDepartmentDictionary(machineid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


 
     

    }
}
