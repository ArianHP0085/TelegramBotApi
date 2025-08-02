using Microsoft.EntityFrameworkCore;

namespace TelegramBotApi.Data
{
    public class BotDbContext : DbContext
    {
        public BotDbContext(DbContextOptions<BotDbContext> options) : base(options) { }


        public DbSet<File> Files { get; set; }
        public DbSet<TelegramUser> TelegramUsers { get; set; }
    }

}

