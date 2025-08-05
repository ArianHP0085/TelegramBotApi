using Telegram.Bot.Types;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InlineQueryResults;
using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using TelegramBotApi.Data;
using TelegramBotApi.Services;
using System.Net;
using TelegramBotApi.Dispatcher;
using TelegramBotApi.interfaces;
using TelegramBotApi.CommandHandlers;
using TelegramBotApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BotDbContext>(options =>
    options.UseSqlite("Data Source=bot.db"));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UpdateDispatcher>();
builder.Services.AddScoped<UpdateHandler>();

//Commands ALSO
builder.Services.AddScoped<ICommandHandler, StartCommandHandler>();



builder.Services.AddSingleton<ITelegramBotClient>(provider =>
{
    //we check token cuz maybe user forget to fill it in appsettings.json
    var botToken = "8077774850:AAEmvaxHSXkHexQ6g7oa6p8plRu3oNqsAq8";
    return new TelegramBotClient(botToken);
});



var app = builder.Build();


app.MapGet("/setwebhook", async (ITelegramBotClient bot) =>
{
    string webhookUrl = "https://f998b7ba3bf2.ngrok-free.app/bot";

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



app.MapPost("/bot", async (Update update, UpdateHandler updateHandler) =>
{
    await updateHandler.HandleUpdateAsync(update);
});















app.Run();
