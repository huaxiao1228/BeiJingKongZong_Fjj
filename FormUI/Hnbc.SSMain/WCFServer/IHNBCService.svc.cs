
using Hnbc.Models;
using Hnbc.SSMain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Hnbc.SSMain
{
    // 注意: 使用“重构”菜单上的“重命名”命令，可以同时更改代码、svc 和配置文件中的类名“Service1”。
    // 注意: 为了启动 WCF 测试客户端以测试此服务，请在解决方案资源管理器中选择 Service1.svc 或 Service1.svc.cs，然后开始调试。

    public delegate string ReviceWebServiceEventArgs(string barcode);
    /// <summary>
    /// 接口实现类
    /// </summary>
    public class HNBCService : IHNBCService
    {

       // public ReviceWebServiceEventArgs OnReviceWebServiceEventArgs;
        public string SendBarCode(string barcode)
        {
            //if (OnReviceWebServiceEventArgs != null)
            //{
            //    return OnReviceWebServiceEventArgs(barcode);
            //}
            //else
            //{
            //    return "false";
            //}
            //加入队列
            SysMemory.Instance.QueueBarCode.Enqueue(barcode);

            return "true";

        }
    }
}
