using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.SS;
using Hnbc.DSMain.Common;
using Hnbc.Models;
using Hnbc.Models.SS;
using Hnbc.Tools.Logs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace Hnbc.SSMain.Common
{
    //数据回传，添加贴标记录
    public class WriteBack
    {
        #region 单例模式
        static object _lock = new object();
        static WriteBack _instance;
        public static WriteBack Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new WriteBack();
                        }
                    }
                }
                return _instance;
            }
        }
        #endregion
        // 启动线程 异步回传数据给Pivas
        public void StartThread()
        {
            Thread callBackThread = new Thread(CallBackStatus) { IsBackground = true };
            callBackThread.Start();
        }

        private SCheckPrescriptionBusiness sCheckPrescriptionBusiness = new SCheckPrescriptionBusiness();
        #region 构造函数
        #endregion
        //存储需要更新的处方信息队列
        private Queue CallBackQueue = Queue.Synchronized(new Queue());
        //添加回传队列
        public void AddQueue(object queue)
        {
            try
            {
                CallBackQueue.Enqueue(queue);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
        }
        //数据回传
        public void CallBackStatus()
        {
            while (true)
            {
                switch (ConfigUtil.Instance.ClinetAttribute)
                {
                    case ClinetAttribute.Default:
                        DefaultCallBack();
                        break;
                    case ClinetAttribute.JiDayy:
                        JiLinDaXueCallBack();
                        break;
                    case ClinetAttribute.ShunDe:
                        //ShunDeCallBack();
                        ZhuMaDianZXCallBack();
                        break;
                    case ClinetAttribute.GZFuEr:
                        GZFuErCallBack();
                        break;
                    case ClinetAttribute.ZhangZhouSY:
                        ZhangZhouSYCallBack();
                        break;
                    case ClinetAttribute.GangDaYY:
                        ZhangZhouSYCallBack();
                        break;
                    /*case ClinetAttribute.ZhuMaDianZX:
                        ZhuMaDianZXCallBack();
                        break;*/
                    default:
                        break;
                }
                //否则就发生死锁
                Thread.Sleep(300); //暂时定位300ms
            }
        }

        //默认回传方法
        void DefaultCallBack()
        {
        }
        void JiLinDaXueCallBack()
        {
            try
            {
                SsSortPrescription pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as SsSortPrescription : null;
                if (pre != null)
                {
                    string callBackUrl = "http://172.16.15.16:3303/api/pivas/PivasService?MethodName=HaiChuan.DispatchOrder&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"f92e7fbbea568a602354087c8a329702\",\"BarCode\": \"LabelBarCode\",\"OrderID\":\"PrescriptionID\",\"CabNo\":\"2\",\"CabLine\":\"AAA\",\"StartTime\":\"StartDateTime\",\"EndTime\":\"EndDateTime\"}";
                    //回传url
                    string url = callBackUrl.Replace("LabelBarCode", pre.LabelBarCode).Replace("EmployeeID", OwnerUser.Instance.CurrentLoginUser.EmployeeID).Replace("AAA", OwnerUser.Instance.CurrentMachine.MachineNO).Replace("PrescriptionID", pre.PrescriptionID).Replace("StartDateTime", DateTime.Now.ToString()).Replace("EndDateTime", DateTime.Now.ToString());
                    string strReturn = DbHelperWebServer.GetJsonResult(url);
                    //成功就返回一个“OK”
                    if (!strReturn.Contains("成功"))
                    {
                        string message = string.Format("调用回传接口错误，返回值{0}；条码号是：{1}", strReturn, pre.LabelBarCode);
                        //PrintError(message);
                        OwnerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                    }
                    else
                    {
                        string message = string.Format("条码号为：{0}，回传成功。", pre.LabelBarCode);
                        //PrintMessage(message); 
                        OwnerLog.Instance.MainLog.Info(message);

                    }
                }
                //else
                //{
                //    string message = string.Format("{0} 不在分拣队，不回传。", pre.LabelBarCode);
                //    //PrintError(message);
                //    OwnerLog.Instance.MainLog.Info(message);
                //}
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        void ShunDeCallBack()
        {
            //顺德
            try
            {
                SsSortPrescription pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as SsSortPrescription : null;
                if (pre != null)
                {
                    string Result;
                    string BarCode = pre.LabelBarCode;
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                    string Msg;
                    sCheckPrescriptionBusiness.CheckPreSD(BarCode, PrintUserId, out Result, out Msg);
                    if (Result.Equals("1"))
                    {
                        OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
                    }
                    else
                    {
                        OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
                    }
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }

        /// <summary>
        /// 空总回传
        /// </summary>
        void ZhuMaDianZXCallBack()
        {
            try
            {
                SsSortPrescription pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as SsSortPrescription : null;
                if (pre != null)
                {
                    string callBackUrl = ConfigurationManager.AppSettings["callBackUrl"].ToString();

                    string data = "<Root><MethodName>Hc_callback</MethodName><JsonObject><AuthorKey>HaiChuan</AuthorKey><AuthorValue>2179af9b50XXXXXX</AuthorValue><Type>2</Type><UserName>"+ OwnerUser.Instance.CurrentLoginUser.EmployeeName + "</UserName><ExecDateTime>"+System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"</ExecDateTime><PrescriptionID>"+pre.PrescriptionID+"</PrescriptionID></JsonObject></Root>";
                    string jsonString = "";
                    jsonString = DbHelperWebServer.PostJsonResult(callBackUrl, data);
                    jsonString = jsonString.Replace("null", "\"\"");
                    OwnerLog.Instance.SortLog.Info(string.Format("回传返回结果：{0}", jsonString));
                    CallBackResult result = new CallBackResult();
                    result = (CallBackResult)DbHelperWebServer.JsonToObject(jsonString, result);
                    SsPrescriptionBusiness business = new SsPrescriptionBusiness();
                    if (null != result)
                    {
                        if(result.code == "0")
                            business.UpdateIsBack(pre.PrescriptionID);
                        else
                        {
                            business.UpdateIsBack(pre.PrescriptionID,result.msg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}",
                    System.Reflection.MethodBase.GetCurrentMethod().Name, message));
            }
        }
        
        void GZFuErCallBack()
        {
            //广州市妇女儿童医疗中心
            try
            {
                SsSortPrescription pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as SsSortPrescription : null;
                if (pre != null)
                {
                    string Result;
                    string BarCode = pre.LabelBarCode;
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                    string Msg;
                    sCheckPrescriptionBusiness.CheckPreGZFuEr(BarCode, PrintUserId, out Result, out Msg);
                    //if (Result.Equals("1"))
                    //{
                    //    OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
                    //}
                    //else
                    //{
                    //    OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} OK", pre.LabelBarCode));
                    //}
                    OwnerLog.Instance.SortLog.Info(string.Format("<<PIVAS：{0} {1}", pre.LabelBarCode, Msg));
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        void ZhangZhouSYCallBack()
        {
            try
            {
                SsSortPrescription pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as SsSortPrescription : null;
                if (pre != null)
                {
                    string callBackUrl = "http://13.18.1.63:8088/api/pivas/PivasService?MethodName=HaiChuan.DispatchOrder&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"f4bf2d8b65916915e28aed75af693a9d\",\"BarCode\": \"LabelBarCode\",\"OrderID\":\"PrescriptionID\",\"CabNo\":\"2\",\"CabLine\":\"AAA\",\"StartTime\":\"StartDateTime\",\"EndTime\":\"EndDateTime\"}";
                    //回传url
                    string url = callBackUrl.Replace("LabelBarCode", pre.LabelBarCode).Replace("EmployeeID", OwnerUser.Instance.CurrentLoginUser.EmployeeID).Replace("AAA", OwnerUser.Instance.CurrentMachine.MachineNO).Replace("PrescriptionID", pre.PrescriptionID).Replace("StartDateTime", DateTime.Now.ToString()).Replace("EndDateTime", DateTime.Now.ToString());
                    string strReturn = DbHelperWebServer.GetJsonResult(url);
                    //成功就返回一个“成功”
                    if (!strReturn.Contains("成功"))
                    {
                        string message = string.Format("调用回传接口错误，返回值{0}；条码号是：{1}", strReturn, pre.LabelBarCode);
                        //PrintError(message);
                        OwnerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                    }
                    else
                    {
                        string message = string.Format("条码号为：{0}，回传成功。", pre.LabelBarCode);
                        //PrintMessage(message); 
                        OwnerLog.Instance.MainLog.Info(message);

                    }
                }
                //else
                //{
                //    string message = string.Format("{0} 不在分拣队，不回传。", pre.LabelBarCode);
                //    //PrintError(message);
                //    OwnerLog.Instance.MainLog.Info(message);
                //}
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }

    }
}
