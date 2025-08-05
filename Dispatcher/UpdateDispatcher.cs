using Telegram.Bot.Types;
using TelegramBotApi.interfaces;

namespace TelegramBotApi.Dispatcher
{
    public class UpdateDispatcher(IEnumerable<ICommandHandler> handlers)
    {
        private readonly IEnumerable<ICommandHandler> _handlers = handlers;

        public async Task DisPatch(Update update)
        {
            var handler = _handlers.FirstOrDefault(h => h.CanHandle(update));

            if (handler != null)
                await handler.HandleAsync(update);
            

        }

    }
}