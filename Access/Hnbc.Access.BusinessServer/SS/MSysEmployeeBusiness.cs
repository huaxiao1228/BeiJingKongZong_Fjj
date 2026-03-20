using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hnbc.Access.IServer.SS;
using Hnbc.Models;
using System.Data;

namespace Hnbc.Access.BusinessServer.SS
{
    public class MSysEmployeeBusiness : Business
    {
        public IMSysEmployee server = null;
        public MSysEmployeeBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("SS.MSysEmployeeServer")) as IMSysEmployee;
        }

        public bool AddSysEmployee(MSysEmployee model)
        {
            try
            {
                return server.AddSysEmployee(model);
            }
            catch
            {
                return false;
            }
        }


        public List<MSysFramUser> GetSysFramUserList(string where)
        {
            try
            {
                //DataSet dt = server.GetSysEmployeeList(where);
                //return server.GetSysFramUserList(dt);

                //List<MSysFramUser> listSysUser= serv.GetSysFramUserList(dt);
                //BindingListView<MSysFramUser> listBindUser = new BindingListView<MSysFramUser>();
                //foreach (var item in listSysUser)
                //{
                //    listBindUser.Add(item);
                //}
                //return listBindUser;

                return server.GetSysFramUserList(where);
            }
            catch
            {
                return null;
            }
        }
        public bool UpdUserInfo(string id, int length, byte[] bs)
        {
            try
            {
                if (server.ExistsEmployeeDetail(id))
                {
                    return server.UpdUserInfo(id, length, bs);

                }
                else
                {
                    if (server.AddSysEmployeeDetail(id))
                    {
                        return server.UpdUserInfo(id, length, bs);
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
