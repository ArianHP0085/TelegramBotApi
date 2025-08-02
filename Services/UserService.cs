using Microsoft.EntityFrameworkCore;
using Telegram.Bot.Types;
using TelegramBotApi.Data;

namespace TelegramBotApi.Services
{
    public class UserService(BotDbContext db)
    {
      
        public async Task<TelegramUser> RegisterUserAsync(User tguser)
        {
            var user = await db.TelegramUsers.FirstOrDefaultAsync(a => a.TelegramUserId == tguser.Id);
            
            if (user == null)
            {
                user = new TelegramUser
                {
                    TelegramUserId = tguser.Id
                };
                await db.TelegramUsers.AddAsync(user);
                await db.SaveChangesAsync();
            }
            return user;

        }

        public async Task ToggleWaitingState(TelegramUser user, BotDbContext db)
        {
            var res = await db.TelegramUsers.FirstOrDefaultAsync(u => u.TelegramUserId == user.TelegramUserId);
            if (res != null)
                if (res.CurrentState == "NotWaiting")
                {
                    res.CurrentState = "Waiting";
                }
                else
                {
                    res.CurrentState = "NotWaiting";
                }
            await db.SaveChangesAsync();
        }
    }
}
