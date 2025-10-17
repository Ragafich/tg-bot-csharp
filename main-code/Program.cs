using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TelegramBotExample;

class Program
{
    static async Task Main(string[] args)
    {
        // Замените на ваш токен бота от @BotFather
        var botToken = "YOUR_BOT_TOKEN_HERE";

        if (string.IsNullOrEmpty(botToken) || botToken == "YOUR_BOT_TOKEN_HERE")
        {
            Console.WriteLine("❌ Пожалуйста, укажите токен бота в переменной botToken");
            Console.WriteLine("Получить токен можно у @BotFather в Telegram");
            return;
        }

        var bot = new AdvancedTelegramBot(botToken);

        try
        {
            await bot.StartBotAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка запуска бота: {ex.Message}");
        }
    }
}