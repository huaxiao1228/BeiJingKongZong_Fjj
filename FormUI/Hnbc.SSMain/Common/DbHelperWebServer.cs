using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
namespace Hnbc.DSMain.Common
{
    public class DbHelperWebServer
    {
        /// <summary>
        /// 字符串json数组转换为对象
        /// </summary>
        /// <param name="jsonString">json字符串</param>
        /// <param name="obj">转换出来的对象</param>
        /// <returns></returns>
        public static object JsonToObject(string jsonString, object obj)
        {
            return JsonConvert.DeserializeObject(jsonString, obj.GetType());
        }
        /// <summary>
        /// HttpClient实现Get请求同步方式
        /// </summary>
        public static string GetJsonResult(string url)
        {
            //创建HttpClient（注意传入HttpClientHandler）
            var handler = new HttpClientHandler() { };
            using (HttpClient http = new HttpClient(handler))
            {
                //await异步等待回应
                Task<HttpResponseMessage> response = http.GetAsync(url);
                //确保HTTP成功状态值
                response.Result.EnsureSuccessStatusCode();
                //获取json字符串数组
                Task<string> json = response.Result.Content.ReadAsStringAsync();
                return json.Result;
            }
        }
        /// <summary>
        /// HttpClient实现Post请求同步方式
        /// </summary>
        public static string PostJsonResult(string url, string data)
        {
            try
            {
                //创建HttpClient（注意传入HttpClientHandler）
                var handler = new HttpClientHandler() { };
                using (HttpClient http = new HttpClient(handler))
                {
                    // 设置默认的头部信息
                    //http.DefaultRequestHeaders.Add("Domain", "SZHC_MZYG");
                    //http.DefaultRequestHeaders.Add("key", "aa66f4c5-feba-4e2a-8f2a-053334251cf3");
                    //http.DefaultRequestHeaders.Add("ContentType", "application/json");
                    var postData = new StringContent(data, Encoding.UTF8, "application/json");
                    //await异步等待回应
                    Task<HttpResponseMessage> response = http.PostAsync(url, postData);
                    //确保HTTP成功状态值
                    response.Result.EnsureSuccessStatusCode();
                    //获取json字符串数组
                    Task<string> json = response.Result.Content.ReadAsStringAsync();
                    return json.Result;
                }
                //  return "";
            }
            catch (Exception ex)
            {
                return "";
            }

        }
    }
}
