using LikhodedDynamics.Sber.GigaChatSDK;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using GigaChatSDK;
using LikhodedDynamics.Sber.GigaChatSDK.Models;
using Telegram.Bot.Requests.Abstractions;
// replace YOUR_BOT_TOKEN below, or set your TOKEN in Project Properties > Debug > Launch profiles UI > Environment variables
StreamReader keyReader = new StreamReader("API_Key.txt");
string telegramKey = keyReader.ReadLine();
string gigaChatKey = keyReader.ReadLine();
GigaChat Chat = new GigaChat(gigaChatKey, false, true, false);
using var cts = new CancellationTokenSource();
var bot = new TelegramBotClient(telegramKey, cancellationToken: cts.Token);
long ChatId = 0;
var me = await bot.GetMe();
await bot.DeleteWebhook();          // you may comment this line if you find it unnecessary
await bot.DropPendingUpdates();     // you may comment this line if you find it unnecessary
bool IsActivated = false;
bot.OnError += OnError;
bot.OnMessage += OnMessage;
bot.OnUpdate += OnUpdate;
Console.WriteLine($"@{me.Username} is running... Press Escape to terminate");
while (Console.ReadKey(true).Key != ConsoleKey.Escape) {; }
cts.Cancel(); // stop the bot
async Task OnError(Exception exception, HandleErrorSource source)
{
    Console.WriteLine(exception);
    await Task.Delay(2000, cts.Token);
}

async Task OnMessage(Message msg, UpdateType type)
{
    
    if (msg.Text is not { } text)
        Console.WriteLine($"Received a message of type {msg.Type}");
    else if (text.StartsWith('/'))
    {
        var space = text.IndexOf(' ');
        if (space < 0) space = text.Length;
        var command = text[..space].ToLower();
        if (command.LastIndexOf('@') is > 0 and int at) // it's a targeted command
            if (command[(at + 1)..].Equals(me.Username, StringComparison.OrdinalIgnoreCase))
                command = command[..at];
            else
                return; // command was not targeted at me
        await OnCommand(command, text[space..].TrimStart(), msg);
    }
    else
        await OnTextMessage(msg);
}

async Task OnTextMessage(Message msg) // received a text message that is not a command
{
    Console.WriteLine($"Received text '{msg.Text}' in {msg.Chat}");
    string request = msg.Text;
    if (!IsActivated)
        await OnCommand("/start", "", msg); // for now we redirect to command /start
    if (request != "/start")
    {
        string answer = await Talk(request);
        await bot.SendMessage(msg.Chat, answer);
    }
}
async Task OnCommand(string command, string args, Message msg)
{
    //Console.WriteLine($"Received command: {command} {args}");
    switch (command)
    {
        case "/start":
        break;
    }
}
async Task OnUpdate(Update update)
{
    switch (update)
    {
        //case { CallbackQuery: { } callbackQuery }: await OnCallbackQuery(callbackQuery); break;
        case { PollAnswer: { } pollAnswer }: await OnPollAnswer(pollAnswer); break;
        default: Console.WriteLine($"Received unhandled update {update.Type}"); break;
    };
}
async Task OnCallbackQuery(CallbackQuery callbackQuery)
{
    //await bot.AnswerCallbackQuery(callbackQuery.Id, $"You selected {callbackQuery.Data}");
    await bot.SendMessage(callbackQuery.Message!.Chat, $"Received callback from inline button {callbackQuery.Data}");
}
async  Task<string> Talk(string request)
{
    LikhodedDynamics.Sber.GigaChatSDK.Models.Token token = await Chat.CreateTokenAsync();
    Response response = await Chat.CompletionsAsync(request);
    string messageTextResponse = response.choices.LastOrDefault().message.content;
    return messageTextResponse;
}
async Task OnPollAnswer(PollAnswer pollAnswer)
{

    /*
    if (pollAnswer.User != null)
        await bot.SendMessage(pollAnswer.User.Id, $"You voted for option(s) id [{string.Join(',', pollAnswer.OptionIds)}]");
    */

}
