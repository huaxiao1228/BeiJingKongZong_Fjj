using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.SS
{
    public class SsPrescriptionServer : ISsPrescription
    {

        ///<summary>
        ///只获取当天的批号数据
        ///</summary>
        ///<param name="dtTime"></param>
        ///<returns></returns>
        public List<Sschedule> GetListSSchedule(DateTime dtTime)
        {
            try
            {
                List<Sschedule> list = new List<Sschedule>();

                Sschedule itemAll = new Sschedule();
                itemAll.ScheduleName = "全部";
                itemAll.ScheduleID = "全部";
                list.Add(itemAll);

                StringBuilder strSql = new StringBuilder();
                strSql.Append("  SELECT ");
                strSql.Append("    ScheduleID, ");
                strSql.Append("    ScheduleName ");
                strSql.Append("  FROM ");
                strSql.Append("    jp_prescription ");
                strSql.Append("  WHERE ");
                strSql.AppendFormat("     FinishTime >= '{0}' ", dtTime.Date);
                strSql.AppendFormat("    AND FinishTime < '{0}' ", dtTime.Date.AddHours(24));
                //strSql.Append("          AND IsEmptypacket <> 1 ");
                strSql.Append("  GROUP BY ");
                strSql.Append("     ScheduleID ");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    Sschedule item = new Sschedule();
                    item.ScheduleName = reader["ScheduleName"].ToString();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 修改回退状态
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        public bool UpdateIsBack(string labelBarCode)
        {
            try
            {
                string strSql = String.Format("Update jp_prescription set IsBackFJ=1 where  PrescriptionID ='{0}'", labelBarCode);
                int rows = DbHelperMySQL.ExecuteSql(strSql);
                if (rows > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 修改回退状态
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        public bool UpdateIsBack(string labelBarCode,string msg)
        {
            try
            {
                string strSql = String.Format("Update jp_prescription set IsBackFJ=0,BackErrMsg='{0}' where  PrescriptionID ='{1}' and IsBackFJ IS NULL ", msg, labelBarCode);
                int rows = DbHelperMySQL.ExecuteSql(strSql);
                if (rows > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取分拣信息队列信息
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <param name="dtTime"></param>
        /// <returns></returns>
        public List<SsSortPrescription> GetListSsSortPrescription(string scheduleId, DateTime dtTime, string selectPharmacology, int ClinetAttribute)
        {
            try
            {
                List<SsSortPrescription> list = new List<SsSortPrescription>();

                StringBuilder strSql = new StringBuilder();
                //测试状态 
                if (ClinetAttribute == 0)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    // strSql.Append("    jp.PrescriptionStatus = '2' "); //2表示未分拣过的数据
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    strSql.Append("    jp.State = '1' "); //郑州作废退药的，不过分拣机
                    strSql.Append("    AND jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //郑州大学附属医院分拣机不过空包
                }
                //郑州大学附属第一医院
                if (ClinetAttribute == 1)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    // strSql.Append("    jp.PrescriptionStatus = '2' "); //2表示未分拣过的数据
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    strSql.Append("    jp.State = '1' "); //郑州作废退药的，不过分拣机
                    strSql.Append("    AND jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //郑州大学附属医院分拣机不过空包
                }//深圳儿童医院
                else if (ClinetAttribute == 3)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    // strSql.Append("    jp.PrescriptionStatus = '2' "); //2表示未分拣过的数据
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //深圳儿童医院需要过滤空包
                    strSql.AppendFormat("  AND  (jp.SM_STATE =1 Or jp.SM_STATE<>0)  "); //深圳儿童医院需要过滤空包
                    strSql.AppendFormat("  AND jp.YDZT >4   "); //儿童医院特有的字段
                }
                //KunMinErtong 昆民儿童医院
                else if (ClinetAttribute == 2)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    // strSql.Append("    jp.PrescriptionStatus = '2' "); //2表示未分拣过的数据
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                }
                //孝感中心医院
                else if (ClinetAttribute == 4)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    // strSql.Append("    AND jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //深圳儿童医院需要过滤空包

                }
                //厦门弘爱医院
                else if (ClinetAttribute == 5)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      jp.Pharmacology,  ");//药理分类
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //深圳儿童医院需要过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 0  "); //0的状态是退药的

                }
                //阳江医院
                else if (ClinetAttribute == 6)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    //strSql.Append("    AND jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.Append("     jpde.IsMenstruum  = '0' "); //      0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //深圳儿童医院需要过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 2  "); //阳江过滤掉 为2状态的
                }
                //宿迁
                else if (ClinetAttribute == 7)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.Extended1 as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.LabelBarCode,  ");
                    strSql.Append("      jp.DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.DepartmentID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    //strSql.Append("    AND jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //宿迁的空包也不过分拣机
                    strSql.AppendFormat("  AND jp.State = 1  "); //退药的
                }
                else if (ClinetAttribute == 8)
                {
                    strSql.Append(" SELECT");
                    strSql.Append(" jp.PrescriptionID AS HisPrescriptionID,");
                    strSql.Append(" jp.PrescriptionID,");
                    strSql.Append(" jp.LabelBarCode,");
                    strSql.Append(" jp.OrganizationID AS DepartmentID,");
                    strSql.Append(" jp.ScheduleID,");
                    strSql.Append(" jp.FinishTime,");
                    strSql.Append(" jp.RefreshTime,");
                    strSql.Append(" jp.PrescriptionStatus,");
                    strSql.Append(" jp.Pharmacology,");
                    strSql.Append(" org.OrganizationName,");
                    strSql.Append(" COALESCE (drug.DrugSPEC, 250) AS SPEC");
                    strSql.Append(" FROM");
                    strSql.Append(" jp_prescription AS jp");
                    strSql.Append(" LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.OrganizationID");
                    strSql.Append(" LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID");
                    strSql.Append(" LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID");
                    strSql.Append("  WHERE  ");
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 0  "); //0的状态是退药的
                }
                else if (ClinetAttribute == 9)
                {
                    strSql.Append(" SELECT");
                    strSql.Append(" jp.PrescriptionID AS HisPrescriptionID,");
                    strSql.Append(" jp.PrescriptionID,");
                    strSql.Append(" jp.LabelBarCode,");
                    strSql.Append(" jp.OrganizationID AS DepartmentID,");
                    strSql.Append(" jp.ScheduleID,");
                    strSql.Append(" jp.FinishTime,jp.ScanningTime,");
                    strSql.Append(" jp.RefreshTime,");
                    strSql.Append(" jp.PrescriptionStatus,");
                    strSql.Append(" jp.Pharmacology,");
                    strSql.Append(" jp.Extended1,");
                    strSql.Append(" jp.Extended7,");

                    strSql.Append("  org.OrgNameAbbreviation as OrganizationName,");//驻马店
                    strSql.Append("  org.MaxSortNum as MaxSortNum,");//驻马店
                    //顺德把楼层和科室名一起显示
                    //strSql.Append(" concat_ws('/',org.OrganizationName,org.OrgNameAbbreviation) OrganizationName,");//
                    strSql.Append(" COALESCE (drug.DrugSPEC, 250) AS SPEC");
                    strSql.Append(" FROM");
                    strSql.Append(" jp_prescription AS jp");
                    strSql.Append(" LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.OrganizationID");
                    strSql.Append(" LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID");
                    strSql.Append(" LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID");
                    strSql.Append("  WHERE  ");
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    //strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);  
                    if (scheduleId != "全部")
                    {
                        strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    }
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //过滤空包
                    strSql.AppendFormat("  AND jp.STATE = 1 GROUP BY jp.PrescriptionID  "); //0的状态是退药的
                }
                //广州妇儿
                else if (ClinetAttribute == 10)
                {
                    strSql.Append(" SELECT");
                    strSql.Append(" jp.PrescriptionID AS HisPrescriptionID,");
                    strSql.Append(" jp.PrescriptionID,");
                    strSql.Append(" jp.LabelBarCode,");
                    strSql.Append(" jp.OrganizationID AS DepartmentID,");
                    strSql.Append(" jp.ScheduleID,");
                    strSql.Append(" jp.FinishTime,");
                    strSql.Append(" jp.RefreshTime,");
                    strSql.Append(" jp.PrescriptionStatus,");
                    strSql.Append(" jp.Pharmacology,");
                    strSql.Append(" jp.Charge,");
                    strSql.Append(" org.OrganizationName,");
                    //strSql.Append(" COALESCE (drug.DrugSPEC, 250) AS SPEC");
                    strSql.Append(" COALESCE (jpde.DrugSPEC, 250) AS SPEC");
                    strSql.Append(" FROM");
                    strSql.Append(" jp_prescription AS jp");
                    strSql.Append(" LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.OrganizationID");
                    strSql.Append(" LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID");
                    //strSql.Append(" LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID");
                    strSql.Append("  WHERE  ");
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    if (scheduleId != "全部")
                    { //广州妇儿多批次一起分
                        strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    }
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 0  "); //0的状态是退药的
                } //吉大一
                else if (ClinetAttribute == 11)
                {
                    strSql.Append("  SELECT  ");
                    strSql.Append("      jp.PrescriptionID as HisPrescriptionID,  ");
                    strSql.Append("      jp.PrescriptionID, ");
                    strSql.Append("      jp.Extend1 as LabelBarCode,  ");
                    strSql.Append("      jp.OrganizationID DepartmentID,  ");
                    strSql.Append("      jp.ScheduleID,  ");
                    strSql.Append("      jp.FinishTime,  ");
                    strSql.Append("      jp.RefreshTime,  ");
                    strSql.Append("      jp.PrescriptionStatus,  ");
                    strSql.Append("      jp.Pharmacology,  ");//药理分类
                    //strSql.Append("      org.OrganizationName,  ");
                    strSql.Append("      jp.WarkAreaName OrganizationName,  ");
                    strSql.Append("      coalesce(drug.DrugSPEC,250) as SPEC  ");
                    strSql.Append("  FROM  ");
                    strSql.Append("       jp_prescription AS jp  ");
                    //strSql.Append("   LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.OrganizationID  ");
                    strSql.Append("   LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID "); //0 
                    strSql.Append("   LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID ");
                    strSql.Append("  WHERE  ");
                    //strSql.Append("    jp.PrescriptionStatus <> '5' "); //读取所有的数据
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    //strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    if (scheduleId != "全部")
                    {
                        strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    }
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    //strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //深圳儿童医院需要过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 0  "); //0的状态是退药的

                }
                else if (ClinetAttribute == 12)
                {
                    strSql.Append(" SELECT");
                    strSql.Append(" jp.PrescriptionID AS HisPrescriptionID,");
                    strSql.Append(" jp.PrescriptionID,");
                    strSql.Append(" jp.LabelBarCode,");
                    strSql.Append(" jp.OrganizationID AS DepartmentID,");
                    strSql.Append(" jp.ScheduleID,");
                    strSql.Append(" jp.FinishTime,");
                    strSql.Append(" jp.RefreshTime,");
                    strSql.Append(" jp.PrescriptionStatus,");
                    strSql.Append(" jp.Pharmacology,");
                    strSql.Append(" jp.Extended1,");
                    strSql.Append(" org.OrganizationName,");
                    strSql.Append(" COALESCE (drug.DrugSPEC, 250) AS SPEC");
                    strSql.Append(" FROM");
                    strSql.Append(" jp_prescription AS jp");
                    strSql.Append(" LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.OrganizationID");
                    strSql.Append(" LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID");
                    strSql.Append(" LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID");
                    strSql.Append("  WHERE  ");
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    if (scheduleId != "全部")
                    {
                        strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    }
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    //strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 0  "); //0的状态是退药的
                }
                else if (ClinetAttribute == 13)
                {
                    strSql.Append(" SELECT");
                    strSql.Append(" jp.PrescriptionID AS HisPrescriptionID,");
                    strSql.Append(" jp.PrescriptionID,");
                    strSql.Append(" jp.LabelBarCode,");
                    strSql.Append(" jp.OrganizationID AS DepartmentID,");
                    strSql.Append(" jp.ScheduleID,");
                    strSql.Append(" jp.FinishTime,");
                    strSql.Append(" jp.RefreshTime,");
                    strSql.Append(" jp.PrescriptionStatus,");
                    strSql.Append(" jp.Pharmacology,");
                    strSql.Append(" jp.Extended1,");
                    strSql.Append(" org.OrganizationName,");
                    strSql.Append(" COALESCE (drug.DrugSPEC, 250) AS SPEC");
                    strSql.Append(" FROM");
                    strSql.Append(" jp_prescription AS jp");
                    strSql.Append(" LEFT JOIN sys_organization AS org ON org.OrganizationID = jp.OrganizationID");
                    strSql.Append(" LEFT JOIN jp_prescription_detail AS jpde ON jp.PrescriptionID = jpde.PrescriptionID");
                    strSql.Append(" LEFT JOIN sys_drug AS drug ON drug.DrugID = jpde.DrugID");
                    strSql.Append("  WHERE  ");
                    strSql.Append("     jpde.IsMenstruum  = '0' "); // 0溶媒
                    if (scheduleId != "全部")
                    {
                        strSql.AppendFormat("  AND jp.ScheduleID = '{0}'  ", scheduleId);
                    }
                    strSql.AppendFormat("  AND jp.FinishTime >= '{0}'  ", dtTime.Date);
                    strSql.AppendFormat("  AND jp.FinishTime < '{0}'  ", dtTime.Date.AddHours(24));
                    //strSql.AppendFormat("  AND jp.Pharmacology in {0}  ", selectPharmacology);
                    strSql.AppendFormat("  AND jp.IsEmptypacket <> 1  "); //过滤空包
                    strSql.AppendFormat("  AND jp.STATE <> 0  "); //0的状态是退药的
                }
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                String str = strSql.ToString();
                while (reader.Read())
                {
                    SsSortPrescription item = new SsSortPrescription();
                    if (ClinetAttribute == 5 || ClinetAttribute == 8 || ClinetAttribute == 10)//需要药理分类
                    {
                        item.Pharmacology = reader["Pharmacology"].ToString();
                    }
                    else if (ClinetAttribute == 9)
                    {
                        item.IsConfig = reader["Extended1"].ToString() == "是" ? "0" : "1";
                        item.Pharmacology = reader["Pharmacology"].ToString();
                    }
                    item.RefreshTime =string.IsNullOrEmpty(reader["RefreshTime"].ToString()) ? null : Convert.ToDateTime(reader["RefreshTime"]).ToString("yyyy-MM-dd");
                    item.ScanningTime = string.IsNullOrEmpty(reader["ScanningTime"].ToString()) ? null : Convert.ToDateTime(reader["ScanningTime"]).ToString("yyyy-MM-dd");
                    item.HisPrescriptionID = reader["HisPrescriptionID"].ToString();
                    item.PrescriptionID = reader["PrescriptionID"].ToString();
                    item.LabelBarCode = reader["LabelBarCode"].ToString();
                    item.DepartmentID = reader["DepartmentID"].ToString();
                    item.Extended7 =string.IsNullOrEmpty(reader["Extended7"].ToString()) ? 1 : Convert.ToInt32(reader["Extended7"].ToString());
                    item.OriginalDepartmentID = item.DepartmentID;
                    item.DepartmentName = reader["OrganizationName"].ToString();
                    item.PrescriptionStatus = reader["PrescriptionStatus"].ToString();
                    item.FinishTime = reader["FinishTime"].ToString();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    item.MaxSortNum = string.IsNullOrEmpty(reader["MaxSortNum"].ToString()) ? 30 : Convert.ToInt32(reader["MaxSortNum"].ToString());
                    string spec = reader["SPEC"].ToString();
                    item.SPEC = StringSpecToInt32(spec);

                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        private int StringSpecToInt32(string spec)
        {
            //由于250ML包含了，50的，所以250需要放在前面
            if (spec.Contains("250ML") || spec.Contains("250ml") || spec.Contains("250毫升"))
            {
                return 250;
            }
            else if (spec.Contains("50ML") || spec.Contains("50ml") || spec.Contains("50毫升"))
            {
                return 50;
            }
            else if (spec.Contains("100ML") || spec.Contains("100ml") || spec.Contains("100毫升"))
            {
                return 100;
            }

            else if (spec.Contains("500ML") || spec.Contains("500ml") || spec.Contains("500毫升"))
            {
                return 500;
            }
            else
            {
                return 250;
            }
        }


        /// <summary>
        /// 获取统计信息
        /// </summary>
        /// <returns></returns>
        public List<SsTotalPrescription> GetListSscheduleDepartmentTotalQty(string scheduleId, DateTime dt, string selectPharmacology)
        {
            try
            {
                List<SsTotalPrescription> list = new List<SsTotalPrescription>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  SELECT ");
                strSql.Append("     jpp.WarkAreaID OrganizationID, ");
                strSql.Append("     org.OrganizationName, ");
                strSql.Append("     org.OrgNameAbbreviation, ");
                strSql.Append("     jpp.ScheduleID, ");
                strSql.Append("     jpp.ScheduleName, ");
                strSql.Append("     COUNT(*) as TotalQty, ");
                strSql.Append("     SUM(CASE when jpp.PrescriptionStatus='5' then 1 else 0 END )   CurrentTotalQty, "); 
                strSql.Append("     SUM(CASE WHEN jpp.ScanningTime IS NULL THEN 0 ELSE 1 END) ScanningTotalQty, ");
                strSql.Append("     SUM( CASE WHEN jpp.ScanningTime IS NULL THEN 1 ELSE 0 END ) UnScanningTotalQty,  ");
                strSql.Append("     SUM( CASE WHEN jpp.IsBackFJ= 0 THEN 1 ELSE 0 END ) UnBackTotalQty  ");
                strSql.Append("   FROM  ");
                strSql.Append("       jp_prescription AS jpp ");
                //strSql.Append("    LEFT JOIN sys_organization AS org ON org.OrganizationID = jpp.OrganizationID ");
                strSql.Append("    LEFT JOIN sys_organization AS org ON org.OrganizationID = jpp.WarkAreaID ");
                //strSql.Append("    LEFT JOIN jp_prescription_detail AS jpde ON jpp.PrescriptionID = jpde.PrescriptionID "); //0 
                strSql.Append("    WHERE  1=1");
                //strSql.Append("    and jpde.IsMenstruum  = '0' "); // 0溶媒
                if (scheduleId != "全部")
                { //广州妇儿多批次一起分
                    strSql.AppendFormat("  AND jpp.ScheduleID = '{0}' ", scheduleId);
                }
                strSql.AppendFormat("  AND jpp.FinishTime >= '{0}' ", dt);
                strSql.AppendFormat("  AND jpp.Pharmacology in {0}  ", selectPharmacology);
                strSql.AppendFormat("  AND jpp.FinishTime < '{0}' ", dt.AddHours(24));
                strSql.AppendFormat("  AND jpp.IsEmptypacket <> 1  "); //宿迁的空包也不过分拣机
                strSql.AppendFormat("  AND jpp.STATE=1  "); //0的状态是退药的
                strSql.Append("    GROUP BY ");
                strSql.Append("     jpp.WarkAreaID; ");


                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    SsTotalPrescription item = new SsTotalPrescription();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    item.DepartmentID = reader["OrganizationID"].ToString();
                    item.OrganizationName = reader["OrganizationName"].ToString();
                    item.ScheduleName = reader["ScheduleName"].ToString();
                    item.TotalQty = Convert.ToInt32(reader["TotalQty"]);
                    item.CurrentTotalQty = Convert.ToInt32(reader["CurrentTotalQty"]);
                    item.ScanningTotalQty = Convert.ToInt32(reader["ScanningTotalQty"]);
                    item.UnScanningTotalQty = Convert.ToInt32(reader["UnScanningTotalQty"]);
                    item.NotSortTotalQty = item.TotalQty - item.CurrentTotalQty;
                    item.UnBackTotalQty= Convert.ToInt32(reader["UnBackTotalQty"]);
                    item.OrgName = reader["OrgNameAbbreviation"].ToString();

                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        /// <summary>
        /// 获取异常统计信息
        /// </summary>
        /// <returns></returns>
        public List<SsExpBarCode> GetListExpBarcode(DateTime dt)
        {
            try
            {
                List<SsExpBarCode> list = new List<SsExpBarCode>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  SELECT ");
                strSql.Append("     exp.labelBarcode, ");
                strSql.Append("     exp.CreateTime as ExpSortTime, ");
                strSql.Append("     pat.PatientName, ");
                strSql.Append("     jpp.PrescriptionId, ");
                strSql.Append("     jpp.FinishTime, ");
                strSql.Append("     jpp.WarkAreaID, ");
                strSql.Append("     jpp.WarkAreaName, ");
                strSql.Append("     jpp.ScheduleID, ");
                strSql.Append("     jpp.ScheduleName, ");
                strSql.Append("     jpp.State, ");
                strSql.Append("     jpp.Extended1 ");
                strSql.Append("   FROM  ");
                strSql.Append("    ss_expbarcode AS exp ");
                strSql.Append("    LEFT JOIN jp_prescription AS jpp ON jpp.labelBarcode = exp.labelBarcode ");
                strSql.Append("    LEFT JOIN jp_prescription_detail AS jpde ON jpp.PrescriptionID = jpde.PrescriptionID  and jpde.IsMenstruum = '0'");
                strSql.Append("    LEFT JOIN sys_patient AS pat ON pat.PatientID = jpp.PatientID ");
                strSql.Append("    WHERE ");
                strSql.Append("     1=1 ");
                strSql.AppendFormat("  AND exp.CreateTime >= '{0}' ", dt);
                strSql.AppendFormat("  AND exp.CreateTime < '{0}' ", dt.AddHours(24));
                strSql.Append("     order by exp.CreateTime desc");


                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    SsExpBarCode item = new SsExpBarCode();
                    item.LabelBarCode = reader["labelBarcode"].ToString();
                    item.ExpSortTime = reader["ExpSortTime"].ToString();
                    item.PatientName = reader["PatientName"].ToString();
                    item.PrescriptionID = reader["PrescriptionID"].ToString();
                    item.FinishTime = reader["FinishTime"].ToString();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    item.ScheduleName = reader["ScheduleName"].ToString();
                    item.WarkAreaID = reader["WarkAreaID"].ToString();
                    item.WarkAreaName = reader["WarkAreaName"].ToString();
                    item.State = reader["State"].ToString() == "0" ? "退药" : reader["State"].ToString() == "1" ? "正常" : "";
                    item.Config = reader["Extended1"].ToString();
                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// ------------分拣------------------------
        ///  2、分拣机初始化（分拣机单独使用初始化）
        ///  5、分拣成功
        ///  6、分拣失败
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        public bool UpdateSsSortPrescription(string labelBarCode, string status)
        {
            try
            {
                string strSql = String.Format("Update jp_prescription set PrescriptionStatus ='{0}' where  labelBarcode ='{1}'", status, labelBarCode);

                int rows = DbHelperMySQL.ExecuteSql(strSql);

                if (rows > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 写入异常分拣记录
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        public bool InsertExpPrescription(string labelBarCode)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("INSERT INTO `ss_expbarcode` ( LabelBarCode ) value ('{0}')", labelBarCode);
                sb.Append(" ON  DUPLICATE  KEY ");
                sb.Append(" UPDATE ");
                sb.AppendFormat(" LabelBarCode ='{0}' ", labelBarCode);

                int rows = DbHelperMySQL.ExecuteSql(sb.ToString());
                if (rows > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool UpdateSsSortScanning(string labelBarCode)
        {
            try
            {//更新扫描时间
                string strSql = String.Format("UPDATE jp_prescription SET ScanningTime='{0}' WHERE labelBarcode ='{1}' AND ScanningTime IS NULL ", DateTime.Now, labelBarCode);
                //string strSql = String.Format("UPDATE jp_prescription SET ScanningTime='{0}' WHERE PrescriptionID ='{1}'", DateTime.Now, labelBarCode);
                int rows = DbHelperMySQL.ExecuteSql(strSql);

                if (rows > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<SsTotalPrescription> GetListSscheduleDepartmentDetail(string scheduleId, DateTime dt, string organId, int type, int prescriptionStatus, string SelectPharmacology)
        {
            try
            {
                List<SsTotalPrescription> list = new List<SsTotalPrescription>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  SELECT ");
                strSql.Append("     jpp.PrescriptionID, ");
                strSql.Append("     jpp.LabelBarCode, ");
                strSql.Append("     pat.patientName, ");
                strSql.Append("     jpp.WarkAreaID OrganizationID, ");
                strSql.Append("     org.OrganizationName, ");
                strSql.Append("     jpp.ScheduleID, ");
                strSql.Append("     jpp.ScheduleName, ");
                strSql.Append("     jpp.FinishTime, ");

                strSql.Append("   CASE jpp.Pharmacology  WHEN \"1\" THEN \"普通药物\" WHEN \"2\" THEN \"抗生素\"  WHEN \"3\" THEN \"化疗\" WHEN \"4\" THEN \"高营养输液（TPN）\" ELSE \" \" END as Pharmacology, ");

                strSql.Append("     pat.PatientNo, ");
                strSql.Append("     jpp.BedNo ");
                strSql.Append("   FROM  ");
                strSql.Append("       jp_prescription AS jpp ");
                strSql.Append("    LEFT JOIN sys_organization AS org ON org.OrganizationID = jpp.WarkAreaID ");
                strSql.Append("    LEFT JOIN sys_patient AS pat ON pat.patientId = jpp.patientId ");
                strSql.Append("    WHERE 1=1 ");
                if (type == 1)
                    strSql.Append("    AND jpp.ScanningTime IS NOT NULL ");
                else if(type == 2)
                    strSql.Append("    AND jpp.ScanningTime IS  NULL ");
                else if (type == 0)
                {
                    if (prescriptionStatus != 5)
                        strSql.Append("    AND jpp.PrescriptionStatus<>5 ");
                    else
                        strSql.Append("    AND jpp.PrescriptionStatus=5 ");
                }
                if (scheduleId != "全部")
                { //多批次一起
                    strSql.AppendFormat("  AND jpp.ScheduleID = '{0}' ", scheduleId);
                }
                if (organId != "全部" && !string.IsNullOrEmpty(organId))
                {
                    strSql.AppendFormat("  AND jpp.WarkAreaID = '{0}' ", organId);
                }
                strSql.AppendFormat("  AND jpp.FinishTime >= '{0}' ", dt);
                strSql.AppendFormat("  AND jpp.FinishTime < '{0}' ", dt.AddHours(24));
                strSql.Append("   AND jpp.IsEmptypacket <> 1    AND jpp.State = 1  ");
                strSql.AppendFormat("  AND jpp.Pharmacology in {0}  ", SelectPharmacology);
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    SsTotalPrescription item = new SsTotalPrescription();

                    
                    item.PrescriptionID = reader["PrescriptionID"].ToString();

                    StringBuilder strSql1 = new StringBuilder();
                    strSql1.Append("select DrugName,IsMenstruum from jp_prescription_detail where PrescriptionID='" + item.PrescriptionID + "'");
                    MySqlDataReader reader1 = DbHelperMySQL.ExecuteReader(strSql1.ToString());
                    while (reader1.Read())
                    {
                        if (reader1["IsMenstruum"].ToString() == "0")
                        {
                            item.MenstruumName = reader1["DrugName"].ToString();
                        }
                        else
                            item.MainName += reader1["DrugName"].ToString() + ";";
                    }
                    reader1.Close();
                    item.LabelBarCode = reader["LabelBarCode"].ToString();
                    item.PatientName = reader["patientName"].ToString();
                    item.DepartmentID = reader["OrganizationID"].ToString();
                    item.OrganizationName = reader["OrganizationName"].ToString();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    item.ScheduleName = reader["ScheduleName"].ToString();
                    item.FinishTime = reader["FinishTime"].ToString();
                    item.BedNo = reader["BedNo"].ToString();

                    item.Pharmacology = reader["Pharmacology"].ToString();
                    item.PatientNo = reader["PatientNo"].ToString();
                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public List<SsTotalPrescription> GetListUnBackDepartmentDetail(string scheduleId, DateTime dt, string organId, string SelectPharmacology)
        {
            try
            {
                List<SsTotalPrescription> list = new List<SsTotalPrescription>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  SELECT ");
                strSql.Append("     jpp.PrescriptionID, ");
                strSql.Append("     jpp.LabelBarCode, jpp.BackErrMsg,");
                strSql.Append("     pat.patientName, ");
                strSql.Append("     jpp.WarkAreaID OrganizationID, ");
                strSql.Append("     org.OrganizationName, ");
                strSql.Append("     jpp.ScheduleID, ");
                strSql.Append("     jpp.ScheduleName, ");
                strSql.Append("     jpp.FinishTime, ");

                strSql.Append("   CASE jpp.Pharmacology  WHEN \"1\" THEN \"普通药物\" WHEN \"2\" THEN \"抗生素\"  WHEN \"3\" THEN \"化疗\" WHEN \"4\" THEN \"高营养输液（TPN）\" ELSE \" \" END as Pharmacology, ");

                strSql.Append("     pat.PatientNo, ");
                strSql.Append("     jpp.BedNo ");
                strSql.Append("   FROM  ");
                strSql.Append("       jp_prescription AS jpp ");
                strSql.Append("    LEFT JOIN sys_organization AS org ON org.OrganizationID = jpp.WarkAreaID ");
                strSql.Append("    LEFT JOIN sys_patient AS pat ON pat.patientId = jpp.patientId ");
                strSql.Append("    WHERE 1=1 ");
               
                if (scheduleId != "全部")
                { //多批次一起
                    strSql.AppendFormat("  AND jpp.ScheduleID = '{0}' ", scheduleId);
                }
                if (organId != "全部" && !string.IsNullOrEmpty(organId))
                {
                    strSql.AppendFormat("  AND jpp.WarkAreaID = '{0}' ", organId);
                }
                strSql.AppendFormat("  AND jpp.FinishTime >= '{0}' ", dt);
                strSql.AppendFormat("  AND jpp.FinishTime < '{0}' ", dt.AddHours(24));
                strSql.Append("   AND jpp.IsEmptypacket <> 1    AND jpp.State = 1 and jpp.IsBackFJ=0 ");
                strSql.AppendFormat("  AND jpp.Pharmacology in {0}  ", SelectPharmacology);
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    SsTotalPrescription item = new SsTotalPrescription();
                    item.PrescriptionID = reader["PrescriptionID"].ToString();
                    StringBuilder strSql1 = new StringBuilder();
                    strSql1.Append("select DrugName,IsMenstruum from jp_prescription_detail where PrescriptionID='" + item.PrescriptionID + "'");
                    MySqlDataReader reader1 = DbHelperMySQL.ExecuteReader(strSql1.ToString());
                    while (reader1.Read())
                    {
                        if (reader1["IsMenstruum"].ToString() == "0")
                        {
                            item.MenstruumName = reader1["DrugName"].ToString();
                        }
                        else
                            item.MainName += reader1["DrugName"].ToString() + ";";
                    }
                    reader1.Close();
                    item.LabelBarCode = reader["LabelBarCode"].ToString();
                    item.PatientName = reader["patientName"].ToString();
                    item.DepartmentID = reader["OrganizationID"].ToString();
                    item.OrganizationName = reader["OrganizationName"].ToString();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    item.ScheduleName = reader["ScheduleName"].ToString();
                    item.FinishTime = reader["FinishTime"].ToString();
                    item.BedNo = reader["BedNo"].ToString();
                    item.BackErrMsg = reader["BackErrMsg"].ToString();
                    item.Pharmacology = reader["Pharmacology"].ToString();
                    item.PatientNo = reader["PatientNo"].ToString();
                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
