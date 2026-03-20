using Hnbc.Access.BusinessServer;
using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.SS
{
    /// <summary>
    /// 此类主要用于小柜，登录
    /// 视频 菜单 机器 用户 科室信息的读取或写入
    /// </summary>
    public class MSysUserFramBusiness : Business
    {

        public IMSysUserFram server = null;
        public MSysUserFramBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("SS.MSysUserFramServer")) as IMSysUserFram;
        }
        /// <summary>
        /// 获取菜单信息
        /// </summary>
        /// <param name="userId">用户登录Id</param>
        /// <param name="machineType">产品类型</param>
        /// <returns></returns>
        public List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
        {
            try
            {
                return server.GetMenuByUserId(userId, machineType);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<MSysFramUser> GetSysFramList(string machineId)
        {
            try
            {
                List<MSysFramUser> listSysUser = server.GetSysFramList(machineId);
                return listSysUser;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 获取机器信息
        /// </summary>
        /// <param name="machineNo">机器编号</param>
        /// <returns></returns>
        public MSysMachine GetSysMachine(string machineNo)
        {
            try
            {
                return server.GetSysMachine(machineNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取小柜所有的用户信息
        /// </summary>
        /// <param name="machineId">机器Id</param>
        /// <returns></returns>
        public BindingListView<MSysFramUser> GetSysFramUserList(string machineId)
        {
            try
            {
                List<MSysFramUser> listSysUser = server.GetSysFramUserList(machineId);
                BindingListView<MSysFramUser> listBindUser = new BindingListView<MSysFramUser>();
                foreach (var item in listSysUser)
                {
                    listBindUser.Add(item);
                }
                return listBindUser;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取医院信息根节点
        /// </summary>
        /// <returns></returns>
        public MSysOrganization GetSysOrganization()
        {
            try
            {
                return server.GetSysOrganization();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取所有的科室
        /// </summary>
        /// <returns></returns>
        public List<MSysOrganization> GetALLSysOrganization()
        {
            try
            {
                return server.GetALLSysOrganization();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool UpdateSysOrganization(MSysOrganization md, int MaxSortNum)
       {
           try
           {
               return server.UpdateSysOrganization(md, MaxSortNum);
           }
           catch (Exception ex)
           {
               throw ex;
               return false;
           }
       }

        /// <summary>
        /// 写入视频记录
        /// </summary>
        /// <param name="sysVideo">视频记录对象</param>
        public void AddSysVideo(MSysVideo sysVideo)
        {
            try
            {
                server.AddSysVideo(sysVideo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateSysVideo(MSysVideo sysVideo)
        {
            try
            {
                server.UpdateSysVideo(sysVideo);
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        public bool ExistsSysVideo(string videoId, string machineId, string videoUrl)
        {
            try
            {
                return server.ExistsSysVideo(videoId, machineId, videoUrl);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 获取字典
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary()
        {
            return server.GetMSysDictionary();
        }

        public MSysEmployeeDetail GetSysEmployeeDetail(string employeeId)
        {
            try
            {
                return server.GetSysEmployeeDetail(employeeId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool AddMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            try
            {
                return server.AddMsSysEmployeeDetail(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            try
            {
                return server.UpdateMsSysEmployeeDetail(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





        /// <summary>
        /// 系统参数字典
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetSysConfingDictionary()
        {
            try
            {
                return server.GetSysConfingDictionary();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 获取数据权限
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId)
        {
            return server.GetListMSysDataPermissionByUserId(userId);
        }


        /// <summary>
        /// 自动更新软件，获取信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public MSysAutoupdate GetMSysAutoupdate(string machineType, string machineBranch)
        {


            try
            {

                return server.GetMSysAutoupdate(machineType, machineBranch);
            }
            catch (Exception ex)
            {
                //如果数据权限报错，则直接返回空list
                return null;
            }
        }

        /// <summary>
        /// 修密码
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        public bool UpdateUserPwd(string userId, string pwd)
        {
            try
            {
                return server.UpdateUserPwd(userId, pwd);
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }



        /// <summary>
        /// 获取系统时间
        /// </summary>
        /// <returns></returns>
        public DateTime GetSysMySqlTime()
        {
            try
            {
                return server.GetSysMySqlTime();
            }
            catch (Exception ex)
            {
                return new DateTime(2400, 1, 1);
            }
        }
        public bool AddSysUser(MSysFramUser model)
        {
            try
            {
                return server.AddSysUser(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool UpdateSysUser(MSysFramUser model)
        {
            try
            {
                return server.UpdateSysUser(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool DeletaSysUser(MSysFramUser model)
        {
            try
            {
                return server.DeletaSysUser(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
