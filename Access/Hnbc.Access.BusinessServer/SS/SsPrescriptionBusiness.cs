using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.SS
{
    public class SsPrescriptionBusiness : Business
    {

        public ISsPrescription server = null;
        public SsPrescriptionBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("SS.SsPrescriptionServer")) as ISsPrescription;
        }
        //<summary>
        //只获取当天的批号数据
        //登陆之前获取
        //</summary>
        //<param name="dtTime"></param>
        //<returns></returns>
        public List<Sschedule> GetListSSchedule(DateTime dtTime)
        {
            try
            {
                return server.GetListSSchedule(dtTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        /// <summary>
        /// 获取未分拣的数据
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        public List<SsSortPrescription> GetListSsSortPrescription(string scheduleId, DateTime dt, string selectPharmacology, int ClinetAttribute )
        {
            try
            {
                return server.GetListSsSortPrescription(scheduleId, dt, selectPharmacology, ClinetAttribute);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// 获取统计详细信息(只查未完成数据)
        /// </summary>
        /// <returns></returns>
        public List<SsTotalPrescription> GetListSscheduleDepartmentDetail(string scheduleId, DateTime dt, string organId, int type, int prescriptionStatus,string SelectPharmacology)
        {
            try
            {
                return server.GetListSscheduleDepartmentDetail(scheduleId, dt, organId, type, prescriptionStatus, SelectPharmacology);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// 获取统计详细信息(只查未完成数据)
        /// </summary>
        /// <returns></returns>
        public List<SsTotalPrescription> GetListUnBackDepartmentDetail(string scheduleId, DateTime dt, string organId, string SelectPharmacology)
        {
            try
            {
                return server.GetListUnBackDepartmentDetail(scheduleId, dt, organId, SelectPharmacology);
            }
            catch (Exception ex)
            {
                throw ex;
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
                return server.GetListSscheduleDepartmentTotalQty(scheduleId,dt, selectPharmacology);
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
                return server.GetListExpBarcode(dt);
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
                return server.UpdateSsSortPrescription(labelBarCode, status);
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
                return server.InsertExpPrescription(labelBarCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        /// <summary>
        /// 更新扫描时间
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        public bool UpdateSsSortScanning(string labelBarCode)
        {
            try
            {
                return server.UpdateSsSortScanning(labelBarCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool UpdateIsBack(string labelBarCode)
        {
            try
            {
                return server.UpdateIsBack(labelBarCode);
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
        public bool UpdateIsBack(string labelBarCode, string msg)
        {
            try
            {
                return server.UpdateIsBack(labelBarCode, msg);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
