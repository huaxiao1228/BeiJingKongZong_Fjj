using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.SS
{
    /// <summary>
    /// 获取数据库服务
    /// </summary>
    public class SsDrawerServer : ISsDrawer
    {
        /// <summary>
        /// 获取上架信息
        /// </summary>
        /// <param name="machineid"></param>
        /// <param name="TypeSs"></param>
        /// <returns></returns>
        public List<SsDrawer> GetDrawerByMachineId(string machineid, int TypeSs)
        {
            List<SsDrawer> list = new List<SsDrawer>();
            try
            {
                StringBuilder strSql = new StringBuilder();

                strSql.Append("  SELECT ");
                strSql.Append("   dr.DrawerId, ");
                strSql.Append("   dr.MachineId, ");
                strSql.Append("   dr.Positon, ");
                strSql.Append("   dr.ArundFlag, ");
                strSql.Append("   dr.BasketId ");
                strSql.Append("  FROM ");
                strSql.Append("     ss_drawer AS dr ");
                strSql.Append("  LEFT JOIN ss_basketdepart AS bdp ON dr.BasketId = bdp.BasketID ");
                strSql.Append("  WHERE ");
                strSql.AppendFormat("      dr.MachineId = '{0}' ", machineid);
                strSql.AppendFormat("  AND dr.Positon <= {0} ", TypeSs);

                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader.Read())
                {
                    SsDrawer item = new SsDrawer();
                    item.DrawerId = reader["DrawerId"].ToString();
                    item.MachineId = reader["MachineId"].ToString();
                    item.Positon = reader["Positon"].ToString();
                    item.ArundFlag = reader["ArundFlag"].ToString();
                    item.BasketId = reader["BasketId"].ToString();

                    item.PositonKey = item.Positon + "_" + item.ArundFlag;
                    list.Add(item);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return list;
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
            Dictionary<string, SsBasketDepart> dic = new Dictionary<string, SsBasketDepart>();
            try
            {
                StringBuilder strSql = new StringBuilder();

                strSql.Append("  SELECT ");
                strSql.Append("     b.BasketID, ");
                strSql.Append("     b.DepartmentID, ");
                strSql.Append("     o.OrgNameAbbreviation OrganizationName");
                // strSql.Append("     concat_ws('/',o.OrganizationName,o.OrgNameAbbreviation) OrganizationName ");
                //else if (ClinetAttribute == 10)
                //{
                //    strSql.Append("     o.OrgNameAbbreviation OrganizationName");
                //}
                //else
                //{
                //    strSql.Append("     o.OrganizationName ");
                //}
                strSql.Append("   FROM ");
                strSql.Append("       ss_basketdepart AS b ");
                strSql.Append("   LEFT JOIN sys_organization AS o ON b.DepartmentID = o.OrganizationID ");
                strSql.Append("   WHERE ");
                strSql.AppendFormat("       b.MachineID = '{0}' ", machineid);

                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader.Read())
                {
                    SsBasketDepart item = new SsBasketDepart();
                    item.DepartmentID = reader["DepartmentID"].ToString();
                    item.OrganizationName = reader["OrganizationName"].ToString();
                    item.BasketID = reader["BasketId"].ToString();

                    dic.Add(item.BasketID, item);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dic;
        }


    }
}
