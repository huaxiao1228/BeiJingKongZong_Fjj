using Hnbc.Models;
using Hnbc.SSMain.Views;
using Hnbc.Protocol.SerialCode.SS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

//此类主要用于 比较器，通过不同的类型来显示不同的样式或者不显示等等
namespace Hnbc.SSMain.Common
{
    /// <summary>
    /// 比较器，显示用户是否已经录入指纹
    /// </summary>
    public class ConverterRegisterFinger : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value != null)
            {
                string state = value.ToString();
                if (state.Length > 10)
                    return "已注册";
                else
                {
                    return "未录入";
                }
            }
            return "未录入";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }

    /// <summary>
    /// 比较器，显示用户性别
    /// </summary>
    public class SexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value != null)
            {
                string state = value.ToString();
                return SysMemory.Instance.CategoryDictionary[Category.XB][state].DictionaryValue;
            }
            else
            {
                return SysMemory.Instance.CategoryDictionary[Category.XB]["1"].DictionaryValue;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }




    /// <summary>
    /// 比较器
    /// 获取科室绑定药篮号的组合
    /// </summary>
    public class ConverterBaskNoString : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value != null)
            {
                string departmentID = value.ToString();

                string basketNos = "";

                foreach (var item in SysMemory.Instance.DicBaseketDepartment.Values)
                {
                    if (item.DepartmentID == departmentID)
                    {
                        basketNos += "◢"+item.BasketID +" " ;
                    }
                }
                return basketNos;
            }
            else
            {
                return "No basket";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }


    /// <summary>
    /// 分拣队列状态信息
    /// </summary>
    public class PrescriptionMessageStarusConvert : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            int statusMessage = (int)value;

            return ((StatusMessage)statusMessage).GetEnumDescription();
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }


    




 

 
    



}
