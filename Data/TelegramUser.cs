
namespace TelegramBotApi.Data
{
    public class TelegramUser
    {
        public long TelegramUserId { get; set; }

        // رابطه یک به چند با فایل‌ها
        public List<File>? Files { get; set; }

        // وضعیت فعلی کاربر (مثلاً "WaitingForFile" یا null)
        public UserState CurrentState { get; set; } = UserState.NotWaiting;



        public enum UserState
        {
            NotWaiting = 0,
            Waiting = 1
        }
    }
}
