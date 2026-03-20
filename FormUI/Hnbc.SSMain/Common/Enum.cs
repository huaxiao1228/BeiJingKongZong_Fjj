using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Hnbc.SSMain.Common
{





    /// <summary>
    /// 字典常量
    /// </summary>
    public static class Category
    {
        /// <summary>
        /// //销毁单位
        /// </summary>
        public const string XHDW = "XHDW";
        /// <summary>
        /// //单位
        /// </summary>
        public const string DW = "DW";
        /// <summary>
        /// //药盒类型
        /// </summary>
        public const string YHLX = "YHLX";
        /// <summary>
        /// //药剂容量
        /// </summary>
        public const string YJRL = "YJRL";
        /// <summary>
        /// //职位
        /// </summary>
        public const string ZW = "ZW";
        /// <summary>
        /// //保存方式
        /// </summary>
        public const string BCFS = "BCFS";
        /// <summary>
        /// //药品等级
        /// </summary>
        public const string YPDJ = "YPDJ";
        /// <summary>
        /// //药品分类
        /// </summary>
        public const string YPFL = "YPFL";
        /// <summary>
        /// //剂量单位
        /// </summary>
        public const string JLDW = "JLDW";
        /// <summary>
        /// //产品类型
        /// </summary>
        public const string CPLX = "CPLX";
        /// <summary>
        /// //包装方式
        /// </summary>
        public const string BZFS = "BZFS";
        /// <summary>
        /// //剂型
        /// </summary>
        public const string JX = "JX";
        /// <summary>
        /// //权限类型
        /// </summary>
        public const string QXLX = "QXLX";
        /// <summary>
        /// //机构类型
        /// </summary>
        public const string JGLX = "JGLX";
        /// <summary>
        /// //性别
        /// </summary>
        public const string XB = "XB";
        /// <summary>
        /// //角色类型
        /// </summary>
        public const string JSLX = "JSLX";
        /// <summary>
        /// //操作类型
        /// </summary>
        public const string CZLX = "CZLX";
        /// <summary>
        /// //日志类型
        /// </summary>
        public const string RZLX = "RZLX";
        /// <summary>
        /// //药品规格
        /// </summary>
        public const string YPGG = "YPGG";
        /// <summary>
        /// //处方状态
        /// </summary>
        public const string CFZT = "CFZT";
        /// <summary>
        /// //菜单类型
        /// </summary>
        public const string CDLX = "CDLX";
        /// <summary>
        /// //功能权限
        /// </summary>
        public const string GNQX = "GNQX";
        /// <summary>
        /// //手术级别
        /// </summary>
        public const string SSJB = "SSJB";
        /// <summary>
        /// //切口等级
        /// </summary>
        public const string QKDJ = "QKDJ";
        /// <summary>
        /// //手术体位
        /// </summary>
        public const string SSTW = "SSTW";
        /// <summary>
        /// //手术方式
        /// </summary>
        public const string SSFS = "SSFS";
        /// <summary>
        /// //麻醉方式
        /// </summary>
        public const string MZFS = "MZFS";

        /// <summary>
        /// 数据权限 1 机构(科室) 2设备
        /// </summary>
        public const string SJQX = "SJQX";
        /// <summary>
        /// 用法
        /// </summary>
        public const string YF = "YF";


    }

    /// <summary>
    /// 系统参数
    /// </summary>
    public static class SysConfigKey
    {
        /// <summary>
        /// 系统参数键：上传服务器的地址
        /// </summary>
        public const string SysVedioUpload = "VedioUpload";
        /// <summary>
        /// 系统参数：是否启用数据权限
        /// </summary>
        public const string IsPermisssion = "IsPermisssion";

        /// <summary>
        /// 上传FTP服务器地址
        /// </summary>
        public const string FtpVideoUpload = "FtpVideoUpload";

        /// <summary>
        /// 加密狗
        /// </summary>
        public const string SysKeyCode = "SysKeyCode";
    }





    public delegate void AccSuccessAndFailureEvgs(SuccessFailureEvgs evgs);
    /// <summary>
    /// 委托
    /// </summary>
    /// <param name="evgs"></param>
    public delegate void SuccessAndFailureEvgs(SuccessFailureEvgs evgs);

    /// <summary>
    /// 委托
    /// </summary>
    /// <param name="evgs"></param>
    public delegate void SuccessAndFailureSelectEvgs(SuccessFailureEvgs evgs, List<SsDrawer> selectDrawers);

    /// <summary>
    /// 成功与失败
    /// </summary>
    public enum SuccessFailureEvgs
    {


        /// <summary>
        /// 成功（在手术取药界面 表示新增药品）
        /// </summary>
        Success = 1,
        /// <summary>
        /// 失败（在手术取药界面 表示新增套餐药品）
        /// </summary>
        Failure = 2
    }





    /// <summary>
    /// 客户属性，主要用于回传
    /// </summary>
    public enum ClinetAttribute
    {
        /// <summary>
        /// 默认
        /// </summary>
        Default = 0,
        /// <summary>
        /// 郑州大学第一附属医院东
        /// </summary>
        ZhengzhouDiFrist = 1,

        /// <summary>
        /// 昆明儿童医院
        /// </summary>
        KunMinErtong = 2,


        /// <summary>
        /// 深圳儿童医院
        /// </summary>
        ShenzhenErtong = 3,

        /// <summary>
        /// 孝感医院
        /// </summary>
        XiaoganCenter = 4,

        /// <summary>
        /// 厦门弘爱医院
        /// </summary>
        XiamenHongAI = 5,

        /// <summary>
        /// 阳江医院
        /// </summary>
        YangjiangYY = 6,

        /// <summary>
        /// 宿迁第一人民医院
        /// </summary>
        SuqianFrist = 7,
        //许昌医院
        XuChangHospital = 8,
        /// <summary>
        /// 顺德医院
        /// </summary>
        ShunDe = 9,
        /// <summary>
        /// 广州妇儿
        /// </summary>
        GZFuEr = 10,
        /// <summary>
        /// 吉大一院
        /// </summary>
        JiDayy = 11,
        /// <summary>
        /// 漳州三院
        /// </summary>
        ZhangZhouSY = 12,
         /// <summary>
        /// 漳州三院
        /// </summary>
        GangDaYY = 13,
        /// <summary>
        /// 驻马店中心医院
        /// </summary>
        ZhuMaDianZX = 14


    }

    public enum SelectStatus
    {
        /// <summary>
        /// 首次查询
        /// </summary>
        FristSelect = 1,
        /// <summary>
        /// 二次查询
        /// </summary>
        SecondSelect = 2

      
       
    }


    /// <summary>
    ///   分拣机结构类型：
    ///   2-表示2节组合总计16*2=32个药篮；
    ///   3表示3节结构组合总计24*2=48个药篮； 
    ///   4表示4节组合结构32*2=64个篮 
    /// </summary>
    public enum TypeSs
    {
        Frist = 8,
        /// <summary>
        /// 两节结构
        /// </summary>
        Second = 16,
        /// <summary>
        /// 三节结构
        /// </summary>
        Third = 24,
        /// <summary>
        /// 四节结构
        /// </summary>
        Fourth = 32,

    }


    /// <summary>
    /// 分拣状态信息
    /// </summary>
    public enum StatusMessage
    {
        /// <summary>
        ///  准备分拣
        /// </summary>
        [Description("准备分拣")]
        PreparationForSorting = 1,
        /// <summary>
        /// 分拣框已满
        /// </summary>
        [Description("分拣框已满")]
        BoxFull = 2,
        /// <summary>
        /// 不在分拣队列
        /// </summary>
        [Description("不在分拣队列")]
        NotSortingQueue = 3,
        /// <summary>
        /// 科室未绑定篮号分拣>>异常区
        /// </summary>
        [Description("科室未绑定篮号分拣>>异常区")]
        UnDepmentBox = 4,
        /// <summary>
        /// 篮已满或篮已拿走
        /// </summary>
        [Description("篮已满")]
        UnBox = 5,

        /// <summary>
        /// 篮已拿走
        /// </summary>
        [Description("篮已拿走")]
        BoxOut = 13,
        /// <summary>
        /// 分拣失败
        /// </summary>
        [Description("分拣失败")]
        Failure = 6,
        /// <summary>
        /// 分拣已经处理
        /// </summary>
        [Description("正在处理")]
        Processing = 7,
        /// <summary>
        /// 单元已屏蔽
        /// </summary>
        [Description("单元已屏蔽")]
        Status_Shield = 8,
        /// <summary>
        /// 不在分拣队列分拣>>异常区
        /// </summary>
        [Description("不在分拣队列分拣>>异常区")]
        PreparationForSortExp = 9,

        /// <summary>
        /// 异常区域篮子号未绑定
        /// </summary>
        [Description("异常区域篮子号未绑定")]
        UnExpDepmentBox = 10,
        /// <summary>
        /// 分拣完成
        /// </summary>
        [Description("分拣完成")]
        SortOK = 11,
        /// <summary>
        ///未配置
        /// </summary>
        [Description("未配置")]
        NotConfig = 12
    }
}
