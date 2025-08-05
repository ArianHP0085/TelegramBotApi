using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TelegramBotApi.interfaces;

namespace TelegramBotApi.CommandHandlers
{
    public class StartCommandHandler(ITelegramBotClient bot) : ICommandHandler
    {
        private readonly ITelegramBotClient _bot = bot;

        public bool CanHandle(Update update)
        {
            return update.Type == UpdateType.Message
            && update.Message?.Text != null
            && update.Message.Text.StartsWith("/start");
        }

        public async Task HandleAsync(Update update)
        {
            await _bot.SendMessage(update.Message!.From!.Id,
            $"Wellcome USER {update.Message.From.FirstName}",
            replyParameters: update.Message.Id);
        }
    }
}