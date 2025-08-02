using Telegram.Bot.Types;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InlineQueryResults;
using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using TelegramBotApi.Data;
using TelegramBotApi.Services;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BotDbContext>(options =>
    options.UseSqlite("Data Source=bot.db"));

builder.Services.AddScoped<UserService>();

builder.Services.AddSingleton<ITelegramBotClient>(provider =>
{
    //we check token cuz maybe user forget to fill it in appsettings.json
    var botToken = "8077774850:AAEmvaxHSXkHexQ6g7oa6p8plRu3oNqsAq8";
    return new TelegramBotClient(botToken);
});



var app = builder.Build();


app.MapGet("/setwebhook", async (ITelegramBotClient bot) =>
{
    string webhookUrl = "https://041548d6e09c.ngrok-free.app/bot";

    await bot.SetWebhook(
       url: webhookUrl,
       allowedUpdates:
       [
          UpdateType.Message,
          UpdateType.CallbackQuery
       ]
   // می‌تونی اینجا بقیه آپشن‌ها مثل max_connections و ... هم اضافه کنی
   );
    return Results.Ok($"Webhook set to {webhookUrl}");

});



app.MapPost("/bot", (Update update, BotDbContext db, ITelegramBotClient bot) => HandleUpdate(update, db, bot));



async Task<IResult> HandleUpdate(Update update, BotDbContext db, ITelegramBotClient bot)
{
    int lastUpdateId = 0;
    long chatId;

    if (update.Id <= lastUpdateId)
    {
        app.Logger.LogWarning($"A duplicate update received");
        return Results.Ok();
    }
    else
    {
        lastUpdateId = update.Id;
        try
        {

            chatId = update.Message?.Chat?.Id ?? throw new Exception("ChatId is null");

            app.Logger.LogInformation($"an update has been receivedc  from {chatId}");


            if (update.Type == UpdateType.Message && update.Message.From != null)
            {
                var message = update.Message;
                int messageID = update.Message.MessageId;

                //CUZ we have to regester User for knowing which file is for which user!
                TelegramUser user = await UserService.RegisterUserAsync(db, message.From);


                //Message Type Handeling (maybe later i move this into a service)
                if (message.Text != null)
                {
                    var text = message.Text;
                    if (text == "/start")
                    {
                        await bot.SendMessage(chatId,
                        $"Hello{update.Message.From.FirstName}. \n Welcome to uplouder bot!",
                        replyParameters: messageID,
                        replyMarkup: Keyboards.MainMenu()
                        );
                        return Results.Ok();
                    }
                    if (text == "📁 آپلود فایل")
                    {
                        await bot.SendMessage(chatId,
                        "Waiting for your file...",
                        replyMarkup: Keyboards.Cancelling());
                        await UserService.ToggleWaitingState(user, db);

                        return Results.Ok();

                    }
                }
                else if (message.Photo != null && message.Photo.Length > 0)
                {
                    return Results.Ok();
                }
                else if (message.Video != null)
                {
                    Console.WriteLine("Received a video");
                    return Results.Ok();
                }
                else if (message.Document != null)
                {
                    Console.WriteLine("Received a document/file");
                    return Results.Ok();
                }
                else
                {
                    Console.WriteLine("Unknown message type");
                    return Results.Ok();
                }
            }


            //handling callback query

            if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery != null)
            {
                var callBackQuery = update.CallbackQuery.Data;

                if (callBackQuery == "/upload_to_channel")
                {
                    await bot.SendMessage(chatId, "callback received");
                }
            }

            return Results.Ok();
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex.Message);
            return Results.BadRequest();
            throw;
        }
    }

}












app.Run();
