
using Hnbc.Models;
using Hnbc.SSMain.Views;
using Hnbc.Tools.Fpeng;
using SpeechLib;
//using SpeechLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Hnbc.SSMain.Common
{
    /// <summary>
    /// 工具，主要用于该项目中可能用到的共有函数
    /// </summary>
    public static class MainToolUtil
    {
      

 

     
   


        public static bool IsUnderTabHeader(DependencyObject control)
        {
            if (control is TabItem)
                return true;
            DependencyObject parent = VisualTreeHelper.GetParent(control);
            if (parent == null)
                return false;
            return IsUnderTabHeader(parent);
        }

        public static void CommitTables(DependencyObject control)
        {
            if (control is DataGrid)
            {
                DataGrid grid = control as DataGrid;
                grid.CommitEdit(DataGridEditingUnit.Row, true);
                return;
            }
            int childrenCount = VisualTreeHelper.GetChildrenCount(control);
            for (int childIndex = 0; childIndex < childrenCount; childIndex++)
                CommitTables(VisualTreeHelper.GetChild(control, childIndex));
        }



        /// <summary>
        /// 设置控件闪烁颜色
        /// </summary>
        /// <param name="control"></param>
        /// <param name="colorStart"></param>
        /// <param name="colorEnd"></param>
        public static void SetDoubleAnimation(Grid control)
        {
            SolidColorBrush myBrush = new SolidColorBrush();
            ColorAnimation myColorAnimation = new ColorAnimation();
            myColorAnimation.From = Colors.White; //起始颜色
            myColorAnimation.To = Colors.Red; //终点颜色
            //myColorAnimation.From = colorStart;
            //myColorAnimation.To = colorEnd;
            myColorAnimation.Duration = new Duration(TimeSpan.FromSeconds(2)); //过渡时间
            myColorAnimation.AutoReverse = false; //
            myColorAnimation.RepeatBehavior = RepeatBehavior.Forever; //重复行为

            myBrush.BeginAnimation(SolidColorBrush.ColorProperty, myColorAnimation, HandoffBehavior.Compose);

            control.Background = myBrush;



        }


        /// <summary>
        /// 设置控件闪烁颜色
        /// </summary>
        /// <param name="control"></param>
        /// <param name="colorStart"></param>
        /// <param name="colorEnd"></param>
        public static void SetDoubleAnimation(Grid control, Color FromColor, Color ToColor)
        {
            SolidColorBrush myBrush = new SolidColorBrush();
            ColorAnimation myColorAnimation = new ColorAnimation();

            myColorAnimation.From = FromColor;
            myColorAnimation.To = ToColor;
            myColorAnimation.Duration = new Duration(TimeSpan.FromSeconds(2)); //过渡时间
            myColorAnimation.AutoReverse = false; //
            myColorAnimation.RepeatBehavior = RepeatBehavior.Forever; //重复行为

            myBrush.BeginAnimation(SolidColorBrush.ColorProperty, myColorAnimation, HandoffBehavior.Compose);
            control.Background = myBrush;

        }

        private static SpeechVoiceSpeakFlags SpFlags = SpeechVoiceSpeakFlags.SVSFlagsAsync;
        private static SpVoice Voice = new SpVoice();
        /// <summary>
        /// 语音播报
        /// </summary>
        /// <param name="msg"></param>
        public static  void VoiceMessage(string msg)
        {
            try
            {
                Voice.Speak(msg, SpFlags);
            }
            catch (Exception ex)
            {
                //音频有问题
            }
        }




    }
}
