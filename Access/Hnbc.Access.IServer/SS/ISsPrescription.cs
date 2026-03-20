using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.IServer.SS
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISsPrescription
    {
        /// <summary>
        /// 获取批次
        /// </summary>
        /// <param name="dtTime"></param>
        /// <returns></returns>
        List<Sschedule> GetListSSchedule(DateTime dtTime);

        /// <summary>
        /// 未分拣的处方
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        List<SsSortPrescription> GetListSsSortPrescription(string scheduleId, DateTime dtTime, string selectPharmacology,int ClinetAttribute);
        /// <summary>
        /// 获取统计详细信息
        /// </summary>
        /// <returns></returns>
        List<SsTotalPrescription> GetListSscheduleDepartmentDetail(string scheduleId, DateTime dt, string organId, int type, int prescriptionStatus, string SelectPharmacology);
        List<SsTotalPrescription> GetListUnBackDepartmentDetail(string scheduleId, DateTime dt, string organId, string SelectPharmacology);
        /// <summary>
        /// 获取统计信息
        /// </summary>
        /// <returns></returns>
        List<SsTotalPrescription> GetListSscheduleDepartmentTotalQty(string scheduleId, DateTime dt, string selectPharmacology);

        /// <summary>
        /// 获取异常统计信息
        /// </summary>
        /// <returns></returns>
        List<SsExpBarCode> GetListExpBarcode(DateTime dt);
        /// <summary>
        /// ------------分拣---------------
        ///  2、分拣机初始化（分拣机单独使用初始化）
        ///  5、分拣成功
        ///  6、分拣失败
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        bool UpdateSsSortPrescription(string labelBarCode, string status);
        /// <summary>
        /// 写入异常分拣记录
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        bool InsertExpPrescription(string labelBarCode);
        /// <summary>
        /// 扫描时间
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        bool UpdateSsSortScanning(string labelBarCode);
        bool UpdateIsBack(string labelBarCode);

        /// <summary>
        /// 修改回退状态
        /// </summary>
        /// <param name="labelBarCode"></param>
        /// <returns></returns>
        bool UpdateIsBack(string labelBarCode, string msg);

    }
}
