using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Hnbc.SSMain
{
    public class OwnerUser
    {

        private static OwnerUser instance;// = new OwnerUser();
        private static object _lock = new object();
        private string localIPAddress;
        public static OwnerUser Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new OwnerUser();
                        }
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// 初始化本地IP地址
        /// </summary>
        private void InitializeLocalIPAddress()
        {
            try
            {
                // 获取主机名
                string hostName = Dns.GetHostName();

                // 获取所有IP地址
                IPAddress[] addresses = Dns.GetHostAddresses(hostName);

                // 优先获取IPv4地址
                foreach (IPAddress address in addresses)
                {
                    if (address.AddressFamily == AddressFamily.InterNetwork) // IPv4
                    {
                        localIPAddress = address.ToString();
                        return;
                    }
                }

                // 如果没有IPv4地址，获取第一个可用的IP地址
                if (addresses.Length > 0)
                {
                    localIPAddress = addresses[0].ToString();
                }
                else
                {
                    localIPAddress = "127.0.0.1"; // 默认回环地址
                }
            }
            catch (Exception ex)
            {
                // 如果获取IP失败，使用默认值
                localIPAddress = "127.0.0.1";
                // 这里可以记录日志
               // System.Diagnostics.Debug.WriteLine($"获取本地IP地址失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取本地IP地址（外部调用方法）
        /// </summary>
        /// <returns>本地IP地址字符串</returns>
        public string GetLocalIPAddress()
        {
            return localIPAddress;
        }

        /// <summary>
        /// 重新获取本地IP地址（如果需要刷新IP）
        /// </summary>
        public void RefreshLocalIPAddress()
        {
            InitializeLocalIPAddress();
        }

        /// <summary>
        /// 
        /// </summary>
        private BindingListView<MSysFramUser> sysListUser = new BindingListView<MSysFramUser>();

        /// <summary>
        /// 所有用户数据
        /// </summary>
        public BindingListView<MSysFramUser> SysListUser
        {
            get { return sysListUser; }
            set { sysListUser = value; }
        }
        /// <summary>
        /// 
        /// </summary>
        private BindingListView<MSysFramUser> sysListEmployeeUser = new BindingListView<MSysFramUser>();

        /// <summary>
        /// 所有用户数据,包括没有账号的人员
        /// </summary>
        public BindingListView<MSysFramUser> SysListEmployeeUser
        {
            get { return sysListEmployeeUser; }
            set { sysListEmployeeUser = value; }
        }
        private MSysFramUser currentLoginUser;
        /// <summary>
        /// 当前登录用户
        /// </summary>
        public MSysFramUser CurrentLoginUser
        {
            get { return currentLoginUser; }
            set { currentLoginUser = value; }
        }

        private MSysFramUser currentLoginUserII;
        /// <summary>
        /// 当前第二个用户，用户很是奇葩。
        /// </summary>
        public MSysFramUser CurrentLoginUserII
        {
            get { return currentLoginUserII; }
            set { currentLoginUserII = value; }
        }

        private MSysMachine currentMachine;
        /// <summary>
        /// 当前机器类型
        /// </summary>
        public MSysMachine CurrentMachine
        {
            get { return currentMachine; }
            set { currentMachine = value; }
        }

        private List<MSysFramRoleMenu> sysListRoleMenus = new List<MSysFramRoleMenu>();
        /// <summary>
        /// 权限菜单数据
        /// </summary>
        public List<MSysFramRoleMenu> SysListRoleMenus
        {
            get { return sysListRoleMenus; }
            set { sysListRoleMenus = value; }
        }


        /// <summary>
        /// 获取医院信息
        /// </summary>
        public MSysOrganization SysOrganization { set; get; }

        /// <summary>
        /// 临时的登录判断用的登录用户，注销时需要清空
        /// </summary>
        public MSysFramUser UserLoginTempI { set; get; }

        /// <summary>
        /// 临时的登录判断用的登录用户，注销时需要清空
        /// </summary>
        public MSysFramUser UserLoginTempII { set; get; }

        /// <summary>
        /// 见证人
        /// </summary>
        public MSysFramUser WitnessUser { set; get; }




    }
}
