using System.Windows;
using Telegram.Bot;
using Telegram.Bot.Types.InputFiles;

using Telegram.Bot.Types;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using Shoes_Telegram_bot_WpfApp.Structure.Factory;
using System.IO;
using Shoes_Telegram_bot_WpfApp.Comands;
using Shoes_Telegram_bot_WpfApp.TelegramBot;
using static System.Net.Mime.MediaTypeNames;
using Shoes_Telegram_bot_WpfApp.Help;
using Microsoft.Extensions.DependencyInjection;
using System;
using Microsoft.EntityFrameworkCore;
using Shoes_Telegram_bot_WpfApp.Connect;
using System.Configuration;
using Serilog;
using Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands;
namespace Shoes_Telegram_bot_WpfApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CommandInvoker _commandInvoker;
        private readonly ITelegramBotClient _client;
        public delegate Task SendMessageDelegate(Message message, string text, string? imagePath = null);
        private readonly ButtonFactory _buttonFactory;
        private readonly ButtonService _buttonService;
        private ValidValuesStorage _validValues;
        private readonly IServiceProvider _serviceProvider;


        public MainWindow()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();

            _client = _serviceProvider.GetRequiredService<ITelegramBotClient>();
            _buttonService = _serviceProvider.GetRequiredService<ButtonService>();
            _validValues = _serviceProvider.GetRequiredService<ValidValuesStorage>();
            _buttonFactory = _serviceProvider.GetRequiredService<ButtonFactory>();
            _commandInvoker = _serviceProvider.GetRequiredService<CommandInvoker>();
            InitializeComponent();
            _client.StartReceiving(TelegramUpdate, Error);
        }
        private void ConfigureServices(IServiceCollection services)
        {
            // Настройка подключения к базе данных
            services.AddDbContext<ApDbContext>(options =>
            {
                var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                options.UseSqlServer(connectionString)
                       .LogTo(message => Log.Information(message), Microsoft.Extensions.Logging.LogLevel.Information);
            });

            // Настройка зависимостей
            services.AddSingleton<ITelegramBotClient>(sp =>
                new TelegramBotClient("6950027987:AAHPDO48zINMLSw8ht4a3W91GjtO2t7HDH8"));
            services.AddSingleton<IRepository<Shoes>, SqlRepository<Shoes>>();
            services.AddSingleton<ValidValuesStorage>();
            services.AddSingleton<IProductService<Shoes>, ProductService<Shoes>>();
            services.AddSingleton<ButtonFactory>();
            services.AddSingleton<ButtonService>();

            // Регистрация команд
            services.AddTransient<StartCommand>();
            services.AddTransient<GetAllShoesCommand>();
            services.AddTransient<GetFotoCommand>();
            services.AddTransient<SearchCommand>();

            //Регистрация ICallbackCommand
            services.AddTransient<FirmCallbackCommand>();
            services.AddTransient<GenderCallbackCommand>();
            services.AddTransient<MenuCallbackCommand>();
            services.AddTransient<NameCallbackCommand>();
            services.AddTransient<NextCallbackCommand>();
            services.AddTransient<SearchCallbackCommand>();
            services.AddTransient<SeasonCallbackCommand>();
            services.AddTransient<SizeCallbackCommand>();
            services.AddSingleton<KeepCallbackCommand>();
            services.AddSingleton<KeepAllFindedMessagesCallbackCommand>();
            services.AddTransient<RemoveFindedMessageCallbackCommand>();
            services.AddTransient<RemoveAllFindedMessagesCallbackCommand>();
            services.AddTransient<ResetParameters>();
            services.AddTransient<ShowParametrs>();
            services.AddTransient<SaveToCartCallbackCommand>();
            services.AddTransient<RemoveCartMessageCallbackCommand>();
            //   services.AddSingleton<CommandInvoker>();

            services.AddTransient<UpdatedMessage>();

            //   Регистрация CommandInvoker с настройкой команд
            services.AddSingleton<CommandInvoker>(sp =>
            {
                var sendMessage = sp.GetRequiredService<Func<Message, string, Stream, string?, Task>>();
                var shoesService = sp.GetRequiredService<IProductService<Shoes>>();
                var botClient = sp.GetRequiredService<ITelegramBotClient>();
                //var buttonFactory = sp.GetRequiredService<ButtonFactory>();
                var commands = new Dictionary<string, ICommand>
                {
                    { "/start", sp.GetRequiredService<StartCommand>() },
                    { "/getall", sp.GetRequiredService<GetAllShoesCommand>() },
                    { "/foto", sp.GetRequiredService<GetFotoCommand>() },
                    { "/search", sp.GetRequiredService<SearchCommand>() }
                };

                return new CommandInvoker(shoesService, sendMessage, commands, _buttonFactory, botClient);
            });

            // Регистрация метода отправки сообщений
            services.AddTransient<Func<Message, string, Stream, string?, Task>>(sp =>
            {
                var client = sp.GetRequiredService<ITelegramBotClient>();
                return async (message, text, photoStream, photoUrl) =>
                {
                    if (photoStream != null)
                    {
                        await client.SendPhotoAsync(message.Chat.Id, new InputOnlineFile(photoStream), text);
                    }
                    else if (!string.IsNullOrEmpty(photoUrl))
                    {
                        await client.SendPhotoAsync(message.Chat.Id, photoUrl, text);
                    }
                    else
                    {
                        await client.SendTextMessageAsync(message.Chat.Id, text);
                    }
                };
            });
        }

        // Создание функции для отправки сообщений
        //async Task SendMessegeAsync(Message message, string text, Stream? photoStream = null, string? photoUrl = null)
        //{
        //    // Если photoStream не null, отправляем фото из потока
        //    if (photoStream != null)
        //    {
        //        await _client.SendPhotoAsync(chatId: message.Chat.Id, photo: new InputOnlineFile(photoStream), caption: text);
        //    }
        //    // Если photoUrl не пустой, отправляем фото по URL
        //    else if (!string.IsNullOrEmpty(photoUrl))
        //    {
        //        await _client.SendPhotoAsync(chatId: message.Chat.Id, photo: photoUrl, caption: text);
        //    }
        //    // Если и photoStream, и photoUrl не предоставлены, отправляем текстовое сообщение
        //    else
        //    {
        //        await _client.SendTextMessageAsync(chatId: message.Chat.Id, text: text);
        //    }

        //}


        async Task TelegramUpdate(ITelegramBotClient client, Update update, CancellationToken token)
        {
            try
            {
                var message = update.Message;
                var callbackQuery = update.CallbackQuery;
                if (message != null && message.Text != null)
                {
                    // Сначала обрабатываем команды меню
                    await _buttonService.HandleMainMenuAsync(client, message);

                    // Если команда не распознана как меню, обрабатываем команды Invoker
                    string commandName = message.Text.ToLower();
                    await _commandInvoker.ExecuteCommandAsync(commandName, message);
                }

                if (callbackQuery != null)
                {
                    // Обработка инлайн-кнопок
                    await _client.AnswerCallbackQueryAsync(callbackQuery.Id, $"Выбрано: {callbackQuery.Data}");
                    await _buttonService.HandleCallbackQueryAsync(client, callbackQuery);

                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
                // Отправка сообщения пользователю о возникшей ошибке
                Message message;
                string errorMessage = "Извините, произошла ошибка. Попробуйте еще раз.";
                if (update.Message != null)
                {
                    try
                    {
                        if (MessageIdStorage.ErrorMessageId == -1)
                        {
                            message = await client.SendTextMessageAsync(chatId: update.Message.Chat.Id, text: errorMessage);
                            MessageIdStorage.ErrorMessageId = message.MessageId;
                        }
                        else
                        {
                            await client.DeleteMessageAsync(
                                chatId: update.Message.Chat.Id,
                                messageId: MessageIdStorage.ErrorMessageId
                                );
                            message = await client.SendTextMessageAsync(chatId: update.Message.Chat.Id, text: errorMessage);
                            MessageIdStorage.ErrorMessageId = message.MessageId;
                        }
                    }
                    catch (Exception exep)
                    {
                        await MyLogger.LogErrorAsync(exep);
                    }
                }
                else if (update.CallbackQuery != null)
                {
                    if (MessageIdStorage.ErrorMessageId == -1)
                    {
                        message = await client.SendTextMessageAsync(chatId: update.CallbackQuery.Message!.Chat.Id, text: errorMessage);
                        MessageIdStorage.ErrorMessageId = message.MessageId;
                    }
                    else
                    {
                        await Change.WhithDelete(
                            client,
                            update.Message!.Chat.Id,
                            MessageIdStorage.ErrorMessageId,
                            errorMessage,
                            id =>
                            {
                                MessageIdStorage.ErrorMessageId = id;
                            });
                    }
                }
            }
        }
        private Task Error(ITelegramBotClient client, Exception exception, CancellationToken token)
        {
            MessageBox.Show(exception.ToString());
            return Task.CompletedTask;
        }
    }
}