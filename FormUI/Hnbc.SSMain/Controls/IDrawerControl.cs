
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hnbc.SSMain
{
    /// <summary>
    /// 药盒点击事件(委托)
    /// </summary>
    /// <param name="drawer"></param>
    public delegate void ClickDrawerEventArgs(SsDrawer drawer);

    /// <summary>
    /// 药盒接口
    /// </summary>
    public interface IDrawerControl
    {
        void SetData(SsDrawer drawer);

        /// <summary>
        /// 闪灯服务
        /// </summary>
        /// <param name="currentdata"></param>
        void SetDoubleAnimation(SsDrawer currentdata, Color color);
    }

    
}
