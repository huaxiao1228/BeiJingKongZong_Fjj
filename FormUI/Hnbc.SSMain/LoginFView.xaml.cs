using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hnbc.Tools.Fpeng;
using System.Threading;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System.Windows.Media.Animation;
using Hnbc.SSMain.Common;
using System.Net;
using System.Windows.Controls.Primitives;
using VirtualKeyboard.Letter;
using Hnbc.Tools.Logs;
using System.Threading.Tasks;
using zkfvcsharp;
using Libarcsoft;
using ArcSoftFace.SDKModels;
using ArcSoftFace.Utils;
using AForge.Video.DirectShow;
using System.Configuration;
using Hnbc.Access.BusinessServer.SS;
using System.Runtime.ExceptionServices;

namespace Hnbc.SSMain
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LoginFView : Window, ILogin
    {

        //private System.Timers.Timer timer = null;

        /// <summary>
        /// 指纹登录次数
        /// </summary>
        private int Index = 0;
        /// <summary>
        /// 指纹是否已经输入
        /// </summary>
        private bool IsfgInput = false;
        /// <summary>
        /// 显示信息
        /// </summary>
        private string Msg { set; get; }

        //字符串
        private byte[] refstr;
        private byte[] matstr;
        MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        public string RegisterData { get; set; }

        //Device Handle
        private IntPtr mDevHandle = IntPtr.Zero;
        //DB Handle
        private IntPtr mDBHandle = IntPtr.Zero;
        //Last reg-fingerprint template
        private byte[] mRegFPRegTemp = null;
        //Last reg-fingerprint template length
        private int mRegFPRegTempLen = 0;
        //Last reg-fingervein templates(3 fingervein temlates)
        private byte[][] mRegFVRegTemps = new byte[3][];
        //the length of reg-fingervein template
        private int[] mRegFVTempLen = null;
        //stop thread
        private bool mbStop = true;
        //Enroll
        private bool mbRegister = false;
        //Identify(!Verify)
        private bool mbIdentify = false;
        //Enroll count
        private static int mEnrollCnt = 3;
        //Enroll index
        private int mEnrollIdx = 0;
        //register finger id(must > 0)
        private int mFingerID = 1;
        //Max template length
        private static int mMaxTempLen = 1024;

        private static int mMaxFpTempLen = 2048;

        //From handle
        IntPtr FormHandle = IntPtr.Zero;

        //Acquire info form sdk begin
        private byte[] mfpImg = null;
        private byte[] mfvImg = null;
        private int mcbFpImg = 0;
        private int mcbFvImg = 0;
        private int mfpWidth = 0;
        private int mfpHeight = 0;
        private int mfvWidth = 0;
        private int mfvHeight = 0;
        private byte[] mfpTemp = null;
        private byte[] mfvTemp = null;
        private int mfpTempLen = 0;
        private int mfvTempLen = 0;
        //prereg-fingerprint templates
        private byte[][] mPreRegFPRegTemps = new byte[3][];
        //the length of reg-fingervein template
        private int[] mPreRegFPTempLen = null;
        //Last reg-fingervein templates(3 fingervein temlates)
        private byte[][] mPreRegFVRegTemps = new byte[3][];
        //the length of reg-fingervein template
        private int[] mPreRegFVTempLen = null;
        //Acquire info form sdk end
        const int MESSAGE_CAPTURED_OK = 0x0400 + 6;

        /// <summary>
        /// 主窗体
        /// </summary>
        public MainView MainForm { set; get; }
       
        /// <summary>
        /// 按键处理：按enter键为登陆
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        bool f = false;
        void LoginView_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (txtLoginName.IsFocused)
                {
                    txtLoginName.Focus();
                    return;
                }
                if (txtLoginPwd.IsFocused)
                {
                    BtnLogin_Click(sender, e);
                }
            }
        }

        int fptimes = 1;
        private IntPtr _handle;
        bool IsRegister = false;
        bool IsDeviceOpen = false;

        /// <summary>
        /// 打开指纹设备
        /// </summary>
        public void OpenDevice()
        {
            byte[] iPwd = new byte[4];

            Fingerdll.ZAZCloseDeviceEx(_handle);
            if (Fingerdll.ZAZOpenDeviceEx(ref _handle, 2, 0, 0, 2, 0) >= 0)
            {
                IsDeviceOpen = true;
                UpdateMessage("设备打开成功");
                if (!IsRegister)
                {
                    StartValidation();
                }

                if (Msg == null)
                {
                    UpdateMessage("请录入指纹");
                }
            }
            else
            {
                UpdateMessage("打开设备失败");
            }
        }
        private string _type = string.Empty;
        /// <summary>
        /// 指纹验证
        /// </summary>
        private void StartValidation()
        {
            try
            {
                _type = "login";
                Task t1 = new Task(FGetoneimg);
                t1.Start();
            }
            catch (Exception ex)
            {
                StopThread();
                OwnerLog.Instance.MainLog.Error("LoginView.xaml.cs - FGetoneimg读取指纹信息异常，ex" + ex.ToString());
            }
        }
        ///// <summary>
        ///// 打开指纹设备
        ///// </summary>
        ///// 
        //private void OpenDevice()
        //{

        //    int fpImageSize = 0;
        //    int fvImageSize = 0;
        //    while (!mbStop)
        //    {
        //        mfpTempLen = mfpTemp.Length;
        //        mfvTempLen = mfvTemp.Length;
        //        fpImageSize = mcbFpImg;
        //        fvImageSize = mcbFvImg;
        //        int ret = zkfingervein.CaptureFingerVeinImageAndTemplate(mDevHandle, mfpImg, ref fpImageSize, mfvImg, ref fvImageSize, mfpTemp, ref mfpTempLen, mfvTemp, ref mfvTempLen);
        //        if (ret == zkfverrdef.ZKFV_ERR_OK)
        //        {
        //            if (mfpTempLen > 0 && mfvTempLen > 0)
        //            {
        //                fptimes++;
        //                //UpdateMessage("数据识别中 ");
        //                MSysFramUser sysFramUser = ComparisonFprint();
        //                if (sysFramUser != null)
        //                {
        //                    if (ConfigUtil.Instance.IsDoubleLock)
        //                    {
        //                        UpdateMessage("采集特征点成功");
        //                        if (OwnerUser.Instance.UserLoginTempI == null)
        //                        {
        //                            OwnerUser.Instance.CurrentLoginUser = sysFramUser;
        //                            OwnerUser.Instance.UserLoginTempI = sysFramUser;
        //                            UpdateMessage("用户1[" + sysFramUser.EmployeeName + "]登录成功，请输入第二登录人用户密码");
        //                        }
        //                        if (OwnerUser.Instance.UserLoginTempI != null && OwnerUser.Instance.UserLoginTempII == null)
        //                        {
        //                            //第二身份人与第一身份人，是同一人。
        //                            if (sysFramUser.UserID == OwnerUser.Instance.CurrentLoginUser.UserID)
        //                            {
        //                                UpdateMessage("第二身份人与第一身份人，是同一人", true);
                                       
        //                            }
        //                            else
        //                            {
        //                                this.Dispatcher.BeginInvoke((Action)delegate
        //                                {
        //                                    txtLoginName.Text = sysFramUser.LoginName;
        //                                    txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser.PWD);

        //                                    string mssages = "";
        //                                    if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
        //                                    {
        //                                        OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
        //                                        OwnerUser.Instance.UserLoginTempII = sysFramUser;

        //                                        try
        //                                        {
        //                                            this.Dispatcher.BeginInvoke((Action)delegate
        //                                            {

        //                                                this.DialogResult = true;
        //                                            });

        //                                        }
        //                                        catch
        //                                        {
        //                                            UpdateMessage("请再次验证指纹,或直接输入用户与密码", true);
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        UpdateMessage(mssages);
        //                                    }
        //                                });
                                        
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //验证数据库登陆权限
        //                        UpdateMessage("登录成功 ");
        //                        bool f = true;
        //                        //if (sysFramUser.OrganizationID != OwnerUser.Instance.CurrentMachine.OrganizationID)
        //                        if (sysFramUser.OrganizationID != OwnerUser.Instance.CurrentMachine.OrganizationID)
        //                        {
        //                            f = false;
        //                            if (!OwnerUser.Instance.CurrentMachine.OrganizationID.Contains(sysFramUser.OrganizationID))
        //                            {
        //                                UpdateMessage("用户无权登录当前机器,请再次验证指纹,或直接输入用户与密码", true);
        //                                return;
        //                            }
        //                            else f = true;
        //                        }
        //                        if (f)
        //                        {
        //                            this.Dispatcher.BeginInvoke((Action)delegate
        //                            {
        //                                txtLoginName.Text = sysFramUser.LoginName;
        //                                txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser.PWD);

        //                                string mssages = "";
        //                                if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
        //                                {
        //                                    OwnerUser.Instance.CurrentLoginUser = sysFramUser;
        //                                    //OwnerUser.Instance.CurrentLoginUserII = sysFramUser;

        //                                    try
        //                                    {
        //                                        this.Dispatcher.BeginInvoke((Action)delegate
        //                                        {

        //                                            this.DialogResult = true;
        //                                        });

        //                                    }
        //                                    catch
        //                                    {
        //                                        UpdateMessage("请再次验证指纹,或直接输入用户与密码", true);
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    UpdateMessage(mssages);
        //                                }
        //                            });
        //                        }
        //                    }
        //                    }
                           

        //            }
        //        }
        //        else
        //        {
        //            //UpdateMessage("未感应到手指，请重新放入 " + DateTime.Now.ToString("HH:mm:ss"), true);
        //            UpdateMessage("未感应到手指，请重新放入 ");
        //        }
        //        Thread.Sleep(200);
        //    }
        //}

        private unsafe void FGetoneimg()
        {
            UInt32 nDevAddr = 0xffffffff;
            if (Getimg(_handle, nDevAddr, 1) > 0)
            {
                GetImageByte(nDevAddr, _type);
            }
        }

        public const int IMAGE_SIZE = (256 * 288);
       
        int Getimg(IntPtr hHandle, UInt32 nDevAddr, int buffer)
        {
            if (IsDeviceOpen)
            {
                int ret = 0;
                byte[] ImgData = new byte[IMAGE_SIZE];
                int iBuffer = buffer;
                int timeout = 3000;   //定义等待超时
            /****************获取图像*********/

        BEIG1:
                if (IsDeviceOpen)
                {
                    ret = Fingerdll.ZAZGetImage(hHandle, nDevAddr);  //获取图象 
                    if (ret == 2)
                    {
                        UpdateMessage("请录入指纹");
                    }
                    else if (ret == 0)
                    {
                        UpdateMessage("获取图像成功...");
                        ret = Fingerdll.ZAZGenChar(hHandle, nDevAddr, iBuffer);  //生成模板
                        if (ret != 0)
                        {
                            UpdateMessage("请再次验证指纹,或直接输入用户与密码");
                            //return 0;
                        }
                        else
                        {
                            UpdateMessage("生成指纹特征" + buffer.ToString());
                        }
                        Thread.Sleep(10);
                    }
                    else
                    {
                        UpdateMessage("请再次验证指纹,或直接输入用户与密码");//Fingerdll.ZAZErr2Str(ret)
                        //return 0;
                    }
                    if (ret < 0)
                    {
                        timeout--;
                    }
                    if (ret == 2 || ret < 0)
                    {
                        //超时判断 
                        UpdateMessage("请录入指纹");//等待-" + timeout.ToString() + "秒
                        if (timeout < 0)
                        {
                            UpdateMessage("等待超时");
                            StopThread();
                            return 0;
                        }
                        timeout--;
                        Thread.Sleep(10); goto BEIG1;
                    }
                }
                else
                    return 0;

            BEIG2:
                if (IsDeviceOpen)
                {
                    if (ret == 0)
                    { //超时判断

                        ret = Fingerdll.ZAZGetImage(hHandle, nDevAddr);  //获取图象 
                        UpdateMessage("等待手指拿开-");
                        if (timeout < 0)
                        {
                            UpdateMessage("等待超时");
                            StopThread();
                            return 0;
                        }
                        timeout--;
                        Thread.Sleep(10);
                        goto BEIG2;
                    }
                    if (ret == 1)
                    {
                        UpdateMessage("请录入指纹"); //UpdateMessage(Fingerdll.ZAZErr2Str(ret));
                        // StopThread();
                        return 0;
                    }
                    return 1;
                }
                else
                    return 0;
            }
            else
                return 0;
        }

        int GetImageByte(UInt32 nDevAddr, string type)
        {
            byte[] ImgData = new byte[512];
            int ImgLen = 0;
            int ret = Fingerdll.ZAZUpChar(_handle, nDevAddr, 1, ref ImgData[0], ref ImgLen);
            if (ret != 0)
            {
                UpdateMessage("请再次验证指纹,或直接输入用户与密码");//Fingerdll.ZAZErr2Str(ret)
                FGetoneimg();
                return 0;
            }
            else
            {
                //图片转成字符串
                string str = ToHexString(ImgData);
                UpdateMessage("采集特征点成功");
                if (type == "login")
                {
                    MSysFramUser sysFramUser = SysHcgMain.ComparisonFpengin(ImgData);
                    if (sysFramUser != null) //匹配成功
                    {

                        this.Dispatcher.BeginInvoke((Action)delegate
                        {
                            txtLoginName.Text = sysFramUser.LoginName;
                            txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser.PWD);
                            string mssages = "";
                            if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
                            {
                                OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                                OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                                try
                                {
                                    //ICCardIDManage.Instance.OnICCardIDLogin = null;
                                    StopThread();
                                    this.DialogResult = true; 
                                }
                                catch
                                {
                                    FGetoneimg();
                                    UpdateMessage("请再次验证指纹,或直接输入用户与密码", true);
                                }
                            }
                            else
                            {
                                UpdateMessage(mssages);
                                FGetoneimg();
                            }
                        });
                    }
                    else
                    {
                        //在此处准备验证，登录验证
                        UpdateMessage("请再次验证指纹,或直接输入用户与密码", true);
                        FGetoneimg();
                    }
                }
            }
            return -1;
        }
        public string ToHexString(byte[] bytes) // 0xae00cf => "AE00CF "
        {
            string hexString = string.Empty;

            if (bytes != null)
            {

                StringBuilder strB = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++)
                {

                    strB.Append(bytes[i].ToString("X2"));

                }

                hexString = strB.ToString();

            } return hexString;

        }
        /// <summary>
        /// 16进制字节数组转字符串
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="delimiter">每个字节之间的分隔符</param>
        /// <returns></returns>
        public string ByteToHexStr(byte[] bytes, string delimiter = "")
        {
            string returnStr = "";
            if (bytes != null)
            {
                returnStr = bytes.Aggregate(returnStr, (current, t) => current + delimiter + t.ToString("X2"));
            }
            return returnStr;
        }


        private delegate void UpdateProgressBarDelegate(System.Windows.DependencyProperty dp, Object value);
        public void MyLoginManager_OnLoginSpeedOfProgress(int parValue)
        {
            UpdateProgressBarDelegate updatePbDelegate = new UpdateProgressBarDelegate(progressBar.SetValue);
            Dispatcher.Invoke(updatePbDelegate, System.Windows.Threading.DispatcherPriority.Background, new object[] { System.Windows.Controls.ProgressBar.ValueProperty, Convert.ToDouble(parValue + 1) });
        }

        public MSysFramUser ComparisonFprint()
        {
            int fpScore = 0;
            int fvScore = 0;

            string[] fingerStr = null;
            byte[] f1 = null;
            byte[] f2 = null;
            MSysFramUser sysUser = null;
            //一个用户有三个指纹，可以匹配三次。如果匹配成功，则直接使用该用户
            foreach (MSysFramUser sysFramUser in OwnerUser.Instance.SysListUser)
            {
                //指纹一 && sysFramUser.SgFingerPrint1.Trim().Length > 10
                if (!string.IsNullOrEmpty(sysFramUser.SgFingerPrint1))
                {
                    //fpScore = zkfingervein.Verify(mDBHandle, 0, mRegFPRegTemp, mRegFPRegTempLen, mfpTemp, mfpTempLen);

                    fingerStr = sysFramUser.SgFingerPrint1.Split(',');
                    if (fingerStr.Count() >= 2)
                    {
                        f1 = Convert.FromBase64String(fingerStr[0]);
                        f2 = Convert.FromBase64String(fingerStr[1]);
                        fpScore = zkfingervein.Verify(mDBHandle, 0, f1, f1.Length, mfpTemp, mfpTempLen);
                        fvScore = zkfingervein.Verify(mDBHandle, 1, f2, f2.Length, mfvTemp, mfvTempLen);
                    }
                    //else if (fingerStr.Count() >= 1)
                    //{
                    //    f1 = Convert.FromBase64String(fingerStr[0]);
                    //    fpScore = zkfingervein.Verify(mDBHandle, 0, f1, f1.Length, mfpTemp, mfpTempLen);
                    //}
                    if (fpScore >= ConfigUtil.Instance.FpengineLevel || fvScore >= 70)
                    {
                        OwnerLog.Instance.MainLog.Error("指脉登录：fpScore：" + fpScore + " fvScore：" + fvScore);
                        sysUser = sysFramUser;
                        break;
                    }
                }
                //指纹二 && sysFramUser.SgFingerPrint2.Trim().Length > 10
                if (!string.IsNullOrEmpty(sysFramUser.SgFingerPrint2))
                {
                    //byte[] f2 = Convert.FromBase64String(sysFramUser.SgFingerPrint2);
                    //fpScore = zkfingervein.Verify(mDBHandle, 0, f2, f2.Length, mfpTemp, mfpTempLen);

                    //if (fpScore >= ConfigUtil.Instance.FpengineLevel)
                    //{
                    //    UpdateMessage("指纹2: " + fpScore);
                    //    sysUser = sysFramUser;
                    //    break;
                    //}

                    fingerStr = sysFramUser.SgFingerPrint2.Split(',');
                    if (fingerStr.Count() >= 2)
                    {
                        f1 = Convert.FromBase64String(fingerStr[0]);
                        f2 = Convert.FromBase64String(fingerStr[1]);
                        fpScore = zkfingervein.Verify(mDBHandle, 0, f1, f1.Length, mfpTemp, mfpTempLen);
                        fvScore = zkfingervein.Verify(mDBHandle, 1, f2, f2.Length, mfvTemp, mfvTempLen);
                    }
                    //else if (fingerStr.Count() >= 1)
                    //{
                    //    f1 = Convert.FromBase64String(fingerStr[0]);
                    //    fpScore = zkfingervein.Verify(mDBHandle, 0, f1, f1.Length, mfpTemp, mfpTempLen);
                    //}
                    if (fpScore >= ConfigUtil.Instance.FpengineLevel || fvScore >= 70)
                    {
                        OwnerLog.Instance.MainLog.Error("指脉登录：fpScore：" + fpScore + " fvScore：" + fvScore);
                        sysUser = sysFramUser;
                        break;
                    }
                }
                //指纹三&& sysFramUser.SgFingerPrint3.Trim().Length > 10
                if (!string.IsNullOrEmpty(sysFramUser.SgFingerPrint3))
                {
                    fingerStr = sysFramUser.SgFingerPrint3.Split(',');
                    if (fingerStr.Count() >= 2)
                    {
                        f1 = Convert.FromBase64String(fingerStr[0]);
                        f2 = Convert.FromBase64String(fingerStr[1]);
                        fpScore = zkfingervein.Verify(mDBHandle, 0, f1, f1.Length, mfpTemp, mfpTempLen);
                        fvScore = zkfingervein.Verify(mDBHandle, 1, f2, f2.Length, mfvTemp, mfvTempLen);
                    }
                    if (fpScore >= ConfigUtil.Instance.FpengineLevel || fvScore >= 70)
                    {
                        OwnerLog.Instance.MainLog.Error("指脉登录：fpScore：" + fpScore + " fvScore：" + fvScore);
                        sysUser = sysFramUser;
                        break;
                    }
                }
            }
            UpdateMessage("匹配值: fpScore:" + fpScore + " fvScore:" + fvScore);
            return sysUser;
        }


        public void UpdateMessage(string msg, bool IsDelay = false)
        {
            if (msg != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate { labMessage.Content = msg; });

                if (IsDelay)
                {
                    Thread.Sleep(1000);
                }

            }
        }

        //是否已经点击
        bool isClick = false;
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            bool IsAutoLogin = ConfigUtil.Instance.IsAutoLogin;
            string name = txtLoginName.Text;
            string pass = txtLoginPwd.Password;
            if (IsAutoLogin && (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass)))
            {
                name = "admin";
                pass = "123456";
            }
            if (string.IsNullOrEmpty(name))
            {
                UpdateMessage("用户名不能为空");
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                UpdateMessage("密码不能为空");
                return;
            }
            try
            {
                //加密
                string pwdCode = PasswordEncryption.Instance.Encode(pass);
                MSysFramUser sysFramUser = SysHcgMain.Login(name.ToLower(), pwdCode);
                string message = "用户无权登录当前机器!";
                if (sysFramUser != null)
                {
                    bool f = true;
                    if (sysFramUser.OrganizationID != OwnerUser.Instance.CurrentMachine.OrganizationID)
                    {
                        f = false;
                        if (!OwnerUser.Instance.CurrentMachine.OrganizationID.Contains(sysFramUser.OrganizationID))
                        {
                            UpdateMessage1(message);
                            return;
                        }
                        else f = true;
                    }
                    if (f)
                    {
                        if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out message))
                        {
                            progressBar.Value = 100;
                            OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                            OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                            //Fpengine.CloseDevice();
                            StopThread();
                            this.DialogResult = true;

                        }
                        else
                        {
                            UpdateMessage(message);
                        }
                    }
                }
                else
                {
                    UpdateMessage1("用户名或密码错误!");
                    txtLoginName.Focus();
                }
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Info("BtnLogin_Click()：" + ex.ToString());
            }
        }


        int ftcnt = 700;//5.24 100
        bool lf = false;
        private static object lflk = new object();

        int ftimes = 0;
        //MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        //private Priority pr = null;
        float ff = float.Parse(ConfigurationManager.AppSettings["flevel"].ToString());

        
        private static object prlk = new object();
        
        private void StopFcThread()
        {
            try
            {
                if (videoCaptureDevice == null)
                {
                    return;
                }
                videoCaptureDevice.SignalToStop();
            }
            catch (Exception ex) { }
        }

        private static object ilk = new object();
        MSysFramUser sysFramUser = null;

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            isClick = false;
            //OwnerUser.Instance.CurrentLoginUser = null;
            //OwnerUser.Instance.CurrentLoginUserII = null;
            ////关闭指纹,
            StopThread();
            //经过协商，取消 关闭登录窗体
            Close();
            //Environment.Exit(0);
        }

        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //  base.DragMove();
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                if (ConfigUtil.Instance.EnableFaceLogin)
                {
                    StopFcThread();
                }
                StopThread();

                //zkfingervein.Terminate();

               
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Error("关闭线程失败，e" + ex.ToString());
            }
        }

        public bool isFirstMap { get; set; }
        void txtSearch_Loaded(object sender, RoutedEventArgs e)
        {
            _rootGrid = txtLoginName.Template.FindName("root", txtLoginName) as Grid;
            _popupSuggestion = txtLoginName.Template.FindName("PART_Popup", txtLoginName) as Popup;
            _listSuggestion = txtLoginName.Template.FindName("PART_ItemList", txtLoginName) as ListBox;
            _listSuggestion.DisplayMemberPath = "LoginName";
            _listSuggestion.MaxHeight = 150;
            txtLoginName.PreviewKeyDown += new KeyEventHandler(txtSearch_PreviewKeyDown);

            txtLoginName.LostFocus += new RoutedEventHandler(txtSearch_LostFocus);
            txtLoginName.GotFocus += txtLoginName_GotFocus;
            _listSuggestion.PreviewMouseDown += new MouseButtonEventHandler(_listSuggestion_PreviewMouseDown);
            _listSuggestion.KeyDown += new KeyEventHandler(_listSuggestion_KeyDown);

            _popupSuggestion.CustomPopupPlacementCallback += new CustomPopupPlacementCallback(Repositioning);

            bool prevState = false;
            this.Deactivated += (s1, e1) =>
            {
                prevState = _popupSuggestion.IsOpen;
                _popupSuggestion.IsOpen = false;
            };
            this.Activated += (s1, e1) => _popupSuggestion.IsOpen = prevState;

            _interval.AutoReset = true;

            _interval.Elapsed += (s1, e1) =>
            {
                _interval.Stop();
                _isKeyEvent = false;

                string input = string.Empty;
                txtLoginName.Dispatcher.Invoke(new Action(() => input = txtLoginName.Text));
                if (input != string.Empty)
                {
                    var lst = OwnerUser.Instance.SysListUser.FindAll(p => p.LoginName.ToLower().Contains(input.ToLower()));

                    //if (lst.Count > 4)
                    //{
                    //    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.Height = 150));
                    //}
                    //else
                    //{
                    //    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.MaxHeight = 150));
                    //}

                    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.ItemsSource = lst));
                    _popupSuggestion.Dispatcher.Invoke(new Action(() => _popupSuggestion.IsOpen = lst.Count > 0));

                }
            };
        }

        void txtLoginName_GotFocus(object sender, RoutedEventArgs e)
        {
            KeyBoardHelper.HideInputPanel();
        }

        private void StopThread()
        {
            try
            {
                //if (IsDeviceOpen)
                //{
                //    IsDeviceOpen = false;
                //    Fingerdll.ZAZCloseDeviceEx(_handle);
                //}
            }
            catch (Exception ex)
            {
                //Fingerdll.ZAZCloseDeviceEx(_handle); 
                OwnerLog.Instance.MainLog.Error("RegisterForm.xaml.cs 关闭线程失败，ex" + ex.ToString());
            }
           
        }

        //private void ImageGrabbedProcess(object sender, System.Windows.Forms.PaintEventArgs arg)
        //{ }
        int rt = 0;
        int grab = 0;
        private void ImageGrabbedProcess(object sender, System.Windows.Forms.PaintEventArgs arg)
        {
            if (video.IsRunning)
            {
                System.Drawing.Bitmap bitmap = video.GetCurrentVideoFrame();
                try
                {
                    if (bitmap == null || SysMemory.Instance.Pr == null || SysMemory.Instance.Pr.vEngine == null)
                    {
                        return;
                    }
                    //if (!SysMemory.Instance.IsFace)
                    //    return;
                    ASF_MultiFaceInfo multiFaceInfo = FaceUtil.DetectFace(SysMemory.Instance.Pr.vEngine, bitmap);
                    ASF_SingleFaceInfo maxFace = FaceUtil.GetMaxFace(multiFaceInfo);
                    //绘画人脸框
                    MRECT rect = maxFace.faceRect;
                    System.Drawing.Graphics g = arg.Graphics;
                    float offsetX = float.Parse(video.Width.ToString()) * 1f / bitmap.Width;
                    float offsetY = float.Parse(video.Height.ToString()) * 1f / bitmap.Height;
                    float x = rect.left * offsetX - 5;
                    float width = rect.right * offsetX - x;
                    float y = rect.top * offsetY - 10;
                    float height = rect.bottom * offsetY - y;
                    g.DrawRectangle(System.Drawing.Pens.CadetBlue, x, y, width, height);
                    if (SysMemory.Instance.Pr.isLock == false)
                    {
                        SysMemory.Instance.Pr.isLock = true;
                        ftimes++;
                        ThreadPool.QueueUserWorkItem(new WaitCallback(delegate
                        {
                            lock (prlk)
                            {
                                try
                                {
                                    bool IsMan = false;
                                    ImageInfo imageInfo = ImageUtil.ReadBMP(bitmap);
                                    if (imageInfo == null)
                                    {
                                        return;
                                    }
                                    int retCode_Liveness = -1;
                                    //获取人脸具体数据
                                    ASF_LivenessInfo liveInfo = FaceUtil.LivenessInfo_RGB(SysMemory.Instance.Pr.pEngine, imageInfo, multiFaceInfo, out retCode_Liveness);

                                    if (retCode_Liveness == 0 && liveInfo.num > 0)
                                    {
                                        int isLive = MemoryUtil.PtrToStructure<int>(liveInfo.isLive);
                                        IsMan = (isLive == 1) ? true : false;
                                    }
                                    if (imageInfo != null)
                                    {
                                        MemoryUtil.Free(imageInfo.imgData);
                                    }

                                    if (IsMan)
                                    {
                                        IntPtr feature = FaceUtil.ExtractFeature(SysMemory.Instance.Pr.pEngine, bitmap, maxFace);
                                        float similarity = 0f;

                                        string result = SysMemory.Instance.Pr.compareFeature(feature, ff, out similarity);

                                        MSysFramUser sysFramUsert = null;
                                        if (!string.IsNullOrEmpty(result))
                                        {
                                            foreach (MSysFramUser sysFramUser0 in OwnerUser.Instance.SysListUser)
                                            {
                                                if (sysFramUser0.EmployeeID == result)
                                                {
                                                    if (OwnerUser.Instance.UserLoginTempI == null)
                                                    {
                                                        this.Dispatcher.BeginInvoke((Action)delegate
                                                        {
                                                            if (OwnerUser.Instance.UserLoginTempI == null)
                                                            {
                                                                txtLoginName.Text = sysFramUser0.LoginName;
                                                                OwnerUser.Instance.CurrentLoginUser = sysFramUser0;
                                                                OwnerUser.Instance.CurrentLoginUserII = sysFramUser0;
                                                                OwnerUser.Instance.UserLoginTempI = sysFramUser0;
                                                                sysFramUsert = sysFramUser0;
                                                                ftimes = 0;
                                                                string mssages = "";
                                                                if (SysHcgMain.LoginLoad(OwnerUser.Instance.UserLoginTempI, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
                                                                {
                                                                    try
                                                                    {
                                                                        OwnerUser.Instance.CurrentLoginUserII = OwnerUser.Instance.CurrentLoginUser;

                                                                        OwnerUser.Instance.UserLoginTempII = OwnerUser.Instance.CurrentLoginUser;
                                                                        OwnerLog.Instance.MainLog.Error(OwnerUser.Instance.CurrentLoginUser.LoginName + "_" + OwnerUser.Instance.CurrentLoginUser.UserID);
                                                                        this.DialogResultEx = true;
                                                                        this.DialogResult = true;
                                                                    }
                                                                    catch
                                                                    {

                                                                    }
                                                                }
                                                            }

                                                        });
                                                        break;
                                                    }
                                                }
                                            }
                                        }

                                    }
                                    else
                                    {
                                        if (ftimes > ftcnt)
                                        {
                                            try
                                            {
                                                OwnerUser.Instance.CurrentLoginUser = null;
                                                OwnerUser.Instance.CurrentLoginUserII = null;
                                              
                                                this.Dispatcher.BeginInvoke((Action)delegate
                                                {
                                                    BtnCancle_Click(null, null);
                                                });

                                            }
                                            catch
                                            { }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    OwnerLog.Instance.MainLog.Error(" last1" + ex.ToString());
                                    this.Dispatcher.BeginInvoke((Action)delegate
                                    {
                                        BtnCancle_Click(null, null);
                                    });
                                }
                                finally
                                {
                                    if (bitmap != null)
                                    {
                                        bitmap.Dispose();
                                    }
                                    SysMemory.Instance.Pr.isLock = false;
                                }
                            }
                        }));
                    }
                }
                catch (Exception al)
                {
                    OwnerLog.Instance.MainLog.Error(" last0" + al.ToString());

                    this.Dispatcher.Invoke((Action)delegate
                    {
                        // this.DialogResult = false;
                        BtnCancle_Click(null, null);
                    }
                    );
                }
            }
        }
        private Popup _popupSuggestion;
        private ListBox _listSuggestion;
        private Grid _rootGrid;
        System.Timers.Timer _interval = new System.Timers.Timer(300);
        bool _isKeyEvent = false;
        private CustomPopupPlacement[] Repositioning(Size popupSize, Size targetSize, Point offset)
        {
            return new CustomPopupPlacement[] {
                new CustomPopupPlacement(new Point((0.01 - offset.X), (_rootGrid.ActualHeight - offset.Y)), PopupPrimaryAxis.None) };
        }
        void _listSuggestion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.OriginalSource is ListBoxItem)
            {
                ListBoxItem tb = e.OriginalSource as ListBoxItem;

                e.Handled = true;
                switch (e.Key)
                {
                    case Key.Enter:
                        txtLoginName.Text = (tb.Content as string);
                        UpdateSource();
                        break;
                    default: e.Handled = false;
                        break;
                }
                if (e.Handled)
                {
                    Keyboard.Focus(txtLoginName);
                    _popupSuggestion.IsOpen = false;
                    txtLoginName.Select(txtLoginName.Text.Length, 0);
                }
            }
        }

        void _listSuggestion_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                TextBlock tb = e.OriginalSource as TextBlock;
                if (tb != null)
                {
                    txtLoginName.Text = tb.Text;
                    txtLoginName.SelectionStart = txtLoginName.Text.Length;
                    UpdateSource();
                    _popupSuggestion.IsOpen = false;
                    e.Handled = true;
                    //启动指纹
                    txtLoginPwd.Focus();
                }
            }
        }

        void UpdateSource()
        {
            if (this.GetBindingExpression(TextBox.TextProperty) != null)
                this.GetBindingExpression(TextBox.TextProperty).UpdateSource();
        }

        int testTimes = 0;
        private static object flk = new object();

        //加载窗体
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConfigUtil.Instance.EnableFaceLogin)
                Init();
        }
        //摄像头变量
        private VideoCaptureDevice videoCaptureDevice = null;
        public string checkDevice = "";
        //初始化摄像头
        private void Init()
        {
            try
            {
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    FilterInfoCollection filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                    if (!string.IsNullOrEmpty(checkDevice))
                    {
                        foreach (FilterInfo filter in filterInfoCollection)
                        {
                            if (filter.MonikerString.Contains(checkDevice))
                            {
                                videoCaptureDevice = new VideoCaptureDevice(filter.MonikerString);
                                video.VideoSource = videoCaptureDevice;
                                video.Start();
                            }
                        }
                    }
                    else
                    {
                        videoCaptureDevice = new VideoCaptureDevice(filterInfoCollection[0].MonikerString);
                        video.VideoSource = videoCaptureDevice;
                        videoCaptureDevice.Start();

                    }
                });

                
            }
            catch (Exception ex) { OwnerLog.Instance.MainLog.Error(" Facelogin:" + ex.ToString()); }
        }

        void txtSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            _isKeyEvent = true;

            if (_listSuggestion.Items.Count > 0 && !(e.OriginalSource is ListBoxItem))
                switch (e.Key)
                {
                    case Key.Up:
                    case Key.Down:
                    case Key.Prior:
                    case Key.Next:
                        _listSuggestion.Focus();
                        _listSuggestion.SelectedIndex = 0;
                        ListBoxItem lbi = _listSuggestion.ItemContainerGenerator.ContainerFromIndex(
                            _listSuggestion.SelectedIndex) as ListBoxItem;
                        lbi.Focus();
                        _isKeyEvent = false;
                        e.Handled = true;
                        break;

                }
        }

        void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            _isKeyEvent = false;
            _interval.Close();


        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            var link = e.Source as Hyperlink;
            if (link.NavigateUri == null) return;

            System.Diagnostics.Process.Start(link.NavigateUri.AbsoluteUri);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isKeyEvent)
            {
                _interval.Stop();
                _interval.Start();
            }
        }

        

        public bool? DialogResultEx { set; get; }
        private void ICCardLogin(MSysFramUser model)
        {
            if (model != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    this.txtLoginName.Text = model.LoginName;
                    this.txtLoginPwd.Password = model.PWD;

                    string mssages = "";
                    if (SysHcgMain.LoginLoad(model, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
                    {
                        OwnerUser.Instance.CurrentLoginUser = model;
                        OwnerUser.Instance.CurrentLoginUserII = model;
                        //登录成功
                        //Fpengine.CloseDevice();
                        StopThread();
                        try
                        {
                            Close();
                        }
                        catch
                        {
                            //ICCardIDManage.Instance.Start();
                            UpdateMessage("DialogResult 失败", true);
                        }
                    }
                    else
                    {
                        UpdateMessage(mssages);
                    }
                });
            }
            else
            {
                //ICCardIDManage.Instance.Start();
                UpdateMessage("请再次刷IC卡,或直接输入用户与密码", true);
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                switch (btn.Tag.ToString())
                {
                   
                    case "BtnCancle":
                        isClick = false;
                        //关闭指纹,
                        StopThread();
                        //经过协商，取消 关闭登录窗体
                        Close();
                        break;
                    case "BtnCancle1":
                         isClick = false;
                        ////关闭指纹,
                        StopThread();
                        //经过协商，取消 关闭登录窗体
                        Close();
                        break;
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public LoginFView(MainView minWindow)
        {
            InitializeComponent();
            this.Loaded += RegisterForm_Loaded;
            this.Owner = minWindow;
            this.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            MainForm = minWindow;
        }

        void RegisterForm_Loaded(object sender, RoutedEventArgs e)
        {
           
            try
            {
                if (ConfigUtil.Instance.IsDoubleLock)
                {
                    this.LoginChance.Visibility = Visibility.Hidden;
                    this.LoginChance2.Visibility = Visibility.Hidden;
                    this.LoginChance1.Visibility = Visibility.Visible;
                }
                else
                {
                    if (ConfigUtil.Instance.EnableFaceLogin)
                    {
                        if (ConfigUtil.Instance.IsUserNameLogin)
                        {
                            this.LoginChance.Visibility = Visibility.Visible;
                            this.LoginChance1.Visibility = Visibility.Hidden;
                            this.LoginChance2.Visibility = Visibility.Hidden;
                            this.LoginChance3.Visibility = Visibility.Hidden;
                        }
                        else
                        {
                            this.LoginChance.Visibility = Visibility.Hidden;
                            this.LoginChance1.Visibility = Visibility.Hidden;
                            this.LoginChance3.Visibility = Visibility.Hidden;
                            this.LoginChance2.Visibility = Visibility.Visible;
                        }
                    }
                    else
                    {
                        if (ConfigUtil.Instance.IsUserNameLogin)
                        {
                            this.LoginChance.Visibility = Visibility.Hidden;
                            this.LoginChance1.Visibility = Visibility.Visible;
                            this.LoginChance2.Visibility = Visibility.Hidden;
                            this.LoginChance3.Visibility = Visibility.Hidden;
                        }
                        else
                        {
                            this.LoginChance.Visibility = Visibility.Hidden;
                            this.LoginChance1.Visibility = Visibility.Hidden;
                            this.LoginChance2.Visibility = Visibility.Hidden;
                            this.LoginChance3.Visibility = Visibility.Visible;
                        }
                        
                    }
                }
            }
            catch (Exception ex) { }
           
        }
        private void Button_TouchDown(object sender, TouchEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                this.FaceLogin.Visibility = Visibility.Visible;
                Window_Loaded(null, null);
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_TouchDown_1(object sender, TouchEventArgs e)
        {
            try
            {

                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                this.FigerLogin.Visibility = Visibility.Visible;
                refstr = new Byte[512];
                matstr = new Byte[512];
                mRegFVTempLen = new int[mEnrollCnt];
                mPreRegFPTempLen = new int[mEnrollCnt];
                mPreRegFVTempLen = new int[mEnrollCnt];
                mfpTemp = new byte[mMaxFpTempLen];
                mfvTemp = new byte[mMaxTempLen];
                mRegFPRegTemp = new byte[mMaxFpTempLen];
                mRegFPRegTempLen = 0;
                for (int i = 0; i < mEnrollCnt; i++)
                {
                    mRegFVRegTemps[i] = new byte[mMaxTempLen];
                    mPreRegFPRegTemps[i] = new byte[mMaxFpTempLen];
                    mPreRegFVRegTemps[i] = new byte[mMaxTempLen];
                    mRegFVTempLen[i] = 0;
                    mPreRegFPTempLen[i] = 0;
                    mPreRegFVTempLen[i] = 0;
                }
                int ret = zkfverrdef.ZKFV_ERR_OK;
                mFingerID = 1;
                if (zkfverrdef.ZKFV_ERR_OK != (ret = zkfingervein.Init()))
                {
                    UpdateMessage("Init failed! retcode=" + ret.ToString());
                    return;
                }
                int nCount = zkfingervein.GetDeviceCount();
                if (nCount <= 0)
                {
                    UpdateMessage("No device connected!");
                    zkfv.Terminate();
                    return;
                }
                if (IntPtr.Zero != mDevHandle)
                {
                    UpdateMessage("Please close device first!");
                    return;
                }

                mDevHandle = zkfingervein.OpenDevice(0);
                if (IntPtr.Zero == mDevHandle)
                {
                    UpdateMessage("Open device failed!");
                    return;
                }
                mDBHandle = zkfingervein.DBInit(mDevHandle);
                if (IntPtr.Zero == mDBHandle)
                {
                    UpdateMessage("Init DB failed!");
                    zkfv.CloseDevice(mDevHandle);
                    mDevHandle = IntPtr.Zero;
                    return;
                }
                byte[] retParam = new byte[4];
                int retSize = 4;
                ret = 0;
                byte[] nFullWidth = new byte[4];
                byte[] nFullHeight = new byte[4];
                zkfingervein.GetParameters(mDevHandle, 1, nFullWidth, ref retSize);
                retSize = 4;
                zkfingervein.GetParameters(mDevHandle, 2, nFullHeight, ref retSize);
                int nFullWidth1 = System.BitConverter.ToInt32(nFullWidth, 0);
                int nFullHeight1 = System.BitConverter.ToInt32(nFullHeight, 0);
                mfpWidth = nFullWidth1 & 0xFFFF;
                mfpHeight = nFullHeight1 & 0xFFFF;
                mfvWidth = (nFullWidth1 >> 16) & 0xFFFF;
                mfvHeight = (nFullHeight1 >> 16) & 0xFFFF;
                mfvImg = new byte[mfvWidth * mfvHeight];
                mfpImg = new byte[mfpWidth * mfpHeight];
                mcbFpImg = mfpWidth * mfpHeight;
                mcbFvImg = mfvWidth * mfvHeight;
                mbRegister = true;
                mbStop = false;
                UpdateMessage("设备打开成功");
                // 先打开设备
                Thread t = new Thread(OpenDevice);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_TouchDown_2(object sender, TouchEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                if (ConfigUtil.Instance.IsDoubleLock)
                {
                    this.UserLogin.Visibility = Visibility.Hidden;
                    this.UserLogin2.Visibility = Visibility.Visible;
                }
                else
                {
                    this.UserLogin.Visibility = Visibility.Visible;
                    this.UserLogin2.Visibility = Visibility.Hidden;
                }
                //txtLoginName.Focus();
                KeyUp += new KeyEventHandler(LoginView_KeyUp);
                Button btn = sender as Button;
            }
            catch (Exception ex)
            {

            }
        }

        private void BtnCancle11_TouchDown(object sender, TouchEventArgs e)
        {
            isClick = false;
            ////关闭指纹,
            StopThread();
            //经过协商，取消 关闭登录窗体
            Close();
        }

        private void BtnCancle12_TouchDown(object sender, TouchEventArgs e)
        {
            isClick = false;
            ////关闭指纹,
            StopThread();
            //经过协商，取消 关闭登录窗体
            Close();
        }

        public void UpdateMessage2(string msg, bool IsDelay = false)
        {
            if (msg != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate { labMessage2.Content = msg; });

                if (IsDelay)
                {
                    Thread.Sleep(1000);
                }

            }
        }
        public void UpdateMessage1(string msg, bool IsDelay = false)
        {
            if (msg != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate { labMessage1.Content = msg; });

                if (IsDelay)
                {
                    Thread.Sleep(1000);
                }

            }
        }
        private void BtnLogin2_Click(object sender, RoutedEventArgs e)
        {
            if (OwnerUser.Instance.CurrentLoginUser == null)
            {
                UpdateMessage2("请先验证第一用户");
                return;
            }

            if (txtLoginName2.Text == "" || txtLoginName2.Text == null)
            {
                UpdateMessage2("用户名2不能为空");
                return;
            }

            if (txtLoginPwd2.Password == "" || txtLoginPwd2.Password == null)
            {
                UpdateMessage2("密码2不能为空");
                return;
            }


            string pwdCodeII = PasswordEncryption.Instance.Encode(txtLoginPwd2.Password);
            MSysFramUser sysFramUserII = SysHcgMain.Login(this.txtLoginName2.Text, pwdCodeII);
            if (sysFramUserII == null)
            {
                UpdateMessage2("用户2账号或密码错误!");
                txtLoginName2.Focus();
                return;
            }
            if (OwnerUser.Instance.CurrentLoginUser.UserID == sysFramUserII.UserID)
            {
                UpdateMessage2("用户1与用户2是同一个人!");
                return;
            }
            string message = "";
            if (SysHcgMain.LoginLoad(OwnerUser.Instance.CurrentLoginUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out message))
            {
                progressBar.Value = 100;
                OwnerUser.Instance.CurrentLoginUserII = sysFramUserII;
                OwnerUser.Instance.UserLoginTempII = sysFramUserII;
                StopThread();
                this.DialogResult = true;
                this.DialogResultEx = true;

            }
        }

        private void BtnLogin3_TouchDown(object sender, TouchEventArgs e)
        {
            if (txtLoginName1.Text == "" || txtLoginName1.Text == null)
            {
                UpdateMessage2("用户名1不能为空");
                return;
            }

            if (txtLoginPwd1.Password == "" || txtLoginPwd1.Password == null)
            {
                UpdateMessage2("密码1不能为空");
                return;
            }

            //加密
            string pwdCode = PasswordEncryption.Instance.Encode(txtLoginPwd1.Password);
            MSysFramUser sysFramUser = SysHcgMain.Login(txtLoginName1.Text, pwdCode);
            if (sysFramUser == null)
            {
                UpdateMessage2("用户1或密码错误!");
                txtLoginName.Focus();
                return;
            }

            OwnerUser.Instance.CurrentLoginUser = sysFramUser;
            OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
            OwnerUser.Instance.UserLoginTempI = sysFramUser;

            UpdateMessage2("用户1[" + sysFramUser.EmployeeName + "]登录成功");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                if (ConfigUtil.Instance.IsDoubleLock)
                {
                    this.UserLogin.Visibility = Visibility.Hidden;
                    this.UserLogin2.Visibility = Visibility.Visible;
                }
                else
                {
                    this.UserLogin.Visibility = Visibility.Visible;
                    this.UserLogin2.Visibility = Visibility.Hidden;
                }
                //txtLoginName.Focus();
                KeyUp += new KeyEventHandler(LoginView_KeyUp);
                Button btn = sender as Button;
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                this.FaceLogin.Visibility = Visibility.Visible;
                Window_Loaded(null, null);
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                if (ConfigUtil.Instance.IsDoubleLock)
                {
                    this.UserLogin.Visibility = Visibility.Hidden;
                    this.UserLogin2.Visibility = Visibility.Visible;
                }
                else
                {
                    this.UserLogin.Visibility = Visibility.Visible;
                    this.UserLogin2.Visibility = Visibility.Hidden;
                }
                //txtLoginName.Focus();
                KeyUp += new KeyEventHandler(LoginView_KeyUp);
                Button btn = sender as Button;
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {

                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                this.FigerLogin.Visibility = Visibility.Visible;
                //refstr = new Byte[512];
                //matstr = new Byte[512];
                //mRegFVTempLen = new int[mEnrollCnt];
                //mPreRegFPTempLen = new int[mEnrollCnt];
                //mPreRegFVTempLen = new int[mEnrollCnt];
                //mfpTemp = new byte[mMaxFpTempLen];
                //mfvTemp = new byte[mMaxTempLen];
                //mRegFPRegTemp = new byte[mMaxFpTempLen];
                //mRegFPRegTempLen = 0;
                //for (int i = 0; i < mEnrollCnt; i++)
                //{
                //    mRegFVRegTemps[i] = new byte[mMaxTempLen];
                //    mPreRegFPRegTemps[i] = new byte[mMaxFpTempLen];
                //    mPreRegFVRegTemps[i] = new byte[mMaxTempLen];
                //    mRegFVTempLen[i] = 0;
                //    mPreRegFPTempLen[i] = 0;
                //    mPreRegFVTempLen[i] = 0;
                //}
                //int ret = zkfverrdef.ZKFV_ERR_OK;
                //mFingerID = 1;
                //if (zkfverrdef.ZKFV_ERR_OK != (ret = zkfingervein.Init()))
                //{
                //    UpdateMessage("Init failed! retcode=" + ret.ToString());
                //    return;
                //}
                //int nCount = zkfingervein.GetDeviceCount();
                //if (nCount <= 0)
                //{
                //    UpdateMessage("No device connected!");
                //    zkfv.Terminate();
                //    return;
                //}
                //if (IntPtr.Zero != mDevHandle)
                //{
                //    UpdateMessage("Please close device first!");
                //    return;
                //}

                //mDevHandle = zkfingervein.OpenDevice(0);
                //if (IntPtr.Zero == mDevHandle)
                //{
                //    UpdateMessage("Open device failed!");
                //    return;
                //}
                //mDBHandle = zkfingervein.DBInit(mDevHandle);
                //if (IntPtr.Zero == mDBHandle)
                //{
                //    UpdateMessage("Init DB failed!");
                //    zkfv.CloseDevice(mDevHandle);
                //    mDevHandle = IntPtr.Zero;
                //    return;
                //}
                //byte[] retParam = new byte[4];
                //int retSize = 4;
                //ret = 0;
                //byte[] nFullWidth = new byte[4];
                //byte[] nFullHeight = new byte[4];
                //zkfingervein.GetParameters(mDevHandle, 1, nFullWidth, ref retSize);
                //retSize = 4;
                //zkfingervein.GetParameters(mDevHandle, 2, nFullHeight, ref retSize);
                //int nFullWidth1 = System.BitConverter.ToInt32(nFullWidth, 0);
                //int nFullHeight1 = System.BitConverter.ToInt32(nFullHeight, 0);
                //mfpWidth = nFullWidth1 & 0xFFFF;
                //mfpHeight = nFullHeight1 & 0xFFFF;
                //mfvWidth = (nFullWidth1 >> 16) & 0xFFFF;
                //mfvHeight = (nFullHeight1 >> 16) & 0xFFFF;
                //mfvImg = new byte[mfvWidth * mfvHeight];
                //mfpImg = new byte[mfpWidth * mfpHeight];
                //mcbFpImg = mfpWidth * mfpHeight;
                //mcbFvImg = mfvWidth * mfvHeight;
                //mbRegister = true;
                //mbStop = false;
                //UpdateMessage("设备打开成功");
                // 先打开设备
                Thread t = new Thread(OpenDevice);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                if (ConfigUtil.Instance.IsDoubleLock)
                {
                    this.UserLogin.Visibility = Visibility.Hidden;
                    this.UserLogin2.Visibility = Visibility.Visible;
                }
                else
                {
                    this.UserLogin.Visibility = Visibility.Visible;
                    this.UserLogin2.Visibility = Visibility.Hidden;
                }
                //txtLoginName.Focus();
                KeyUp += new KeyEventHandler(LoginView_KeyUp);
                Button btn = sender as Button;
            }
            catch (Exception ex)
            {

            }
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            try
            {
                this.LoginChance.Visibility = Visibility.Hidden;
                this.LoginChance1.Visibility = Visibility.Hidden;
                this.LoginChance2.Visibility = Visibility.Hidden;
                this.LoginChance3.Visibility = Visibility.Hidden;
                this.FigerLogin.Visibility = Visibility.Visible;
                refstr = new Byte[512];
                matstr = new Byte[512];
                mRegFVTempLen = new int[mEnrollCnt];
                mPreRegFPTempLen = new int[mEnrollCnt];
                mPreRegFVTempLen = new int[mEnrollCnt];
                mfpTemp = new byte[mMaxFpTempLen];
                mfvTemp = new byte[mMaxTempLen];
                mRegFPRegTemp = new byte[mMaxFpTempLen];
                mRegFPRegTempLen = 0;
                for (int i = 0; i < mEnrollCnt; i++)
                {
                    mRegFVRegTemps[i] = new byte[mMaxTempLen];
                    mPreRegFPRegTemps[i] = new byte[mMaxFpTempLen];
                    mPreRegFVRegTemps[i] = new byte[mMaxTempLen];
                    mRegFVTempLen[i] = 0;
                    mPreRegFPTempLen[i] = 0;
                    mPreRegFVTempLen[i] = 0;
                }
                int ret = zkfverrdef.ZKFV_ERR_OK;
                mFingerID = 1;
                if (zkfverrdef.ZKFV_ERR_OK != (ret = zkfingervein.Init()))
                {
                    UpdateMessage("Init failed! retcode=" + ret.ToString());
                    return;
                }
                int nCount = zkfingervein.GetDeviceCount();
                if (nCount <= 0)
                {
                    UpdateMessage("No device connected!");
                    zkfv.Terminate();
                    return;
                }
                if (IntPtr.Zero != mDevHandle)
                {
                    UpdateMessage("Please close device first!");
                    return;
                }

                mDevHandle = zkfingervein.OpenDevice(0);
                if (IntPtr.Zero == mDevHandle)
                {
                    UpdateMessage("Open device failed!");
                    return;
                }
                mDBHandle = zkfingervein.DBInit(mDevHandle);
                if (IntPtr.Zero == mDBHandle)
                {
                    UpdateMessage("Init DB failed!");
                    zkfv.CloseDevice(mDevHandle);
                    mDevHandle = IntPtr.Zero;
                    return;
                }
                byte[] retParam = new byte[4];
                int retSize = 4;
                ret = 0;
                byte[] nFullWidth = new byte[4];
                byte[] nFullHeight = new byte[4];
                zkfingervein.GetParameters(mDevHandle, 1, nFullWidth, ref retSize);
                retSize = 4;
                zkfingervein.GetParameters(mDevHandle, 2, nFullHeight, ref retSize);
                int nFullWidth1 = System.BitConverter.ToInt32(nFullWidth, 0);
                int nFullHeight1 = System.BitConverter.ToInt32(nFullHeight, 0);
                mfpWidth = nFullWidth1 & 0xFFFF;
                mfpHeight = nFullHeight1 & 0xFFFF;
                mfvWidth = (nFullWidth1 >> 16) & 0xFFFF;
                mfvHeight = (nFullHeight1 >> 16) & 0xFFFF;
                mfvImg = new byte[mfvWidth * mfvHeight];
                mfpImg = new byte[mfpWidth * mfpHeight];
                mcbFpImg = mfpWidth * mfpHeight;
                mcbFvImg = mfvWidth * mfvHeight;
                mbRegister = true;
                mbStop = false;
                UpdateMessage("设备打开成功");
                Thread t = new Thread(OpenDevice);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {

            }
        }

        private void BtnLogin3_Click(object sender, RoutedEventArgs e)
        {
            if (txtLoginName1.Text == "" || txtLoginName1.Text == null)
            {
                UpdateMessage2("用户名1不能为空");
                return;
            }

            if (txtLoginPwd1.Password == "" || txtLoginPwd1.Password == null)
            {
                UpdateMessage2("密码1不能为空");
                return;
            }

            //加密
            string pwdCode = PasswordEncryption.Instance.Encode(txtLoginPwd1.Password);
            MSysFramUser sysFramUser = SysHcgMain.Login(txtLoginName1.Text, pwdCode);
            if (sysFramUser == null)
            {
                UpdateMessage2("用户1或密码错误!");
                txtLoginName.Focus();
                return;
            }

            OwnerUser.Instance.CurrentLoginUser = sysFramUser;
            OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
            OwnerUser.Instance.UserLoginTempI = sysFramUser;

            UpdateMessage2("用户1[" + sysFramUser.EmployeeName + "]登录成功");
        }

        private void BtnCancle11_Click(object sender, RoutedEventArgs e)
        {
            isClick = false;
            ////关闭指纹,
            StopThread();
            //经过协商，取消 关闭登录窗体
            Close();
        }

        private void BtnCancle12_Click(object sender, RoutedEventArgs e)
        {
            isClick = false;
            ////关闭指纹,
            StopThread();
            //经过协商，取消 关闭登录窗体
            Close();
        }

    

    }
}
