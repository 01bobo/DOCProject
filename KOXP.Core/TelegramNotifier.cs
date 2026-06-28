using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KOXP.Core;

public static class TelegramNotifier
{
	private static readonly HttpClient client = new HttpClient();

	public static string BotToken { get; set; } = "";


	public static string ChatId { get; set; } = "";


	public static bool IsEnabled { get; set; } = false;


	public static async Task SendMessageAsync(string message)
	{
		if (!IsEnabled || string.IsNullOrEmpty(BotToken) || string.IsNullOrEmpty(ChatId))
		{
			return;
		}
		try
		{
			string requestUri = "https://api.telegram.org/bot" + BotToken + "/sendMessage";
			var value = new
			{
				chat_id = ChatId,
				text = message,
				parse_mode = "Markdown"
			};
			StringContent content = new StringContent(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json");
			await client.PostAsync(requestUri, content);
		}
		catch
		{
		}
	}
}
