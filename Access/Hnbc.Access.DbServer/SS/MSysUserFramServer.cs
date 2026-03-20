using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.SS
{
    public class MSysUserFramServer : IMSysUserFram
    {
        /// <summary>
        /// 可能需要需要指纹登录，所以上面的函数可能用不上了
        /// 将所有的登录用户信息全部读取出来。放入内存，用于匹配指纹
        /// </summary>
        /// <returns></returns>
        public List<MSysFramUser> GetSysFramUserList(string machineId)
        {
            /*,ed.FaceInfo,ed.fsi*/
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT");
            strSql.Append(" u.EmployeeID,");
            strSql.Append(" u.LoginName,");
            strSql.Append(" u.PWD,");
            strSql.Append(" u.UserID,");
            strSql.Append(" COALESCE (e.Age, 0) AS Age,");
            strSql.Append(" COALESCE (e.Email, '') AS Email,");
            strSql.Append(" COALESCE (e.EmployeeName, '') AS EmployeeName,");
            strSql.Append(" COALESCE (e.HISEmployeeID, '') AS HISEmployeeID,");
            strSql.Append(" COALESCE (e.IsEnable, b'1') AS IsEnable,");
            strSql.Append(" COALESCE (e.JobTitle, '') AS JobTitle,");
            strSql.Append(" COALESCE (e.OrganizationID, '') AS OrganizationID,");
            strSql.Append(" COALESCE (e.Phone, '') AS Phone,");
            strSql.Append(" COALESCE (e.Sex, '') AS Sex,");
            strSql.Append(" COALESCE (e.Tel, '') AS Tel,");
            strSql.Append(" COALESCE (ed.Photograph, '') AS Photograph,");
            strSql.Append(" COALESCE (ed.SgFingerPrint1, '') AS SgFingerPrint1,");
            strSql.Append(" COALESCE (ed.SgFingerPrint2, '') AS SgFingerPrint2,");
            strSql.Append(" COALESCE (ed.SgFingerPrint3, '') AS SgFingerPrint3,");
            strSql.Append(" ed.FaceInfo,");
            strSql.Append(" ed.fsi");
            strSql.Append(" FROM");
            strSql.Append(" (");
            strSql.Append(" SELECT");
            strSql.Append(" *");
            strSql.Append(" FROM");
            strSql.Append(" sys_user");
            strSql.Append(" WHERE");
            strSql.Append(" IsValid = 1");
            strSql.Append(" AND Userid IN (");
            strSql.Append(" SELECT");
            strSql.Append(" Userid");
            strSql.Append(" FROM");
            strSql.Append(" sys_user_role");
            strSql.Append(" WHERE");
            strSql.Append(" roleid IN (");
            strSql.Append(" SELECT");
            strSql.Append(" roleid");
            strSql.Append(" FROM");
            strSql.Append(" sys_role");
            strSql.Append(" WHERE");
            strSql.Append(" MachineType IN (");
            strSql.Append(" SELECT");
            strSql.Append(" MachineType");
            strSql.Append(" FROM");
            strSql.Append(" sys_machine");
            strSql.Append(" WHERE");
            strSql.AppendFormat(" MachineId = '{0}'", machineId);
            strSql.Append(" )");
            strSql.Append(" )");
            strSql.Append(" )");
            strSql.Append(" ) u");
            strSql.Append(" LEFT JOIN sys_employee AS e ON u.EmployeeID = e.EmployeeID");
            strSql.Append(" AND e.IsEnable = 1");
            strSql.Append(" LEFT JOIN sys_employee_detail AS ed ON ed.EmployeeID = e.EmployeeID");

            List<MSysFramUser> list = new List<MSysFramUser>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                MSysFramUser sysFramUser = null;

                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new MSysFramUser();
                    // sysFramUser.Age = Convert.ToInt32(reader["Age"]);
                    sysFramUser.Email = reader["Email"].ToString();
                    sysFramUser.EmployeeID = reader["EmployeeID"].ToString();
                    sysFramUser.EmployeeName = reader["EmployeeName"].ToString();
                    sysFramUser.HISEmployeeID = reader["HISEmployeeID"].ToString();
                    sysFramUser.IsEnable = Convert.ToBoolean(((byte[])(reader["IsEnable"]))[0]);
                    sysFramUser.LoginName = string.IsNullOrEmpty(reader["LoginName"].ToString()) ? "" : reader["LoginName"].ToString().ToLower();
                    sysFramUser.OrganizationID = reader["OrganizationID"].ToString();
                    sysFramUser.Phone = reader["Phone"].ToString();
                    sysFramUser.PWD = reader["PWD"].ToString();
                    // sysFramUser.RoleID = reader["RoleID"].ToString();
                    sysFramUser.Sex = reader["Sex"].ToString();
                    //指纹
                    sysFramUser.SgFingerPrint1 = reader["SgFingerPrint1"].ToString();
                    sysFramUser.SgFingerPrint2 = reader["SgFingerPrint2"].ToString();
                    sysFramUser.SgFingerPrint3 = reader["SgFingerPrint3"].ToString();
                    sysFramUser.Tel = reader["Tel"].ToString();
                    sysFramUser.UserID = reader["UserID"].ToString();
                    sysFramUser.FaceInfo = reader["FaceInfo"] == null ? "" : reader["FaceInfo"].ToString();

                    if (reader["fsi"] != null && !string.IsNullOrEmpty(reader["fsi"].ToString()))
                    {
                        sysFramUser.fbs = Convert.ToInt32(reader["fsi"]);
                        if (sysFramUser.fbs > 0)
                        {
                            sysFramUser.fb = new byte[sysFramUser.fbs];
                            reader.GetBytes(reader.GetOrdinal("FaceInfo"), 0, sysFramUser.fb, 0, sysFramUser.fbs);

                        }
                    }

                    list.Add(sysFramUser);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }



        /// <summary>
        /// 登录之后通过 角色Id和产品Id来获取 主菜单
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
        {
            string sql = string.Format("select ur.UserID,ur.RoleID, "
                                    + "   r.RoleName,r.RoleLevel,r.RoleType,r.Description  as RoleDescription,"
                                    + "   m.MenuID,m.SortNO,m.LinkURL,m.Weight, m.MenuName,m.MenuType,m.ParentID,m.Description as MenuDescription ,m.SmallImage "
                                    + "   from  sys_user_role  as ur "
                                    + "   LEFT JOIN  "
                                    + "   sys_role  as r  On  r.RoleID  = ur.RoleID  "
                                    + "   LEFT JOIN  "
                                    + "   sys_role_menu  as rm  On  rm.RoleID  = ur.RoleID "
                                    + "   LEFT JOIN  "
                                    + "   sys_menu as m On m.MenuID =rm.MenuID "
                                    + "   Where  ur.UserId ='{0}'   and  m.machineType ='{1}'  Order  By  m.SortNO ASC  ", userId, machineType);



            List<MSysFramRoleMenu> list = new List<MSysFramRoleMenu>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);

                MSysFramRoleMenu sysFramUser = null;

                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new MSysFramRoleMenu();
                    sysFramUser.Weight = reader["Weight"].ToString();
                    sysFramUser.LinkURL = reader["LinkURL"].ToString();
                    sysFramUser.MenuDescription = reader["MenuDescription"].ToString();
                    sysFramUser.MenuID = reader["MenuID"].ToString();
                    sysFramUser.MenuName = reader["MenuName"].ToString();
                    sysFramUser.MenuType = reader["MenuType"].ToString() == "" ? 0 : Convert.ToInt32(reader["MenuType"]); ;
                    sysFramUser.ParentID = reader["ParentID"].ToString();
                    sysFramUser.RoleDescription = reader["RoleDescription"].ToString();
                    sysFramUser.RoleID = reader["RoleID"].ToString();
                    sysFramUser.RoleLevel = reader["RoleLevel"].ToString() == "" ? 0 : Convert.ToInt32(reader["RoleLevel"]);
                    sysFramUser.RoleName = reader["RoleName"].ToString();
                    sysFramUser.RoleType = reader["RoleType"].ToString() == "" ? 0 : Convert.ToInt32(reader["RoleType"]);
                    sysFramUser.SortNO = reader["SortNO"].ToString() == "" ? 0 : Convert.ToInt32(reader["SortNO"]);
                    sysFramUser.IconName = reader["SmallImage"].ToString();
                    sysFramUser.UserID = reader["UserID"].ToString();
                    list.Add(sysFramUser);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }


        public List<MSysFramUser> GetSysFramList(string machineId)
        {
            string sql = string.Format("select  u.EmployeeID,u.LoginName,u.PWD,u.UserID, e.Age,e.Email,e.EmployeeName,e.HISEmployeeID,e.IsEnable,e.JobTitle,e.OrganizationID,e.Phone,e.Sex,e.Tel, "
                                         + " ed.Photograph,ed.SgFingerPrint1,ed.SgFingerPrint2,ed.SgFingerPrint3,ed.FaceInfo,ed.ICCardID,ed.fsi"
                                         + " from  (select * from  sys_user  WHERE  IsValid =1 and  Userid in  (Select Userid  from  sys_user_role where roleid in (Select roleid from sys_role where MachineType in (Select MachineType From sys_machine where MachineId ='{0}')) "
                                         + " ) )  u "
                                         + " LEFT    JOIN  "
                                         + " sys_employee  as e   on u.EmployeeID =e.EmployeeID  and e.IsEnable =1"
                                         + " LEFT    JOIN  "
                                         + " sys_employee_detail  as ed   on ed.EmployeeID=e.EmployeeID", machineId);

            List<MSysFramUser> list = new List<MSysFramUser>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                MSysFramUser sysFramUser = null;
                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new MSysFramUser();
                    sysFramUser.Age = string.IsNullOrEmpty(reader["Age"].ToString()) ? 0 : Convert.ToInt32(reader["Age"].ToString());// Convert.ToInt32(reader["Age"]);
                    sysFramUser.Email = reader["Email"].ToString();
                    sysFramUser.EmployeeID = reader["EmployeeID"].ToString();
                    sysFramUser.EmployeeName = reader["EmployeeName"].ToString();
                    sysFramUser.HISEmployeeID = reader["HISEmployeeID"].ToString();
                    sysFramUser.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysFramUser.LoginName = reader["LoginName"].ToString();
                    sysFramUser.OrganizationID = reader["OrganizationID"].ToString();
                    sysFramUser.Phone = reader["Phone"].ToString();
                    sysFramUser.PWD = reader["PWD"].ToString();
                    // sysFramUser.RoleID = reader["RoleID"].ToString();
                    sysFramUser.Sex = reader["Sex"].ToString();
                    //指纹
                    sysFramUser.SgFingerPrint1 = reader["SgFingerPrint1"].ToString();
                    sysFramUser.SgFingerPrint2 = reader["SgFingerPrint2"].ToString();
                    sysFramUser.SgFingerPrint3 = reader["SgFingerPrint3"].ToString();
                    sysFramUser.FaceInfo = reader["FaceInfo"].ToString();
                    //sysFramUser.ICCardID = reader["ICCardID"].ToString();
                    sysFramUser.Tel = reader["Tel"].ToString();
                    sysFramUser.UserID = reader["UserID"].ToString();
                    if (reader["fsi"] != null && !string.IsNullOrEmpty(reader["fsi"].ToString()))
                    {
                        sysFramUser.fbs = Convert.ToInt32(reader["fsi"]);
                        if (sysFramUser.fbs > 0)
                        {
                            sysFramUser.fb = new byte[sysFramUser.fbs];
                            reader.GetBytes(reader.GetOrdinal("faceinfo"), 0, sysFramUser.fb, 0, sysFramUser.fbs);

                        }
                    }
                    list.Add(sysFramUser);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }

        /// <summary>
        /// 获取产品类型
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public MSysMachine GetSysMachine(string machineNo)
        {
            string sql = string.Format("select * from  sys_machine where  MachineNO ='" + machineNo + "' ");
            MSysMachine sysMachine = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);


                while (reader.Read())
                {
                    sysMachine = new MSysMachine();
                    sysMachine.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysMachine.MachineID = reader["MachineID"].ToString();
                    sysMachine.MachineName = reader["MachineName"].ToString();
                    sysMachine.MachineNO = reader["MachineNO"].ToString();
                    sysMachine.MachineType = Convert.ToInt32(reader["MachineType"]);
                    sysMachine.NetworkIP = reader["NetworkIP"].ToString(); ;
                    sysMachine.OrganizationID = reader["OrganizationID"].ToString();
                }
                reader.Close();
                return sysMachine;
            }
            catch (Exception ex)
            {
                return sysMachine;
            }
        }



        /// <summary>
        /// 新增视屏数据
        /// </summary>
        /// <param name="sysVideo"></param>
        /// <returns></returns>
        public Boolean AddSysVideo(MSysVideo sysVideo)
        {
            try
            {
                string sql = string.Format("INSERT INTO sys_video ( VideoId ,MachineId ,UserId ,StartTime ,EndTime  ) "
                                                     + " VALUES ('{0}','{1}','{2}','{3}','{4}') "
                                                     , sysVideo.VideoId, sysVideo.MachineId, sysVideo.UserId, sysVideo.StartTime, sysVideo.EndTime);
                int rows = DbHelperMySQL.ExecuteSql(sql);

                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public Boolean UpdateSysVideo(MSysVideo sysVideo)
        {
            try
            {
                string sql = string.Format("update sys_video set VideoUrl = '{0}' where  VideoId ='{1}' and MachineId='{2}' ", sysVideo.VideoUrl, sysVideo.VideoId, sysVideo.MachineId);
                int rows = DbHelperMySQL.ExecuteSql(sql);

                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public bool ExistsSysVideo(string videoId, string machineId, string videoUrl)
        {
            try
            {
                string sql = string.Format("select * from  sys_video where  VideoId ='{0}' and MachineId='{1}' and videoUrl ='{2}' ", videoId, machineId, videoUrl);

                object obj = DbHelperMySQL.GetSingle(sql);

                string cmdresult;
                if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
                {
                    cmdresult = "0";
                }
                else
                {
                    cmdresult = obj.ToString();
                }
                if (cmdresult == "0")
                {
                    return false;
                }
                else
                {
                    return true;
                }


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 获取医院信息
        /// </summary>
        /// <returns></returns>
        public MSysOrganization GetSysOrganization()
        {
            string sql = string.Format("select * from   sys_organization  where  ParentID ='0'");
            MSysOrganization sysOrganization = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                while (reader.Read())
                {
                    sysOrganization = new MSysOrganization();
                    sysOrganization.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysOrganization.ParentID = reader["ParentID"].ToString();
                    sysOrganization.HISOrganizationID = reader["HISOrganizationID"].ToString();
                    sysOrganization.OrganizationName = reader["OrganizationName"].ToString();


                    sysOrganization.OrganizationType = Convert.ToInt32(reader["OrganizationType"]);
                    sysOrganization.OrganizationID = reader["OrganizationID"].ToString(); ;
                }
                reader.Close();
                return sysOrganization;
            }
            catch (Exception ex)
            {
                return new MSysOrganization();
            }
        }


        public List<MSysOrganization> GetALLSysOrganization()
        {
            string sql = string.Format("select * from   sys_organization where IsEnable = 1 ");
            MSysOrganization sysOrganization = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                List<MSysOrganization> list = new List<MSysOrganization>();

                while (reader.Read())
                {
                    sysOrganization = new MSysOrganization();
                    sysOrganization.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysOrganization.ParentID = reader["ParentID"].ToString();
                    sysOrganization.HISOrganizationID = reader["HISOrganizationID"].ToString();
                    sysOrganization.OrganizationName = reader["OrganizationName"].ToString();
                    sysOrganization.OrganizationType = Convert.ToInt32(reader["OrganizationType"]);
                    sysOrganization.OrganizationID = reader["OrganizationID"].ToString();
                    sysOrganization.OrgNameAbbreviation = reader["OrgNameAbbreviation"].ToString();
                    sysOrganization.MaxSortNum = Convert.ToInt32(reader["MaxSortNum"].ToString());
                    list.Add(sysOrganization);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                return new List<MSysOrganization>();
            }
        }
        public bool UpdateSysOrganization(MSysOrganization md, int MaxSortNum)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("update sys_organization set MaxSortNum = {0} ", MaxSortNum));
                if(null !=md)
                    sb.Append(string.Format(" where  OrganizationID ='{0}' ", md.OrganizationID));
                int rows = DbHelperMySQL.ExecuteSql(sb.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 获取字典信息
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary()
        {
            try
            {
                string sqlcategory = "select * from sys_dictionary_category";
                Dictionary<string, Dictionary<string, MSysDictionary>> Dic = new Dictionary<string, Dictionary<string, MSysDictionary>>();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sqlcategory);
                while (reader.Read())
                {
                    string key = reader["Code"].ToString();
                    string CategoryID = reader["CategoryID"].ToString();
                    Dictionary<string, MSysDictionary> dic = new Dictionary<string, MSysDictionary>();

                    string sql = string.Format("SELECT * from sys_dictionary where CategoryID='{0}'", CategoryID);
                    MySqlDataReader read = DbHelperMySQL.ExecuteReader(sql);

                    while (read.Read())
                    {
                        MSysDictionary item = new MSysDictionary();
                        item.DictionaryKey = read["DictionaryKey"].ToString();
                        item.DictionaryValue = read["DictionaryValue"].ToString();
                        dic.Add(item.DictionaryKey, item);
                    }
                    read.Close();

                    Dic.Add(key, dic);
                }
                reader.Close();
                return Dic;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public MSysEmployeeDetail GetSysEmployeeDetail(string employeeId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select sys_EmployeeID,EmployeeID,SgFingerPrint1,SgFingerPrint2,SgFingerPrint3,FaceInfo,fsi from sys_employee_detail ");
                strSql.AppendFormat(" where EmployeeID='{0}' ", employeeId);

                MSysEmployeeDetail model = null;
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader.Read())
                {
                    model = new MSysEmployeeDetail();
                    model.EmployeeID = reader["EmployeeID"].ToString();
                    model.sys_EmployeeID = reader["sys_EmployeeID"].ToString();
                    model.EmployeeID = reader["EmployeeID"].ToString();
                    model.SgFingerPrint1 = reader["SgFingerPrint1"].ToString();
                    model.SgFingerPrint2 = reader["SgFingerPrint2"].ToString();
                    model.SgFingerPrint3 = reader["SgFingerPrint3"].ToString();
                    model.FaceInfo = reader["FaceInfo"] == null ? "" : reader["FaceInfo"].ToString();

                    if (reader["fsi"] != null && !string.IsNullOrEmpty(reader["fsi"].ToString()))
                    {
                        model.fbs = Convert.ToInt32(reader["fsi"]);
                        if (model.fbs > 0)
                        {
                            model.fb = new byte[model.fbs];
                            reader.GetBytes(reader.GetOrdinal("FaceInfo"), 0, model.fb, 0, model.fbs);

                        }
                    }
                }
                reader.Close();
                return model;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        /// <summary>
        /// 新增指纹信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("insert into sys_employee_detail(");
                strSql.Append("sys_EmployeeID,EmployeeID,SgFingerPrint1,SgFingerPrint2,SgFingerPrint3)");
                strSql.Append(" values (");
                strSql.AppendFormat("'{0}','{1}','{2}','{3}','{4}')", model.sys_EmployeeID, model.EmployeeID, model.SgFingerPrint1, model.SgFingerPrint2, model.SgFingerPrint3);

                int rows = DbHelperMySQL.ExecuteSql(strSql.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update sys_employee_detail set ");
            strSql.AppendFormat("EmployeeID='{0}',", model.EmployeeID);
            strSql.AppendFormat("SgFingerPrint1='{0}',", model.SgFingerPrint1);
            strSql.AppendFormat("SgFingerPrint2='{0}',", model.SgFingerPrint2);
            strSql.AppendFormat("SgFingerPrint3='{0}' ", model.SgFingerPrint3);
            strSql.AppendFormat(" where sys_EmployeeID='{0}' ", model.sys_EmployeeID);


            try
            {
                int rows = DbHelperMySQL.ExecuteSql(strSql.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 获取系统参数字典，主要用
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetSysConfingDictionary()
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select  *  from sys_config  where ConfigType =2 ");
                Dictionary<string, string> dic = new Dictionary<string, string>();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    string ConfigKey = reader["ConfigKey"].ToString();
                    string ConfigValue = reader["ConfigValue"].ToString();

                    dic.Add(ConfigKey, ConfigValue);
                }
                reader.Close();
                return dic;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 通过用户获取数据权限列表
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId)
        {
            string sql = string.Format("select * from  sys_data_permission where  UserID ='" + userId + "'");

            List<MSysDataPermission> list = new List<MSysDataPermission>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);

                while (reader.Read())
                {
                    MSysDataPermission item = new MSysDataPermission();
                    item.Id = reader["Id"].ToString();
                    item.PermissionType = reader["PermissionType"].ToString();
                    item.PermissionValue = reader["PermissionValue"].ToString();
                    item.UserID = reader["UserID"].ToString();
                    list.Add(item);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                //如果数据权限报错，则直接返回空list
                return null;
            }
        }

        /// <summary>
        /// 自动更新软件，获取信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public MSysAutoupdate GetMSysAutoupdate(string machineType, string machineBranch)
        {
            string sql = string.Format("select * from  sys_autoupdate where  MachineType ='" + machineType + "' and  machineBranch ='" + machineBranch + "'");

            MSysAutoupdate item = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);

                while (reader.Read())
                {
                    item = new MSysAutoupdate();
                    item.Version = reader["Version"].ToString();
                    item.MachineType = reader["MachineType"].ToString();
                    item.MachineRemark = reader["MachineRemark"].ToString();
                    item.FtpURL = reader["FtpURL"].ToString();

                }
                reader.Close();

                return item;
            }
            catch (Exception ex)
            {
                //如果数据权限报错，则直接返回空list
                return null;
            }
        }

        /// <summary>
        /// 修密码
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        public bool UpdateUserPwd(string userId, string pwd)
        {
            try
            {
                string sql = string.Format("Update sys_user SET Pwd='{0}' where  UserId='{1}';", pwd, userId);
                int rows = DbHelperMySQL.ExecuteSql(sql);
                if (rows > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return false;
        }


        /// <summary>
        /// 获取系统时间
        /// </summary>
        /// <returns></returns>
        public DateTime GetSysMySqlTime()
        {
            string sql = "select now() AS SysTime;";
            DateTime dt = new DateTime(2018, 3, 1);
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);

                while (reader.Read())
                {
                    dt = Convert.ToDateTime(reader["SysTime"]);

                }
                reader.Close();
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public bool AddSysUser(MSysFramUser model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into sys_user(");
            strSql.Append("UserID,LoginName,PWD,ICCardID,EmployeeID)");
            strSql.Append(" values (");
            strSql.Append("@UserID,@LoginName,@PWD,@ICCardID,@EmployeeID)");
            MySqlParameter[] parameters = {
					new MySqlParameter("@UserID", MySqlDbType.VarChar,36),
					new MySqlParameter("@LoginName", MySqlDbType.VarChar,16),
					new MySqlParameter("@PWD", MySqlDbType.VarChar,32),
                    new MySqlParameter("@ICCardID",MySqlDbType.VarChar,36),
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36)};
            parameters[0].Value = model.UserID;
            parameters[1].Value = model.LoginName;
            parameters[2].Value = model.PWD;
            parameters[3].Value = "";
            parameters[4].Value = model.EmployeeID;
            int rows = DbHelperMySQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool UpdateSysUser(MSysFramUser model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update sys_user ");
            strSql.Append(" set LoginName=@LoginName,PWD=@PWD");
            strSql.Append(" where");
            strSql.Append(" UserID=@UserID ");
            MySqlParameter[] parameters = {
					new MySqlParameter("@UserID", MySqlDbType.VarChar,36),
					new MySqlParameter("@LoginName", MySqlDbType.VarChar,16),
					new MySqlParameter("@PWD", MySqlDbType.VarChar,32)};
            parameters[0].Value = model.UserID;
            parameters[1].Value = model.LoginName;
            parameters[2].Value = model.PWD;
            int rows = DbHelperMySQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool DeletaSysUser(MSysFramUser model)
        {
            try
            {
                List<string> listSQL = new List<string>();
                string delUser = string.Format(" DELETE FROM sys_user WHERE UserId='{0}' ", model.UserID);
                listSQL.Add(delUser);
                string delRole = string.Format(" DELETE FROM sys_user_role WHERE UserId='{0}' ", model.UserID);
                listSQL.Add(delRole);

                string updateEmployee = string.Format(" UPDATE sys_employee SET IsEnable=0 WHERE employeeId='{0}' ", model.EmployeeID);
                listSQL.Add(updateEmployee);
                //string delEDetail = string.Format(" DELETE FROM sys_employee_detail WHERE employeeId='{0}' ", model.EmployeeID);
                //listSQL.Add(delEDetail);

                int rows = DbHelperMySQL.ExecuteSqlTran(listSQL);
                return rows >= listSQL.Count ? true : false;

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
