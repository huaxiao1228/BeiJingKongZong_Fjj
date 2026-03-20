using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;

namespace Hnbc.SSMain.Common
{
    /// <summary>
    /// 打印机类
    /// 
    /// </summary>
    public class PrintSerialPort
    {
        private static object _lock = new object();
        private static PrintSerialPort instance;// = new OwnerUser();
        public static PrintSerialPort Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new PrintSerialPort();
                        }
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// 串口类
        /// </summary>
        private SerialPort printPort = new SerialPort();
        /// <summary>
        /// 构造函数
        /// </summary>
        public PrintSerialPort()
        {
            //printPort.PortName = ConfigUtil.Instance.PrintPortName;
            //printPort.BaudRate = ConfigUtil.Instance.PrintBaudRate;
            printPort.DataReceived += comm_DataReceived;
        }



        /// <summary>
        ///打印一行内容,自动换行
        /// </summary>
        /// <param name="content"></param>
        public void PrintString(string content)
        {
            try
            {
                //  Console.WriteLine(content);

                byte[] strBuffer = Encoding.Default.GetBytes(content + Environment.NewLine);
                Send(strBuffer);
            }
            catch (Exception ex)
            {

                OwnerLog.Instance.MainLog.Info("Print PrintString " + ex.Message + ex.StackTrace);
            }
        }

        private void Send(byte[] cmds)
        {
            try
            {
                printPort.Write(cmds, 0, cmds.Length);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// //切纸，mode  切纸方式 ，0-全切，1-半切
        /// </summary>
        /// <param name="mode"></param>
        public void CutPaper(int mode = 0)
        {
            try
            {
                byte[] cmd = { 0x1d, 0x56, 0x42, 0x64 };
                if (mode == 0)  //全切
                {
                    cmd[2] = 0x41;
                }
                Send(cmd);
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Info("Print CutPaper " + ex.Message + ex.StackTrace);
            }
        }
        /// <summary>
        /// 设置对齐 0-左对齐，1-中间对齐
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public void SetAlignment(Alignment mode)
        {
            try
            {
                byte[] cmd = new byte[3];
                cmd[0] = 0x1B;
                cmd[1] = 0x61;
                cmd[2] = Convert.ToByte(mode);
                Send(cmd);
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Info("Print SetAlignment " + ex.Message + ex.StackTrace);
            }
        }

        byte CFontModeCmd = 0x00;
        byte EFontModeCmd = 0x00;
        /// <summary>
        /// 设置字体倍宽倍高，设置成功返回0
        /// </summary>
        /// <param name="width">0:正常宽度</param>
        /// <param name="height">0:正常高度</param>
        /// <returns></returns>
        public void SetFontSize(int width, int height)
        {
            byte[] cmdC = { 0x1c, 0x21, 0 };
            byte[] cmdE = { 0x1b, 0x21, 0 };
            if (width != 0)//倍宽
            {
                CFontModeCmd |= 0x04;
                EFontModeCmd |= 0x20;
            }
            else
            {
                CFontModeCmd &= 0x04 ^ 0xff;    //把相应位置0
                EFontModeCmd &= 0x20 ^ 0xff;
            }

            if (height != 0)//倍高
            {
                CFontModeCmd |= 0x08;
                EFontModeCmd |= 0x10;
            }
            else
            {
                CFontModeCmd &= 0x08 ^ 0xff;    //把相应位置0
                EFontModeCmd &= 0x10 ^ 0xff;
            }

            try
            {
                cmdC[2] = CFontModeCmd;
                Send(cmdC);
                Thread.Sleep(200);
                cmdE[2] = EFontModeCmd;
                Send(cmdE);
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Info("Print SetFontSize " + ex.Message + ex.StackTrace);
            }
        }
        /// <summary>
        /// 串口返回数据，不需要处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void comm_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {

        }
        /// <summary>
        /// 关闭
        /// </summary>
        public void Close()
        {

            try
            {
                printPort.Close();
            }
            catch (Exception ex)
            {

                OwnerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        /// 打开串口
        /// </summary>
        public void Open()
        {
            try
            {
                printPort.Open();
            }
            catch (Exception ex)
            {

                OwnerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
            }
        }
    }
    /// <summary>
    ///  对齐方式
    /// </summary>
    public enum Alignment
    {
        /// <summary>
        /// 左对齐
        /// </summary>
        LEFT_ALIGN = 0,
        /// <summary>
        /// 中间对其
        /// </summary>
        CENTER_ALIGN = 1,
        /// <summary>
        /// 右对齐
        /// </summary>
        RIGHT_ALIGN = 2,
    }
}
