using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.SSMain.Common
{
    /// <summary>
    /// 消息名称
    /// </summary>
    public static class ConstantsName
    {
        /// <summary>
        /// 消息类型为Message
        /// </summary>
        public const string Revice_MainView = "Hnbc.SSMain.MainView";
        /// <summary>
        /// 消息名称（设置药盒界面）
        /// </summary>
        public const string Revice_S = "Hnbc.SSMain.Views.DrugSetPlugin";

        /// <summary>
        /// 消息名称（我的患者）
        /// </summary>
        public const string Revice_P = "Hnbc.SSMain.Views.PatientDrugPlugin";

        /// <summary>
        /// 消息名称（手术取药）
        /// </summary>
        public const string Revice_O = "Hnbc.SSMain.Views.OperationTakePlugin";
    }

    /// <summary>
    /// 消息类型
    /// </summary>
    public static class ConstantsMessageType
    {
        /// <summary>
        /// 设置药盒界面，强制绑定药盒
        /// 主界面
        /// </summary>
        public const string S_ElectricId = "DrugSet_ElectricId";

        /// <summary>
        /// 我的患者界面，发送注销（手术交接成功，注销）
        /// 主界面
        /// </summary>
        public const string P_MsTransfer = "P_MsTransfer";

        /// <summary>
        /// 我的患者界面接受类型
        /// 移动患者
        /// </summary>
        public const string P_MoveOpret = "P_MoveOpret";

        /// <summary>
        /// 手术取药界面
        /// 移除患者
        /// </summary>
        public const string O_ReviceOpret = "O_ReviceOpret";


    }



   
}
