using Telegram.Bot.Types;

namespace TelegramBotApi.interfaces
{
    public interface ICommandHandler
    {
        public bool CanHandle(Update update);
        Task HandleAsync(Update update);
    }

}