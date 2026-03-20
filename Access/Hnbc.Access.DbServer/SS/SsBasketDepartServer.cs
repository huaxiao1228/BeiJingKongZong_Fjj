using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.SS
{
    public class SsBasketDepartServer : ISsBasketDepart
    {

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
                List<string> listSQL = new List<string>();

                string sql1 = string.Format(" UPDATE ss_basketdepart set DepartmentID ='0' where DepartmentID = '{0}' and MachineID ='{1}';", departmentId, machineid);
                listSQL.Add(sql1);

                //如果没有任何BasketId过来，说明不需要绑定，说明解绑了，解绑执行第一条语句即可
                if (basketIds != "")
                {
                    string sql2 = string.Format(" Update ss_basketdepart set DepartmentID = '{0}' where BasketID in({1})  and MachineID ='{2}';  ", departmentId, basketIds, machineid);
                    listSQL.Add(sql2);
                }

                int rows = DbHelperMySQL.ExecuteSqlTran(listSQL);

                return rows >= listSQL.Count ? true : false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return false;

        }


        ///// <summary>
        ///// 绑定异常框子
        ///// </summary>
        ///// <param name="departmentId">科室Id，系统默认</param>
        ///// <param name="oldBasketNo">原来的异常</param>
        ///// <param name="newBasketNo"></param>
        ///// <param name="machineid"></param>
        ///// <returns></returns>
        //public bool UpdateBangingBasketExpDepartmentID(string departmentId, string oldBasketNo, string newBasketNo, string machineid)
        //{
        //    try
        //    {
        //        List<string> listSQL = new List<string>();

        //        //先将之前的异常框子解绑
        //        string sql1 = string.Format(" UPDATE ss_basketdepart set DepartmentID ='0' where BasketID = '{0}' and MachineID ='{1}';", oldBasketNo, machineid);
        //        //然后再绑定最新的异常框子
        //        string sql2 = string.Format(" UPDATE ss_basketdepart set DepartmentID ='{0}' where BasketID = '{1}' and MachineID ='{2}';", departmentId, newBasketNo, machineid);
        //        listSQL.Add(sql1);



        //        int rows = DbHelperMySQL.ExecuteSqlTran(listSQL);

        //        return rows >= listSQL.Count ? true : false;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return false;

        //}

    }
}
