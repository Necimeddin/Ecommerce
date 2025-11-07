using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Yeni_Porto_Demo.NotificationServices
{
    public class TelegramService
    {
        private readonly string _botToken = "8463256727:AAG3lItZYZor-o5uveU4KJaMlHVlUMxSc1U";
        private readonly string _chatId = "1381558546";
        public async Task SendMessageAsync(string message)
        {
            using (var httpClient = new HttpClient())
            {
                var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";

                var data = new
                {
                    chat_id = _chatId,
                    text = message
                };

                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await httpClient.PostAsync(url, content);
            }
        }
    }
}