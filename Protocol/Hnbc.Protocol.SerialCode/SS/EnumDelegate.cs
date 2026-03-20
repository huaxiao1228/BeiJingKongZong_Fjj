using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Hnbc.Protocol.SerialCode.SS
{


    /// <summary>
    /// 扫描抢打开状态
    /// </summary>
    /// <param name="IsOpen"></param>
    public delegate void ScanningOpenClosed(bool IsOpen);
    /// <summary>
    ///扫描抢数据
    ///返回事件
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args">ReceiveCode，扫描返回的对象数据</param>
    public delegate void ScanningEventArgs(object sender, ReceiveCode args);


    /*****************************************************************************************/

    /// <summary>
    /// 设备初始化，返回信息委托
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void InitializeUnitEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 分拣，返回信息
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void SortingEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// （主动上报）设置药箱返回信息
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void SetBoxNoEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 复位信息，返回
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ResetPositonEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 设备启动关闭，返回信息
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ConveyorBeltStartSotpEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 设备故障信息，返回
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void DeviceErrorEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 标定信息返回
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void CalibratedEventArgs(object sender, ReceiveProtocol args);

    /// <summary>
    /// 读取模组信息返回
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ReadUnitEventArgs(object sender, ReceiveProtocol args);


    /// <summary>
    /// 结束信号
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void EndSignalEventArgs(object sender, ReceiveProtocol args);

    /// <summary>
    /// 此委托不受任何指令支配，他接受所有的协议上传，
    /// 到主界面用于记录日志，和显示状态栏。
    /// 表示所有的全局的委托。
    /// </summary>
    /// <param name="sender">this</param>
    /// <param name="args">协议返回参数</param>
    public delegate void EveryALLEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 串口打开时候 事件 是否打开
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="status"></param>
    public delegate void OpenSerialEventArgs(object sender, bool status);




    /// <summary>
    /// 打印机状态
    /// </summary>
    public enum StatusFlag
    {
        POS_PS_PAPEROUT = 0x20,
        POS_PS_DOOROPEN = 0x04,
        POS_PS_Error = 0x40,
        POS_ES_INVALIDPARA = 0xBB,
        POSOpenErr = 0xBC,
        POSPrintErr = 0xBD,
    }
    /// <summary>
    /// 协议类型
    /// </summary>
    public enum InstructionType
    {
        /// <summary>
        /// 获取单元位置信息
        /// 【初始化信息】
        /// </summary>
        [Description("初始化信息")]
        InitializeUnit = 0x01,
        /// <summary>
        /// 发送分拣
        /// </summary>
        [Description("发送分拣")]
        Sorting = 0x02,

        /// <summary>
        /// 标定位置距离
        /// </summary>
        [Description("标定位置距离")]
        CalibratedPosition = 0x03,
        /// <summary>
        /// 设置料箱号
        /// </summary>
        [Description("设置料箱")]
        SetBoxNo = 0x05,

        /// <summary>
        /// LED闪烁
        /// </summary>
        [Description("LED闪烁")]
        LEDTwinkle = 0x0F,

        /// <summary>
        /// 获取标定距离
        /// </summary>
        [Description(" 获取标定距离")]
        GetCalibratedDistance = 0x06,

        /// <summary>
        /// 单元复位
        /// </summary>
        [Description("单元复位")]
        ResetPositon = 0x07,
        /// <summary>
        /// 传输线（启动与停止）
        /// </summary>
        [Description("启动停止")]
        ConveyorBeltStartSotp = 0x09,
        /// <summary>
        /// 标定
        /// </summary>
        [Description("原点标定")]
        Calibrated = 0x0B,

        /// <summary>
        /// 设备故障
        /// </summary>
        [Description("设备故障")]
        DeviceError = 0x0A,

        /// <summary>
        /// 屏蔽单元
        /// </summary>
        [Description("屏蔽单元")]
        ShieldUnit = 0x0C,

        /// <summary>
        /// 读取单元屏蔽信息
        /// </summary>
        [Description("读取单元屏蔽信息")]
        ReadUnit = 0x0D,
        /// <summary>
        /// 读取单元屏蔽信息
        /// </summary>
        [Description("分拣完成信息")]
        BoxComplete = 0x20,
        /// <summary>
        /// 测试
        /// </summary>
        F1 = 0xF1,
        /// <summary>
        /// 测试2
        /// </summary>
        F2 = 0xF2
    }



    public enum LightType
    {
        /// <summary>
        /// 左边开，右边关闭
        /// </summary>
        Left,
        /// <summary>
        /// 右边开，左边关闭
        /// </summary>
        Right,
        /// <summary>
        /// 全部开启
        /// </summary>
        ALLOpen,
        /// <summary>
        /// 全部关闭
        /// </summary>
        ALLCLose
    }


    public enum RestType
    {
        /// <summary>
        /// 0:清除数据复位
        /// </summary>
        Zore = 0,
        /// <summary>
        ///  1:保留数据复位
        /// </summary>
        Frist = 1,
        /// <summary>
        /// 2:不复位，只清除数据
        /// </summary>
        Second = 2
    }
    /// <summary>
    /// 设置单元信息时，设置权重值的类型
    /// </summary>
    public enum UintType
    {
        /// <summary>
        /// 按照体积计算
        /// </summary>
        Volume = 2,
        /// <summary>
        /// 按照数量计算
        /// </summary>
        Number = 1
    }

    /// <summary>
    /// 设备启动与关闭
    /// </summary>
    public enum StartStop
    {
        /// <summary>
        /// 设备开启
        /// </summary>
        [Description("设备启动成功")]
        Start = 1,
        /// <summary>
        /// 设备关闭
        /// </summary>
        [Description("传输线关闭成功")]
        Stop = 0

    }



    public enum ElectricStatus
    {
        /// <summary>
        /// 电子开始
        /// </summary>
        [Description("标签开始返回")]
        First = 0,
        /// <summary>
        /// 电子标签前半部分
        /// </summary>
        [Description("标签前半部分")]
        Second = 1,
        /// <summary>
        /// 电子标签接受完毕
        /// </summary>
        [Description("标签后半部分结束")]
        Third = 2
    }

    /// <summary>
    /// 送蓝标志
    /// 0：只发药品，不送篮子；0x55：发完药品后启动送蓝；
    /// </summary>
    public enum BasketState
    {
        /// <summary>
        /// 只发药，不送篮
        /// </summary>
        NoSong = 0x00,
        /// <summary>
        /// 发完药品后启动送蓝；
        /// </summary>
        Song = 0x55
    }

    /// <summary>
    ///  标定状态
    /// </summary>
    public enum UintStatus
    {
        /// <summary>
        /// 未标定
        /// </summary>
        Uncalibrated = 0x00,
        /// <summary>
        /// 已经标定
        /// </summary>
        AlreadyCalibration = 0x05

    }

    /// <summary>
    /// 箱子状态
    /// </summary>
    public enum BasketNoStatus
    {
        /// <summary>
        /// 无变更
        /// </summary>
        A = 0x00,
        /// <summary>
        /// 可用
        /// </summary>
        B = 0x02,
        /// <summary>
        /// 无料箱
        /// </summary>
        C = 0x03,
        /// <summary>
        /// 未启用
        /// </summary>
        D = 0x04

    }


    /// <summary>
    /// 错误信息
    /// </summary>
    public enum DrawerStatus
    {
        /*设备状态消息：编号从0x00到0x3F*/
        /// <summary>
        /// 正常状态0x00
        /// </summary>
        [Description("正常状态")]
        MSG_STATUS_OK = 0x00,//*正常状态，命令正常无误的被处理*/
        /// <summary>
        /// 忙，无法对命令进行处理0x01
        /// </summary>
        [Description("忙，无法对命令进行处理")]
        MSG_STATUS_BUSY = 0x01,//*忙，无法对命令进行处理*/
        /// <summary>
        /// 该药盒容积已满0x02
        /// </summary>
        [Description("该药盒容积已满")]
        MSG_STATUS_VOLUME_FILL = 0x02,//*该药盒容积已满*/
        /// <summary>
        /// 该药盒容积非满,暂时不会上报0x03
        /// </summary>
        [Description("该药盒容积非满,暂时不会上报")]
        MSG_STATUS_VOLUME_NOFILL = 0x03,//*该药盒容积非满,暂时不会上报*/

        /// <summary>
        /// 分拣信息已处理0x04
        /// </summary>
        [Description("分拣信息已处理")]
        MSG_STATUS_SORTINGPROCESS = 0x04,//*分拣信息已处理*/

        /// <summary>
        /// 未标定0x05
        /// </summary>
        [Description("未标定")]
        MSG_STATUS_UNCALIB = 0x05,//*未标定*/

        /// <summary>
        /// 单元已屏蔽 0x06
        /// </summary>
        [Description("单元已屏蔽")]
        MSG_STATUS_SHIELD = 0x06,//*单元已屏蔽*/


        [Description("重复接受相同指令")]
        MSG_NO_REPEAT_ERR = 0x07,                           /*重复接受相同指令*/

        /*错误消息：编号从0x40到0x7F*/
        /// <summary>
        /// 命令错误，接收到非法的命令0x40
        /// </summary>
        [Description("命令错误，接收到非法的命令")]
        MSG_ERROR_CMD = 0x40,//*命令错误，接收到非法的命令*/
        /// <summary>
        /// 参数错误，接收到非法的参数0x41
        /// </summary>
        [Description("参数错误，接收到非法的参数")]
        MSG_ERROR_PARAMETER = 0x41,//*参数错误，接收到非法的参数*/


        /*报警消息：编号从0x80到0xBF*/

        /// <summary>
        /// 电机运行超时0x80
        /// </summary>
        [Description("电机运行超时")]
        MSG_ALARM_MOTORRUNOT = 0x80,//*电机运行超时*/
        /// <summary>
        /// 接药篮子不存在0x81
        /// </summary>
        [Description("接药篮子不存在")]
        MSG_ALARM_BOXINEXIST = 0x81,//*接药篮子不存在*/

        /// <summary>
        /// 接药篮子号不匹配0x82
        /// </summary>
        [Description("接药篮子号不匹配")]
        MSG_ALARM_BOXUNMATCH = 0x82,//*接药篮子号不匹配*/
        /// <summary>
        /// 读卡器读卡失败 0x83
        /// </summary>
        [Description("读卡器读卡失败")]
        MSG_ALARM_RDICFAIL = 0x83,//*读卡器读卡失败*/

        /// <summary>
        /// 传输线停止,无法进行流程0x84
        /// </summary>
        [Description("传输线停止,无法进行流程")]
        MSG_ALARM_TRANSSTOP = 0x84,//*传输线停止,无法进行流程*/

        /// <summary>
        /// 堵料 0x85
        /// </summary>
        [Description("堵料")]
        MSG_ALARM_PUTTY = 0x85,//*堵料*/
        /// <summary>
        /// 药袋偏移量超出范围,会停止传输线0x86
        /// </summary>
        [Description("药袋偏移量超出范围,会停止传输线")]
        MSG_ALARM_BAGPOSOFFSETOUT = 0x86,//*药袋偏移量超出范围,会停止传输线*/

        /// <summary>
        /// 分拣失败0x87
        /// </summary>
        [Description("分拣失败")]
        MSG_ALARM_SORTINGFAIL = 0x87,//*分拣失败*/
        /// <summary>
        /// 分拣信息缓存已满,会停止传输线0x88
        /// </summary>
        [Description("分拣信息缓存已满,会停止传输线")]
        MSG_ALARM_SORTINGCACHEFILL = 0x88,//*分拣信息缓存已满,会停止传输线*/

        /// <summary>
        /// 没有检测到药袋信息对应药袋,指收到上位机发送过来的药袋信息却没有检测到药袋0x89
        /// </summary>
        [Description("没有检测到药袋信息对应药袋,指收到上位机发送过来的药袋信息却没有检测到药袋")]
        MSG_ALARM_NODETEBAG = 0x89,//*没有检测到药袋信息对应药袋,指收到上位机发送过来的药袋信息却没有检测到药袋*/
        /// <summary>
        /// 伺服驱动器报警0x8A
        /// </summary>
        [Description("伺服驱动器报警")]
        MSG_ALARM_SERVODRIVER = 0x8A,//*伺服驱动器报警*/
        /// <summary>
        /// 药袋编号相同 0x8B
        /// </summary>
        [Description("药袋编号相同")]
        MSG_ALARM_BAGNUMSAME = 0x8B,//*药袋编号相同*/

        [Description("检测到异常,请重新开始")]
        MSG_ALARM_INDEX_ERR = 0x8D,//*ID不匹配*/

        [Description("药袋掉错位置")]
        MSG_ALARM_SORTINGERR = 0x8C,                           /*药袋掉错位置*/

        [Description("模组通讯异常")]
        MSG_ALARM_CAN_ERR = 0x8E,

        [Description("药袋长度异常")]
        MSG_ALARM_BAGLEN_ERR = 0x8F,                           /*药袋长度异常*/

        [Description("没有数据错误")]
        MSG_ALARM_NOINFO_ERR = 0x90,                           /*没有数据错误*/

        [Description("传感器异常")]
        MSG_ALARM_SENSOR_ERR = 0x91,

        [Description("卡药")]
        MSG_ALARM_STTR_ERR = 0x92,
        /*设备异常消息：编号从0xC0到0xFF*/

        /// <summary>
        /// 读卡器通信异常0xC0
        /// </summary>
        [Description("读卡器通信异常")]
        MSG_TROUBLE_READERCOMM = 0xC0,//*读卡器通信异常*/

        /// <summary>
        /// 读卡器异常0xC1
        /// </summary>
        [Description("读卡器通信异常")]
        MSG_TROUBLE_READER = 0xC1,//*读卡器异常*/


    }



    /// <summary>
    /// 扫描仪开启与关闭
    /// </summary>
    public enum HardStartStop
    {
        /// <summary>
        /// 开始
        /// </summary>
        Start = 0x5B,
        /// <summary>
        /// 结束
        /// </summary>
        Stop = 0x5D
    }




}
