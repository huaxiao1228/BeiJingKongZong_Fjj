using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.SS
{
    public class SsBasketDepartBusiness : Business
    {
        public ISsBasketDepart server = null;
        public SsBasketDepartBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("SS.SsBasketDepartServer")) as ISsBasketDepart;
        }

    


        /// <summary>
        /// 更新绑定与解绑信息
        /// </summary>
        /// <param name="departmentId"></param>
        /// <param name="basketIds"></param>
        /// <param name="machineid"></param>
        /// <returns></returns>
        public bool UpdateBangingBasketDepartmentID(string departmentId, string basketIds, string machineid)
        {
            try
            {
                return server.UpdateBangingBasketDepartmentID(departmentId, basketIds, machineid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return false;

        }

    }
}
