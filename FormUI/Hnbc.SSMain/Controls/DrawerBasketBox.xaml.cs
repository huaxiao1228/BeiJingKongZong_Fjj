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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Hnbc.Models;
using Hnbc.SSMain.Common;

namespace Hnbc.SSMain
{
    /// <summary>
    /// 大抽屉药盒
    /// </summary>
    public partial class DrawerBasketBox : UserControl, IDrawerControl
    {
        /// <summary>
        /// 药盒点击事件
        /// </summary>
        public event ClickDrawerEventArgs OnClickDrawerEventArgs;

        /// <summary>
        /// 
        /// </summary>
        public DrawerBasketBox()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        public DrawerBasketBox(int Height, TypeSs typeSs)
        {
            InitializeComponent();
            if (typeSs == TypeSs.Second)
            {
                bd_container.Height = Height;
            }
            else if (typeSs == TypeSs.Frist)
            {
                bd_container.Height = 168;
            }
        }

        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="drawer"></param>
        public void SetData(SsDrawer drawer)
        {
            //没有篮子上报
            if (drawer.BasketId == string.Empty || drawer.BasketId == null || drawer.BasketId == "" || drawer.IsNullBasketNo == true)
            {
                this.lb_drepment.Content = "无";
                this.lb_drepment2.Content = "";
                this.bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCDCDC"));
                this.lb_drepment.Foreground = new SolidColorBrush(Colors.DarkGreen);
                this.lb_drepment2.Foreground = new SolidColorBrush(Colors.DarkGreen);
                //  this.bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C6E2FF"));
                string strupdown = drawer.ArundFlag == "1" ? "上" : "下";
                this.lab_postion.Content = drawer.Positon + "(" + strupdown + ")";
                this.lab_basketId.Content = drawer.BasketId;
                //隐藏控件
                lab_basketId.Visibility = Visibility.Hidden;
                lb_curlable.Visibility = Visibility.Hidden;
                lb_tollable.Visibility = Visibility.Hidden;
                lb_tol.Visibility = Visibility.Hidden;
                lb_cur.Visibility = Visibility.Hidden;
                lb_basket.Visibility = Visibility.Hidden;
                lb_basketQty.Visibility = Visibility.Hidden;

            }
            else
            {


                //有科室绑定
                if (drawer.DepartmentID != "0" && !string.IsNullOrEmpty(drawer.DepartmentID))
                {
                    this.bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd9ecff"));
                    //如果有总数，则高亮显示
                    if (drawer.TotalQty > 0)
                    {
                        this.bd_container.Background = Brushes.LightSkyBlue;
                    }
                    //  this.bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd9ecff"));
                    this.lb_drepment.Foreground = new SolidColorBrush(Colors.Black);
                    this.lb_drepment2.Foreground = new SolidColorBrush(Colors.Black);
                    int len = drawer.DepartmentName.Length;
                    if (len > 14)
                    {
                        this.lb_drepment.Content = drawer.DepartmentName.Substring(0, 14);//科室名称
                        this.lb_drepment2.Content = drawer.DepartmentName.Substring(14, len - 14);//科室名称
                    }
                    else
                    {
                        this.lb_drepment.Content = drawer.DepartmentName;//科室名称
                        this.lb_drepment2.Content = "";
                    }
                }
                else
                {
                    //说明没有科室
                    this.bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCDCDC"));
                    this.lb_drepment.Foreground = new SolidColorBrush(Colors.DarkGreen);
                    this.lb_drepment.Content = "无";
                    this.lb_drepment2.Foreground = new SolidColorBrush(Colors.DarkGreen);
                    this.lb_drepment2.Content = "";
                }
                string strupdown = drawer.ArundFlag == "1" ? "上" : "下";
                this.lab_postion.Content = drawer.Positon + "(" + strupdown + ")";  //位置
                this.lab_basketId.Content = drawer.BasketId; //篮子号
                this.lb_tol.Content = drawer.TotalQty; //总数量
                this.lb_cur.Content = drawer.CurrentQty; //已经分拣的数量
                if (drawer.CurrentQty >= drawer.TotalQty)//假若分拣的还大于总数的
                {
                    this.lb_cur.Content = drawer.TotalQty;//把总数给已经分拣的数量
                }
                //当前数量
                //  Console.WriteLine("界面后台当前数{0}，总数{1}", drawer.BasketCurrentQty , drawer.TotalQty);
                this.lb_basketQty.Content = drawer.BasketCurrentQty;
                //加若当前数量大于已经分拣
                if (drawer.BasketCurrentQty > drawer.CurrentQty)
                {
                    this.lb_basketQty.Content = drawer.CurrentQty;
                }
                //隐藏控件
                lab_basketId.Visibility = Visibility.Visible;
                lb_curlable.Visibility = Visibility.Visible;
                lb_tollable.Visibility = Visibility.Visible;
                lb_tol.Visibility = Visibility.Visible;
                lb_cur.Visibility = Visibility.Visible;
                lb_basket.Visibility = Visibility.Visible;
                lb_basketQty.Visibility = Visibility.Visible;
            }
            bd_container.DataContext = drawer;
        }

        /// <summary>
        /// 已经上架的颜色保存
        /// </summary>
        Brush _oldBrush = new SolidColorBrush();
        private void bd_container_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
            var bd = sender as Grid;
            bd.Background = _oldBrush;
        }

        private void bd_container_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
            var bd = sender as Grid;
            _oldBrush = bd.Background;
            bd.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("Chartreuse"));
        }

        Brush _selectBrush = new SolidColorBrush();
        public bool IsSelect = true;
        /// <summary>
        /// 点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bd_container_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var item = sender as Grid;
            SsDrawer currentdata = item.DataContext as SsDrawer;
            //必须有药品
            // if (currentdata.IsExistDrug)
            if (true)
            {
                if (IsSelect) //选中时
                {
                    _selectBrush = bd_container.Background;
                    bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("Chartreuse"));
                }
                else
                {
                    bd_container.Background = _selectBrush;
                }
                IsSelect = !IsSelect;

                if (OnClickDrawerEventArgs != null)
                    OnClickDrawerEventArgs(currentdata);

            }
            else
            {
                if (OnClickDrawerEventArgs != null)
                    OnClickDrawerEventArgs(currentdata);
            }
        }



        /// <summary>
        /// 库存，显示状态
        /// </summary>
        /// <param name="drawer"></param>
        public void SetDoubleAnimation(SsDrawer drawer, Color color)
        {
            SetDoubleAnimation(drawer, bd_container, color);
        }

        /// <summary>
        /// 亮灯服务
        /// </summary>
        /// <param name="drawer"></param>
        /// <param name="bd"></param>
        /// <param name="color"></param>
        public void SetDoubleAnimation(SsDrawer drawer, Grid bd, Color color)
        {
            if (drawer.IsNullBasketNo == false)
            {

                //如果是红色或者是，红色是满了，绿色表示已经分拣完毕
                if (color == Colors.Red)
                {
                    MainToolUtil.SetDoubleAnimation(bd, color, Colors.Yellow);
                }
                //绿色，表示闪灯 分拣完毕
                else if (color == Colors.Chartreuse)
                {
                    MainToolUtil.SetDoubleAnimation(bd, color, Colors.Yellow);
                }
            }
        }



    }
}