using Telegram.Bot.Types;
using TelegramBotApi.Dispatcher;

namespace TelegramBotApi
{
    public class UpdateHandler(UpdateDispatcher dispatcher)
    {
        public async Task HandleUpdateAsync(Update update)
        {
            await dispatcher.DisPatch(update);
        }
    }
}