using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace WordDetect
{
    public class DeepSeekClient
    {
        private readonly string _apiKey;
        private readonly string _url = "https://api.deepseek.com/chat/completions";

        public DeepSeekClient(string apiKey)
        {
            _apiKey = apiKey;
        }

        /// <summary>
        /// 发送消息给 DeepSeek Chat API 并返回响应
        /// </summary>
        /// <param name="userMessage">用户消息</param>
        /// <returns>返回 JSON 响应字符串</returns>
        public string SendChatRequest(string userMessage)
        {
            // 构造 JSON 请求体
            string jsonData = string.Format(@"
            {{
                ""model"": ""deepseek-chat"",
                ""messages"": [
                    {{""role"": ""system"", ""content"": ""You are a helpful assistant."" }},
                    {{""role"": ""user"", ""content"": ""{0}"" }}
                ],
                ""stream"": false
            }}", userMessage);

            // 创建请求
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(_url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("Authorization", "Bearer " + _apiKey);

            // 写入请求体
            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(jsonData);
            }

            // 读取响应
            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string error = reader.ReadToEnd();
                    return "Error: " + error;
                }
            }
        }
        public string conneted(string promt)
        {
            string apiKey = _apiKey;
            DeepSeekClient client = new DeepSeekClient(apiKey);

            string response = client.SendChatRequest("Hello!");
            return response;
        }

    }
}
