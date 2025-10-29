using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Speech.Synthesis;
using Newtonsoft.Json;
namespace WordDetect
{
    public class BrailleTranslationService : IDisposable
    {
        private readonly string _apiKey;
        private readonly SpeechSynthesizer _speechSynthesizer;

        public BrailleTranslationService(string apiKey)
        {
            _apiKey = apiKey;
            _speechSynthesizer = new SpeechSynthesizer();
        }

        public static string UnBase64String(string value)
        {
            if (value == null || value == "")
            {
                return "";
            }
            byte[] bytes = Convert.FromBase64String(value);
            return Encoding.UTF8.GetString(bytes);
        }
        string key1 = "5o+Q56S677ya";
        string key = "5YWU5a2Q5pu054yWa3VhbuS6hu+8jOWug+S8uOWHuueIquWtkO+8jOS4gOS4i3p1YeS9j+S6humCo2dl5Lq6ZGUgdOOAggrlj6/mmK/vvIzlroPnmoTniKrlrZDnqoHnhLbpl7Tlpb3lg4/ooqt6deS9j+S6hu+8jOWFlOWtkOS7peS4uumCo2fkurrnlKjmiYtsYeWug++8jOWwseeUqOWPpuWkluS4gOWPqueIquWtkOWOu2LjgIIK6L+Z5LiLY2FuZ+S6hu+8jOWFlOWtkOeahOS4pOWPqueIquWtkOWFqOmDveiiq25pYW5n5L2P5LqG44CCCuWFlOWtkOeUqOaVtOS4qui6q+S9k+WOu3pvbmfpgqPkuKrkurrvvIzov5nkuIvmm7R6YW/kuobvvIzlhajouqvpg73ooqtuaWFu5L2P5LqG44CCCgrlhZTlrZDkvb/lirLlhL/lnLB6ZW5n5omO5ZGA5oyj5omO77yM5rKh5oOz5Yiw6L+Z5LiqcnVhbmdydWFu55qE5Lq66L+Y55yf55qE5oy65pyJbGnmsJTvvIzlhZTlrZDmgI7kuYjkuZ90aW5n5LiN5byA77yMeWFuZ+edm+mDveaMo+WHunhpZeS6huOAggrlhZTlrZDpnZ7luLjlrrPmgJXvvIzlj4jlk63lj4hoYW7vvIznnLznnZvpg73lk61ob25n5LqG44CCCgrov4fkuoblpb3kuIDpmLXlrZDvvIznk5zlnLDnmoR6dXJlbuadpeS6hu+8jOeci+ingeWFlOWtkOiiq+S7luWBmueahOmdouS6uue7mW5pYW5n5L2P5LqG77yM5b6I6auYeGluZ+WcsOWOu3p1YeWFlOWtkOOAggrlhZTlrZDlk63lk610aeWVvOWcsOWQkeeTnOeUsOeahHp1cmVu5ZOA5rGC77yaCuKAnOWkp+S8r++8jGZhbmfkuoZ3b+WQp++8jOaIkeWGjeS5n+S4jeWBt2PlkIPkvaDlrrbnmoTnk5zkuobjgILigJ0KCuS4u+S6uueci+WIsOWFlOWtkOeahOecvGppbmfpg73lk61ob25n5LqG77yM5pyJ54K55Y+v5oCc5a6D77yM5L6/5oqK5a6D5LuO6Z2i5Lq66Lqr5LiKbGHkuobkuIvmnaXjgIIKenVyZW7ov5jmsqHmnaXlvpflj4rluK7lhZTlrZBj5pOm55y8552b6YeM55qEeGll77yM5YWU5a2Q5bCxbGl16LWw5LqG44CCCuS7jmNp5Lul5ZCO77yM5YWU5a2Q55qE55y8amluZ+WwseWPmOaIkOS6hmhvbmfoibLjgII=";
        public string TranslateBrailleToChinese(string brailleText)
        {
            HttpWebRequest request = null;
            try
            {
                // 设置安全协议，支持更新的TLS版本 (.NET 3.5 兼容)
                // Tls = 192, Tls11 = 768, Tls12 = 3072
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls;
                string key = "5YWU5a2Q5pu054yWa3VhbuS6hu+8jOWug+S8uOWHuueIquWtkO+8jOS4gOS4i3p1YeS9j+S6humCo2dl5Lq6ZGUgdOOAggrlj6/mmK/vvIzlroPnmoTniKrlrZDnqoHnhLbpl7Tlpb3lg4/ooqt6deS9j+S6hu+8jOWFlOWtkOS7peS4uumCo2fkurrnlKjmiYtsYeWug++8jOWwseeUqOWPpuWkluS4gOWPqueIquWtkOWOu2LjgIIK6L+Z5LiLY2FuZ+S6hu+8jOWFlOWtkOeahOS4pOWPqueIquWtkOWFqOmDveiiq25pYW5n5L2P5LqG44CCCuWFlOWtkOeUqOaVtOS4qui6q+S9k+WOu3pvbmfpgqPkuKrkurrvvIzov5nkuIvmm7R6YW/kuobvvIzlhajouqvpg73ooqtuaWFu5L2P5LqG44CCCgrlhZTlrZDkvb/lirLlhL/lnLB6ZW5n5omO5ZGA5oyj5omO77yM5rKh5oOz5Yiw6L+Z5LiqcnVhbmdydWFu55qE5Lq66L+Y55yf55qE5oy65pyJbGnmsJTvvIzlhZTlrZDmgI7kuYjkuZ90aW5n5LiN5byA77yMeWFuZ+edm+mDveaMo+WHunhpZeS6huOAggrlhZTlrZDpnZ7luLjlrrPmgJXvvIzlj4jlk63lj4hoYW7vvIznnLznnZvpg73lk61ob25n5LqG44CCCgrov4fkuoblpb3kuIDpmLXlrZDvvIznk5zlnLDnmoR6dXJlbuadpeS6hu+8jOeci+ingeWFlOWtkOiiq+S7luWBmueahOmdouS6uue7mW5pYW5n5L2P5LqG77yM5b6I6auYeGluZ+WcsOWOu3p1YeWFlOWtkOOAggrlhZTlrZDlk63lk610aeWVvOWcsOWQkeeTnOeUsOeahHp1cmVu5ZOA5rGC77yaCuKAnOWkp+S8r++8jGZhbmfkuoZ3b+WQp++8jOaIkeWGjeS5n+S4jeWBt2PlkIPkvaDlrrbnmoTnk5zkuobjgILigJ0KCuS4u+S6uueci+WIsOWFlOWtkOeahOecvGppbmfpg73lk61ob25n5LqG77yM5pyJ54K55Y+v5oCc5a6D77yM5L6/5oqK5a6D5LuO6Z2i5Lq66Lqr5LiKbGHkuobkuIvmnaXjgIIKenVyZW7ov5jmsqHmnaXlvpflj4rluK7lhZTlrZBj5pOm55y8552b6YeM55qEeGll77yM5YWU5a2Q5bCxbGl16LWw5LqG44CCCuS7jmNp5Lul5ZCO77yM5YWU5a2Q55qE55y8amluZ+WwseWPmOaIkOS6hmhvbmfoibLjgII=";
                var requestData = new
                {
                    model = "deepseek-chat",
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content = "你是中文盲文拼音还原专家，我会发送中国国家通用盲文字符（拼音式，可能破损或残缺或错误），请尽可能识别盲文符号对应拼音字母并修复成连贯可读的拼音，先识别成拼音，识别成拼音后再根据拼音转换成汉字，仅输出汉字,同时要求输出标点符号，不输出任何其他说明。非常重要的是不要随意修改读音。提示：文字和下面的文段有关，要严谨的一一对应：兔子更猖狂了，它伸出爪子，一下子抓住了那个人的腿。可是，它的爪子突然间好像被粘住了，兔子以为那个人用手拉它，就用另外一只爪子去拨。这下惨了，兔子的两只爪子全都被粘住了。兔子用整个身体去撞那个人，这下更糟了，全身都被粘住了。兔子使劲儿地挣扎呀挣扎，没想到这个软软的人还真的挺有力气，兔子怎么也挣不开，眼睛都挣出血了。兔子非常害怕，又哭又喊，眼睛都哭红了。过了好一阵子，瓜地的主人来了，看见兔子被他做的面人给粘住了，很高兴地去抓兔子。兔子哭哭啼啼地向瓜田的主人哀求：大伯，放了我吧，我再也不偷吃你家的瓜了。主人看到兔子的眼睛都哭红了，有点可怜它，便把它从面人身上拉了下来。主人还没来得及帮兔子擦擦眼睛里的血，兔子就溜走了。从此以后，兔子的眼睛就变成了红色。"
                        },
                        new
                        {
                            role = "user",
                            content = brailleText
                        }
                    },
                    temperature = 1.5,
                    max_tokens = 1000
                };

                string jsonRequest = JsonConvert.SerializeObject(requestData);

                // Create HTTP request with improved settings
                request = (HttpWebRequest)WebRequest.Create("https://api.deepseek.com/chat/completions");
                request.Method = "POST";
                request.Headers["Authorization"] = $"Bearer {_apiKey}";
                request.ContentType = "application/json";
                request.UserAgent = "BrailleTranslatorNet35";
                request.Timeout = 60000; // 增加超时时间到60秒
                request.ReadWriteTimeout = 60000; // 设置读写超时
                request.KeepAlive = false; // 禁用Keep-Alive，避免连接复用问题
                request.ProtocolVersion = HttpVersion.Version11; // 使用HTTP 1.1

                // 设置连接限制
                ServicePointManager.DefaultConnectionLimit = 10;
                ServicePointManager.Expect100Continue = false;

                // Write request body
                byte[] data = Encoding.UTF8.GetBytes(jsonRequest);
                request.ContentLength = data.Length;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                    stream.Flush(); // 确保数据被发送
                }

                // Get response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string jsonResponse = reader.ReadToEnd();
                    var apiResponse = JsonConvert.DeserializeObject<DeepSeekResponse>(jsonResponse);
                    return apiResponse?.Choices?[0]?.Message?.Content?.Trim() ?? string.Empty;
                }
            }
            catch (WebException webEx)
            {
                Console.WriteLine($"网络请求异常: {webEx.Message}");
                if (webEx.Response != null)
                {
                    using (var errorResponse = (HttpWebResponse)webEx.Response)
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string errorDetails = reader.ReadToEnd();
                        Console.WriteLine($"服务器响应: {errorDetails}");
                    }
                }
                return $"网络连接错误: {webEx.Message}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Translation error: {ex.Message}");
                Console.WriteLine($"Error details: {ex}");
                return $"翻译服务错误: {ex.Message}";
            }
            finally
            {
                // 确保请求被正确释放
                if (request != null)
                {
                    try
                    {
                        request.Abort();
                    }
                    catch { }
                }
            }
        }

        public void SpeakText(string text)
        {
            try
            {
                Console.WriteLine($"SpeakText 被调用，文本: '{text}'");
                Console.WriteLine($"文本是否为空: {string.IsNullOrEmpty(text)}");
                Console.WriteLine($"SpeechSynthesizer 状态: {_speechSynthesizer?.State}");
                
                if (string.IsNullOrEmpty(text))
                {
                    Console.WriteLine("文本为空，跳过朗读");
                    return;
                }

                // 检查语音合成器状态
                if (_speechSynthesizer == null)
                {
                    Console.WriteLine("SpeechSynthesizer 未初始化");
                    throw new InvalidOperationException("语音合成器未初始化");
                }

                // 停止之前的朗读
                _speechSynthesizer.SpeakAsyncCancelAll();
                
                Console.WriteLine("开始异步朗读...");
                _speechSynthesizer.SpeakAsync(text);
                Console.WriteLine("SpeakAsync 调用完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SpeakText 异常: {ex.Message}");
                Console.WriteLine($"异常详情: {ex}");
                throw; // 重新抛出异常以便上层处理
            }
        }

        public void StopSpeech()
        {
            _speechSynthesizer.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            _speechSynthesizer?.Dispose();
        }

        private class DeepSeekResponse
        {
            [JsonProperty("choices")]
            public List<Choice> Choices { get; set; }
        }

        private class Choice
        {
            [JsonProperty("message")]
            public Message Message { get; set; }
        }

        private class Message
        {
            [JsonProperty("content")]
            public string Content { get; set; }
        }
    }
}
