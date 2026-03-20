using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.IServer.SS
{
    public interface ISsBasketDepart
    {



        /// <summary>
        /// 更新绑定与解绑信息
        /// </summary>
        /// <param name="departmentId"></param>
        /// <param name="basketIds"></param>
        /// <param name="machineid"></param>
        /// <returns></returns>
        bool UpdateBangingBasketDepartmentID(string departmentId, string basketIds, string machineid);

    }
}
