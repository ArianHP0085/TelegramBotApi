using Telegram.Bot.Types.ReplyMarkups;

namespace TelegramBotApi.Utilities
{
    public static class Keyboards
    {
        public static InlineKeyboardMarkup UploadOptions()
        {
            return new InlineKeyboardMarkup(new[]
            {
            new[] { InlineKeyboardButton.WithCallbackData("📤 ارسال به کانال", "/upload_to_channel") },
            new[] { InlineKeyboardButton.WithCallbackData("❌ لغو", "/cancel") }
        });
        }

        public static ReplyKeyboardMarkup MainMenu()
        {
            return new ReplyKeyboardMarkup(
            [
                ["📁 آپلود فایل", "ℹ️ راهنما"],
            ["حمایت"]
            ])
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = false
            };
        }
        public static ReplyKeyboardMarkup Cancelling()
        {
            return new ReplyKeyboardMarkup(
            [
                ["cancell"]
            ])
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = false
            };
        }
    }

}
