using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Hnbc.SSMain
{
    /// <summary>
    /// 深圳儿童医院分拣机PIVAS互传数据服务类接口
    /// </summary>
    [ServiceContract]
    public interface IHNBCService
    {
        /// <summary>
        ///深圳儿童医院分拣机PIVAS互传数据服务类接口
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        [OperationContract]
        string SendBarCode(string barcode);
    }
}
