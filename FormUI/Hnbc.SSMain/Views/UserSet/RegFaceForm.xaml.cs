using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
//using System.Windows.Media;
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
//using Emgu.CV;
//using Hnbc.ZDGMain.AFD;
using System.Runtime.InteropServices;
//using Emgu.CV.Structure;
//using Hnbc.ZDGMain.AFD.Face;
using System.Drawing.Imaging;
using Emgu.CV;
using Emgu.CV.Structure;
using System.IO;
//using Libarcsoft;
using Hnbc.Access.BusinessServer;
using System.Windows.Media;
//using Libarcsoft;
using AForge.Video.DirectShow;
using Hnbc.Access.BusinessServer.SS;
namespace Hnbc.SSMain.Views
{
    /// <summary>
    /// 人脸注册
    /// </summary>
    public partial class RegFaceForm : Window
    {
        //VideoHelper videoHelper = new VideoHelper();
        private System.Timers.Timer timerFace = null;
        public string RegisterData { get; set; }
        public string EmployeeId { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public RegFaceForm(string employeeId)
        {
            InitializeComponent();
            EmployeeId = employeeId;
            this.Loaded += RegisterForm_Loaded;
        }
        public AccSuccessAndFailureEvgs OnSuccessAndFailureEvgs;
        private void RegisterForm_Loaded(object sender, RoutedEventArgs e)
        {
            Init();
        }

        #region 状态相关
        private int m_iCameraIndex = 0;             // 打开的摄像头索引
        private VideoCapture capture;
        int detectSize = 100 * 1024;
        int nScale = 16;
        int nMaxFaceNum = 1;
        //IntPtr detectEngine = IntPtr.Zero;
        //IntPtr detectEngineFr = IntPtr.Zero;
        //IntPtr pMem = IntPtr.Zero;
        //private String FaceLibraryPath = AppDomain.CurrentDomain.BaseDirectory + @"tempfacelib\";//临时缓存文件

        bool Running = false; // 摄像头启动状态
        #endregion

      
        public void timerFace_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
        }

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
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
            this.DialogResult = false;
            this.Close();
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //this.DragMove();
        }
        private static object ob = new object();

        int regCnt = 0;

       
        private void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Drawing.Bitmap bmp = video.GetCurrentVideoFrame();
                byte[] pb;
                using (MemoryStream stream = new MemoryStream())
                {
                    bmp.Save(stream, ImageFormat.Jpeg);
                    pb= new byte[stream.Length];
                    stream.Seek(0, SeekOrigin.Begin);
                    stream.Read(pb, 0, Convert.ToInt32(stream.Length));
                }
                int b = pb.Length;
                if (b > 0)
                {
                    bool f = new MSysEmployeeBusiness().UpdUserInfo(EmployeeId, b, pb);
                    if (f)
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
                        this.Dispatcher.Invoke((Action)delegate
                        {
                            this.DialogResult = true;
                            Close();
                        });
                        if (OnSuccessAndFailureEvgs != null)
                        {
                            foreach (MSysFramUser ouser in OwnerUser.Instance.SysListEmployeeUser)
                            {
                                if (ouser.EmployeeID == EmployeeId)
                                {
                                    ouser.fbs = b;
                                    ouser.fb = pb;
                                    break;
                                }
                            }
                            foreach (MSysFramUser ouser in OwnerUser.Instance.SysListUser)
                            {
                                if (ouser.EmployeeID == EmployeeId)
                                {
                                    ouser.fbs = b;
                                    ouser.fb = pb;
                                    break;
                                }
                            }
                            OnSuccessAndFailureEvgs(SuccessFailureEvgs.Success);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Error("SaveFace：" + ex.ToString());
            }
        }

        private VideoCaptureDevice videoCaptureDevice = null;
        public string checkDevice = "";//ConfigUtil.Instance.VideoCapture;  
        private void Init()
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
        }
    }
}
