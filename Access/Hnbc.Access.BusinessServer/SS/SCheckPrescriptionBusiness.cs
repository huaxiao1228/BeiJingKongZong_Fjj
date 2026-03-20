using Hnbc.Tools.Logs;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.SS
{
    public class SCheckPrescriptionBusiness
    {
        private string ClinetConncectionString = ConfigurationManager.AppSettings["ClinetConncectionString"];

        #region Oracel 调用存储过程 深圳儿童医院
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pidsjIn"></param>
        /// <param name="returnVal"></param>
        /// 成功就拿到1，失败就拿到 0；异常给2
        public string ProUpdatedybz(string pidsjIn)
        {
            string Result = string.Empty;

            OracleCommand cmd = new OracleCommand();
            OracleConnection conn = new OracleConnection(ClinetConncectionString);
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "pivasBase.pro_update_scantype";
                OracleParameter[] parm = new OracleParameter[2];
                parm[0] = new OracleParameter("pidsjIn", OracleDbType.Varchar2, 40);
                parm[0].Direction = ParameterDirection.Input;
                parm[0].Value = pidsjIn;


                parm[1] = new OracleParameter("returnVal", OracleDbType.Int16, 40);
                parm[1].Direction = ParameterDirection.Output;

                for (int i = 0; i < parm.Length; i++)
                {
                    cmd.Parameters.Add(parm[i]);
                }
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                //返回参数
                int returnVal = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)(parm[1].Value)).Value);

                if (returnVal == 1)
                {
                    Result = "OK";
                }
                else
                {
                    Result = "NO";
                }
            }
            catch (Exception ex)
            {
                Result = ex.Message;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Dispose();
                cmd.Parameters.Clear();
                cmd.Dispose();
            }

            return Result;
        }
        #endregion
        /// <summary>
        /// 郑州大学第一附属医院
        /// procedure P_HC_PRESCRIPTION(a varchar,b varchar,c integer)
        ///a:【V_HC_PRESCRIPTION的HISPrescriptionID】
        ///b:【操作员工号】
        ///c:【操作流程编码》 5'分拣'，9 '贴标'， 10 '贴标核对'】
        /// </summary>
        //public void CheckPre(string aPreId, string bUserId, int cPreStatus, out int errno, out string errmsg)
        //{

        //    OracleParameter paPreId = new OracleParameter("@a", OracleDbType.Varchar2, 100);
        //    paPreId.Value = aPreId;
        //    paPreId.Direction = ParameterDirection.Input;

        //    OracleParameter pbUserId = new OracleParameter("@b", OracleDbType.Varchar2, 100);
        //    pbUserId.Value = bUserId;
        //    pbUserId.Direction = ParameterDirection.Input;

        //    OracleParameter pcPreStatus = new OracleParameter("@c", OracleDbType.Int32, 16);
        //    pcPreStatus.Value = cPreStatus;
        //    pcPreStatus.Direction = ParameterDirection.Input;

        //    OracleParameter[] Parameters = new OracleParameter[3];
        //    Parameters[0] = paPreId;
        //    Parameters[1] = pbUserId;
        //    Parameters[2] = pcPreStatus;



        //    using (OracleConnection conn = new OracleConnection(ClinetConncectionString))
        //    {
        //        try
        //        {
        //            conn.Open();
        //            OracleCommand cmd = new OracleCommand();
        //            cmd.Connection = conn;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandText = "P_HC_PRESCRIPTION";
        //            cmd.Parameters.AddRange(Parameters);
        //            int rows = cmd.ExecuteNonQuery();

        //            if (rows > 0)
        //            {
        //                errno = 1;
        //                errmsg = "OK";

        //            }
        //            else
        //            {
        //                errno = 2;
        //                errmsg = "NO";
        //            }


        //        }
        //        catch (Exception ex)
        //        {
        //            errno = 3;
        //            errmsg = ex.Message;
        //        }
        //        finally
        //        {
        //            conn.Close();
        //        }
        //    }
        //}

        /// <summary>
        /// 郑州大学第一附属医院
        /// </summary>
        /// <param name="aPreId"></param>
        /// <param name="bUserId"></param>
        /// <param name="cPreStatus"></param>
        /// <param name="errno"></param>
        /// <param name="errmsg"></param>
        public void CheckPre(string aPreId, string bUserId, int cPreStatus, out int errno, out string errmsg)
        {
            string sqlstatem = "CALL interface.p_hc_prescription   ('" + aPreId + "','" + bUserId + "','5')";
            using (OracleConnection conn = new OracleConnection(ClinetConncectionString))
            {
                try
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(sqlstatem, conn);
                    int rows = cmd.ExecuteNonQuery();
                    errno = 1;
                    errmsg = "OK";

                }
                catch (Exception ex)
                {
                    errno = 3;
                    errmsg = ex.Message;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        /// <summary>
        /// 昆明儿童医院回传
        ///GetHcBiaoqians   传入的参数：
        ///@UserGH		varchar(20),	--用户工号
        ///@RQ			varchar(10),	--日期
        ///@CurKeShiBH	varchar(20),	--当前选中的科室编号
        ///@CurPiCiS    varchar(20) ,   --当前选中的批次
        ///@HisBarCode	varchar(100)	--条码 
        ///返回参数：
        ///提示
        ///拦截
        ///语音
        /// </summary>
        public string CheckPre(string UserGH, string RQ, string CurKeShiBH, string CurPiCiS, string HisBarCode)
        {
            string Result = string.Empty;
            using (SqlConnection connection = new SqlConnection(ClinetConncectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("GetHcBiaoqians", connection);

                    cmd.Parameters.Add("@UserGH", SqlDbType.VarChar, 100);
                    cmd.Parameters["@UserGH"].Value = UserGH;
                    cmd.Parameters["@UserGH"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@RQ", SqlDbType.VarChar, 100);
                    cmd.Parameters["@RQ"].Value = RQ;
                    cmd.Parameters["@RQ"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@CurKeShiBH", SqlDbType.VarChar, 100);
                    cmd.Parameters["@CurKeShiBH"].Value = CurKeShiBH;
                    cmd.Parameters["@CurKeShiBH"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@CurPiCiS", SqlDbType.VarChar, 100);
                    cmd.Parameters["@CurPiCiS"].Value = CurPiCiS;
                    cmd.Parameters["@CurPiCiS"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@HisBarCode", SqlDbType.VarChar, 100);
                    cmd.Parameters["@HisBarCode"].Value = HisBarCode;
                    cmd.Parameters["@HisBarCode"].Direction = ParameterDirection.Input;

                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;//这里标识调用类型
                    SqlDataReader dr = cmd.ExecuteReader(); //执行SQL语句,返回结果集合
                    //int rerows = cmd.ExecuteNonQuery();//执行SQL语句,受影响的行数
                    while (dr.Read())
                    {
                        //返回结果处理
                        Result = dr["提示"].ToString();
                    }
                    dr.Close(); //关闭执行

                    return Result;

                }
                catch (Exception ex)
                {

                    Result = ex.Message;
                }
                finally
                {
                    connection.Close(); //关闭数据库
                }
                return Result;

            }


        }
        ////孝感
        ////@result='0',@msg='【失败】登录配置人失败：未找到关联用户'
        ////@result='0',@msg='【失败】您没有配置HIS用户代码，请检查！'
        ////@result='0',@msg='【失败】该输液单条码不存在，请检查！'
        ////@result='0',@msg='【失败】该输液单《用药日期》不在当前操作的范围之内，请检查！' 
        ////@result='0',@msg='【失败】该输液是'+@batch_name+'批次，不在当前操作的批次范围内' 
        ////@result='0',@msg='【失败】该输液是'+@dept_name+'科室，不在当前操作的科室范围内'
        ////@result='0',@msg='【失败】该输液单批次为'+@batch+'，但还未进行收费扫描，请先进入《收费扫描》完成操作！'
        ////@result='0',@msg='【失败】该输液单还未打印！' 
        ////@result='1',@msg='【成功】'
        /// <summary>
        /// 回传时候，需要调用PIVAS的存储过程
        /// </summary>
        /// <param name="Batches">批号</param>
        /// <param name="Deptes">科室</param>
        /// <param name="Cur_rq">用药日期</param>
        /// <param name="Barcode">条码</param>
        /// <param name="Pharmacist">分拣人</param>
        /// <param name="Result">结果</param>
        /// <param name="Msg">消息</param>
        public void CheckPre(string Batches, string Deptes, string Cur_rq, string Barcode, string Pharmacist, out string Result, out string Msg)
        {

            Result = "3";
            Msg = "存储过程执行失败";
            //返回参数 
            SqlParameter result = new SqlParameter("@result", SqlDbType.VarChar, 200);
            result.Direction = ParameterDirection.Output;
            result.Value = "";
            //返回参数
            SqlParameter msg = new SqlParameter("@msg", SqlDbType.VarChar, 2000);
            msg.Direction = ParameterDirection.Output;
            msg.Value = "";


            //  --传批次代码 --> HCWL_PIVASInfo_V Extended2
            SqlParameter batches = new SqlParameter("@batchs", SqlDbType.VarChar, 2000);
            batches.Direction = ParameterDirection.Input;
            batches.Value = Batches;
            // -- 执行科室
            SqlParameter deptes = new SqlParameter("@depts", SqlDbType.VarChar, 2000);
            deptes.Value = Deptes;


            SqlParameter keyvalue = new SqlParameter("@keyvalue", SqlDbType.VarChar, 2000);
            keyvalue.Value = "hcwl";


            SqlParameter cur_rq = new SqlParameter("@cur_rq", SqlDbType.VarChar, 2000);
            cur_rq.Value = Cur_rq;


            SqlParameter barcode = new SqlParameter("@barcode", SqlDbType.VarChar, 2000);
            barcode.Value = Barcode;


            SqlParameter pharmacist = new SqlParameter("@pharmacist", SqlDbType.VarChar, 2000);
            pharmacist.Value = Pharmacist;


            SqlParameter[] Parameters = new SqlParameter[8];
            Parameters[0] = result;
            Parameters[1] = msg;
            Parameters[2] = batches;
            Parameters[3] = deptes;
            Parameters[4] = keyvalue;
            Parameters[5] = cur_rq;
            Parameters[6] = barcode;
            Parameters[7] = pharmacist;


            using (SqlConnection conn = new SqlConnection(ClinetConncectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("ZHY_PIVAS_HBXGZXYY..zhy_014_cpfh_check_hcwl", conn);
                    //cmd.CommandText = "ZHY_PIVAS_HBXGZXYY..zhy_014_cpfh_check_hcwl";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(Parameters);
                    cmd.ExecuteNonQuery();


                    //返回参数
                    Result = Parameters[0].Value.ToString();
                    Msg = Parameters[1].Value.ToString();
                }
                catch (Exception ex)
                {
                    Result = "3";
                    Msg = ex.Message;
                }
            }
        }
        //【分拣机存储过程】
        //   ALTER PROCEDURE [dbo].[FJJ_cpfh_barcode]
        //   (
        //   @id VARCHAR(100),
        //   @result VARCHAR(2)   --OUTPUT    --0失败,1成功,
        //   @pharmacist    VARCHAR(100)
        //   @msg VARCHAR(255) --OUTPUT 分拣机的存储过程
        //   )
        //  AS
        //     分拣机的存储过程
        //   DECLARE	
        //     @result VARCHAR(10),
        //     @msg VARCHAR(255)
        /// <summary>
        /// 阳江医院回传数据
        /// </summary>
        /// <param name="preId"></param>
        /// <param name="pharmacist">用户</param>
        /// <param name="resultState"></param>
        /// <param name="resultMsg"></param>
        public void CheckPre(string preId, string pharmacist, out string resultState, out string resultMsg)
        {
            resultState = "0";
            resultMsg = "存储过程执行失败";

            //输入参数处方Id
            SqlParameter parpreId = new SqlParameter("@id", SqlDbType.VarChar, 2000);
            parpreId.Direction = ParameterDirection.Input;
            parpreId.Value = preId;
            //返回执行状态
            SqlParameter parresultState = new SqlParameter("@result", SqlDbType.VarChar, 2000);
            parresultState.Direction = ParameterDirection.Output;
            //返回状态消息内容
            SqlParameter parresultMsg = new SqlParameter("@msg", SqlDbType.VarChar, 2000);
            parresultMsg.Direction = ParameterDirection.Output;


            SqlParameter pharmacistUserId = new SqlParameter("@pharmacist", SqlDbType.VarChar, 2000);
            pharmacistUserId.Direction = ParameterDirection.Input;
            pharmacistUserId.Value = pharmacist;

            SqlParameter[] Parameters = new SqlParameter[4];
            Parameters[0] = parpreId;
            Parameters[1] = parresultState;
            Parameters[2] = parresultMsg;
            Parameters[3] = pharmacistUserId;

            using (SqlConnection conn = new SqlConnection(ClinetConncectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("FJJ_cpfh_barcode", conn);
                    //cmd.CommandText = "ZHY_PIVAS_HBXGZXYY..zhy_014_cpfh_check_hcwl";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(Parameters);
                    cmd.ExecuteNonQuery();


                    //返回参数
                    resultState = Parameters[1].Value.ToString();
                    resultMsg = Parameters[2].Value.ToString();
                }
                catch (Exception ex)
                {
                    resultState = "3";
                    resultMsg = ex.Message;
                }
            }

        }


        /// <summary>
        /// 顺德回传
        /// optype Varchar(100)设备类型：1：签贴2：分拣
        /// Barcode Varchar(100) 条码
        /// R_fjr_code Varchar(100) 分拣机打印标签时，所选择的贴签人工号
        /// R_fj_date_time Varchar(100) 分拣机打印标签时，回传贴签时间
        /// </summary>
        /// <param name="Barcode"></param>
        /// <param name="OpUser"></param>
        /// <param name="Result"></param>
        /// <param name="Msg"></param>
        public void CheckPreSD(string Barcode, string OpUser, out string Result, out string Msg)
        {

            Result = "3";
            Msg = "存储过程执行失败";

            //1贴标，2分拣
            SqlParameter optype = new SqlParameter("@optype ", SqlDbType.VarChar, 10);
            optype.Value = "2";

            SqlParameter barcode = new SqlParameter("@barcode ", SqlDbType.VarChar, 50);
            barcode.Value = Barcode;

            SqlParameter opuser = new SqlParameter("@R_fjr_code", SqlDbType.VarChar, 50);
            opuser.Value = OpUser;

            SqlParameter optime = new SqlParameter("@R_fj_date_time", SqlDbType.DateTime, 50);
            optime.Value = DateTime.Now;

            ////返回参数 
            //SqlParameter result = new SqlParameter("@code", SqlDbType.Int, 8);
            //result.Direction = ParameterDirection.Output;
            //result.Value = 0;
            ////返回参数
            //SqlParameter msg = new SqlParameter("@message ", SqlDbType.VarChar, 100);
            //msg.Direction = ParameterDirection.Output;
            //msg.Value = "";

            SqlParameter[] Parameters = new SqlParameter[4];
            Parameters[0] = optype;
            Parameters[1] = barcode;
            Parameters[2] = opuser;
            Parameters[3] = optime;
            using (SqlConnection connection = new SqlConnection(ClinetConncectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("interface_for_status", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(Parameters);
                    cmd.ExecuteNonQuery();

                    //返回参数
                    Result = "1";
                    Msg = "回传成功";
                }
                catch (Exception ex)
                {
                    Result = "3";
                    Msg = Msg + " ex:" + ex.Message;
                }
                finally
                {
                    connection.Close(); //关闭数据库
                }
            }
        }

        /// <summary>
        /// 驻马店中心医院回传
        /// </summary>
        /// <param name="opUser">员工工号</param>
        /// <param name="time">日期(10位)</param>
        /// <param name="ipAddress">ip地址</param>
        /// <param name="barcode">条码</param>
        /// <param name="result">回传信息：成功；失败:失败原因</param>
        public void zmdZXPreSD(string opUser, string time, string ipAddress, string barcode, out string result)
        {
            result = "";

            // 参数定义 - 注意存储过程的参数名
            SqlParameter paramUser = new SqlParameter("@UserGH", SqlDbType.VarChar, 20);
            paramUser.Value = opUser ?? "";

            SqlParameter paramDate = new SqlParameter("@RQ", SqlDbType.VarChar, 10); 
            paramDate.Value = time ?? "";

            SqlParameter paramIp = new SqlParameter("@IP", SqlDbType.VarChar, 20);
            paramIp.Value = ipAddress ?? "";

            SqlParameter paramBarcode = new SqlParameter("@BiaoQian", SqlDbType.VarChar);
            paramBarcode.Size = -1; // 设置为-1表示varchar(max)
            paramBarcode.Value = barcode ?? "";

            // 输出参数 - 根据存储过程定义
            SqlParameter paramResult = new SqlParameter("@ReturnMsg", SqlDbType.VarChar);
            paramResult.Size = -1; // 设置为-1表示varchar(max)
            paramResult.Direction = ParameterDirection.Output;
            paramResult.Value = "";

            SqlParameter[] parameters = new SqlParameter[5];
            parameters[0] = paramUser;
            parameters[1] = paramDate;
            parameters[2] = paramIp;
            parameters[3] = paramBarcode;
            parameters[4] = paramResult;

            using (SqlConnection connection = new SqlConnection(ClinetConncectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("dbo.HC_FenJianJi_SM_BQ", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();

                    // 获取存储过程的输出结果
                    string outputMsg = string.IsNullOrEmpty(paramResult.Value.ToString()) ? "" : paramResult.Value.ToString();// ?.ToString() ?? "";

                    // 根据输出消息设置result
                    if (string.IsNullOrEmpty(outputMsg) || outputMsg.Contains("成功"))
                    {
                        result = "1"; // 成功
                    }
                    else
                    {
                        result = outputMsg; // 返回错误信息
                    }
                }
                catch (Exception ex)
                {
                   // result = $"执行存储过程失败: {ex.Message}";
                    // 可以在这里记录日志
                    // OwnerLog.Instance.MainLog.Error($"zmdZXPreSD异常: {ex.Message}");
                }
                // finally块不需要，因为using语句会自动关闭连接
            }
        }

        /// <summary>
        /// 广州妇儿
        /// optype Varchar(100)设备类型：1：签贴2：分拣
        /// Barcode Varchar(100) 条码
        /// R_fjr_code Varchar(100) 分拣机打印标签时，所选择的贴签人工号
        /// R_fj_date_time Varchar(100) 分拣机打印标签时，回传贴签时间
        /// @result='0',@msg='【失败】该组输液为退药'
        /// @result='0',@msg='【失败】该组输液还未计费'
        /// @result='1',@msg='【失败】分拣成功'
        /// @result='2',@msg='【失败】二次调用' 
        /// </summary>
        /// <param name="Barcode"></param>
        /// <param name="OpUser"></param>
        /// <param name="Result"></param>
        /// <param name="Msg"></param>
        public void CheckPreGZFuEr(string Barcode, string OpUser, out string Result, out string Msg)
        {

            Result = "3";
            Msg = "存储过程执行失败";

            //1贴标，2分拣
            SqlParameter optype = new SqlParameter("@optype ", SqlDbType.VarChar, 10);
            optype.Value = "2";

            SqlParameter barcode = new SqlParameter("@barcode ", SqlDbType.VarChar, 50);
            barcode.Value = Barcode;

            SqlParameter opuser = new SqlParameter("@R_fjr_code", SqlDbType.VarChar, 50);
            opuser.Value = OpUser;

            SqlParameter optime = new SqlParameter("@R_fj_date_time", SqlDbType.DateTime, 50);
            optime.Value = DateTime.Now;

            //返回参数 
            SqlParameter result = new SqlParameter("@result", SqlDbType.VarChar, 200);
            result.Direction = ParameterDirection.Output;
            result.Value = "";
            //返回参数
            SqlParameter msg = new SqlParameter("@msg", SqlDbType.VarChar, 2000);
            msg.Direction = ParameterDirection.Output;
            msg.Value = "";

            SqlParameter[] Parameters = new SqlParameter[6];
            Parameters[0] = optype;
            Parameters[1] = barcode;
            Parameters[2] = opuser;
            Parameters[3] = optime;
            Parameters[4] = result;
            Parameters[5] = msg;
            using (SqlConnection connection = new SqlConnection(ClinetConncectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("interface_for_status", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(Parameters);
                    cmd.ExecuteNonQuery();

                    //返回参数
                    Result = Parameters[4].Value.ToString(); ;
                    Msg = Parameters[5].Value.ToString(); ;
                }
                catch (Exception ex)
                {
                    Result = "3";
                    Msg = Msg + " ex:" + ex.Message;
                }
                finally
                {
                    connection.Close(); //关闭数据库
                }
            }
        }
    }
}
