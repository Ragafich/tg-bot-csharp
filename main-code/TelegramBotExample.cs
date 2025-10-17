using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InlineQueryResults;
using Telegram.Bot.Types.ReplyMarkups;

namespace TelegramBotExample
{
    public class AdvancedTelegramBot
    {
        private readonly TelegramBotClient _botClient;
        private readonly CancellationTokenSource _cancellationTokenSource;

        public AdvancedTelegramBot(string botToken)
        {
            _botClient = new TelegramBotClient(botToken);
            _cancellationTokenSource = new CancellationTokenSource();
        }

        public async Task StartBotAsync()
        {
            // Настройка опций получения обновлений
            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>(),
                //DropPendingUpdates = true
            };

            // Запуск получения обновлений
            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                pollingErrorHandler: HandlePollingErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: _cancellationTokenSource.Token
            );

            var me = await _botClient.GetMeAsync();
            Console.WriteLine($"Бот @{me.Username} запущен!");
            Console.WriteLine("Нажмите любую клавишу для остановки...");
            Console.ReadKey();

            _cancellationTokenSource.Cancel();
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            var handler = update.Type switch
            {
                UpdateType.Message => OnMessageReceived(botClient, update.Message!),
                UpdateType.CallbackQuery => OnCallbackQueryReceived(botClient, update.CallbackQuery!),
                UpdateType.InlineQuery => OnInlineQueryReceived(botClient, update.InlineQuery!),
                UpdateType.ChosenInlineResult => OnChosenInlineResultReceived(botClient, update.ChosenInlineResult!),
                UpdateType.EditedMessage => OnEditedMessageReceived(botClient, update.EditedMessage!),
                UpdateType.MyChatMember => OnMyChatMemberUpdated(botClient, update.MyChatMember!),
                UpdateType.ChatMember => OnChatMemberUpdated(botClient, update.ChatMember!),
                _ => UnknownUpdateHandler(botClient, update)
            };

            try
            {
                await handler;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки обновления: {ex.Message}");
            }
        }

        private async Task OnMessageReceived(ITelegramBotClient botClient, Message message)
        {
            if (message.Text is not { } messageText)
                return;

            var chatId = message.Chat.Id;
            Console.WriteLine($"Получено сообщение от {message.From?.FirstName}: {messageText}");

            // Обработка команд
            switch (messageText.Split(' ')[0])
            {
                case "/start":
                    await SendWelcomeMessage(botClient, chatId);
                    break;
                case "/help":
                    await SendHelpMessage(botClient, chatId);
                    break;
                case "/keyboard":
                    await SendCustomKeyboard(botClient, chatId);
                    break;
                case "/inline":
                    await SendInlineKeyboard(botClient, chatId);
                    break;
                case "/photo":
                    await SendPhoto(botClient, chatId);
                    break;
                case "/document":
                    await SendDocument(botClient, chatId);
                    break;
                case "/location":
                    await SendLocation(botClient, chatId);
                    break;
                case "/contact":
                    await SendContact(botClient, chatId);
                    break;
                case "/poll":
                    await SendPoll(botClient, chatId);
                    break;
                case "/dice":
                    await SendDice(botClient, chatId);
                    break;
                case "/sticker":
                    await SendSticker(botClient, chatId);
                    break;
                case "/chatid":
                    await SendChatId(botClient, chatId);
                    break;
                case "/userinfo":
                    await SendUserInfo(botClient, message);
                    break;
                default:
                    await EchoMessage(botClient, chatId, message);
                    break;
            }
        }

        private async Task SendWelcomeMessage(ITelegramBotClient botClient, long chatId)
        {
            var welcomeText = "👋 Добро пожаловать в многофункционального Telegram бота!\n\n" +
                             "Доступные команды:\n" +
                             "/start - Начальное сообщение\n" +
                             "/help - Помощь\n" +
                             "/keyboard - Показать клавиатуру\n" +
                             "/inline - Inline кнопки\n" +
                             "/photo - Отправить фото\n" +
                             "/document - Отправить документ\n" +
                             "/location - Отправить локацию\n" +
                             "/contact - Отправить контакт\n" +
                             "/poll - Создать опрос\n" +
                             "/dice - Бросить кубик\n" +
                             "/sticker - Отправить стикер\n" +
                             "/chatid - Показать ID чата\n" +
                             "/userinfo - Информация о пользователе";

            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: welcomeText,
                parseMode: ParseMode.Markdown);
        }

        private async Task SendHelpMessage(ITelegramBotClient botClient, long chatId)
        {
            var helpText = "ℹ️ *Помощь по боту*\n\n" +
                          "Это демонстрационный бот, показывающий основные функции Telegram Bot API:\n\n" +
                          "• Отправка текстовых сообщений\n" +
                          "• Работа с клавиатурами\n" +
                          "• Inline кнопки и меню\n" +
                          "• Отправка медиа (фото, документы)\n" +
                          "• Геолокация и контакты\n" +
                          "• Опросы и голосования\n" +
                          "• Игры (кубик, дартс)\n" +
                          "• Стикеры\n" +
                          "• Получение информации о чате и пользователе";

            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: helpText,
                parseMode: ParseMode.Markdown);
        }

        private async Task SendCustomKeyboard(ITelegramBotClient botClient, long chatId)
        {
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "📷 Фото", "📄 Документ" },
                new KeyboardButton[] { "📍 Локация", "📞 Контакт" },
                new KeyboardButton[] { "🎲 Кубик", "📊 Опрос" }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите действие:",
                replyMarkup: keyboard);
        }

        private async Task SendInlineKeyboard(ITelegramBotClient botClient, long chatId)
        {
            var inlineKeyboard = new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("✅ Подтвердить", "confirm"),
                    InlineKeyboardButton.WithCallbackData("❌ Отменить", "cancel")
                },
                new[]
                {
                    InlineKeyboardButton.WithUrl("🌐 Сайт", "https://example.com"),
                    InlineKeyboardButton.WithSwitchInlineQuery("🔍 Поделиться", "search")
                }
            });

            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Inline клавиатура с разными типами кнопок:",
                replyMarkup: inlineKeyboard);
        }

        private async Task SendPhoto(ITelegramBotClient botClient, long chatId)
        {
            // Можно использовать URL или отправлять файл
            await botClient.SendPhotoAsync(
                chatId: chatId,
                photo: InputFile.FromUri("https://picsum.photos/400/300"),
                caption: "📸 Пример отправки фото",
                parseMode: ParseMode.Markdown);
        }

        private async Task SendDocument(ITelegramBotClient botClient, long chatId)
        {
            // Создаем простой текстовый документ
            var documentContent = "Это тестовый документ, созданный ботом.\n\n" +
                                 $"Время создания: {DateTime.Now}";

            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(documentContent));
            var inputFile = InputFile.FromStream(stream, "test_document.txt");

            await botClient.SendDocumentAsync(
                chatId: chatId,
                document: inputFile,
                caption: "📄 Тестовый документ");
        }

        private async Task SendLocation(ITelegramBotClient botClient, long chatId)
        {
            // Координаты Красной площади в Москве
            await botClient.SendLocationAsync(
                chatId: chatId,
                latitude: 55.7539,
                longitude: 37.6208,
                livePeriod: 3600); // Обновление локации каждый час
        }

        private async Task SendContact(ITelegramBotClient botClient, long chatId)
        {
            await botClient.SendContactAsync(
                chatId: chatId,
                phoneNumber: "+1234567890",
                firstName: "Example",
                lastName: "Contact");
        }

        private async Task SendPoll(ITelegramBotClient botClient, long chatId)
        {
            var options = new string[] { "Вариант 1", "Вариант 2", "Вариант 3", "Вариант 4" };

            await botClient.SendPollAsync(
                chatId: chatId,
                question: "Какой ваш любимый язык программирования?",
                options: options,
                isAnonymous: false,
                type: PollType.Regular,
                allowsMultipleAnswers: true);
        }

        private async Task SendDice(ITelegramBotClient botClient, long chatId)
        {
            await botClient.SendDiceAsync(
                chatId: chatId,
                emoji: Emoji.Dice);
        }

        private async Task SendSticker(ITelegramBotClient botClient, long chatId)
        {
            // Используем ID популярного стикера
            await botClient.SendStickerAsync(
                chatId: chatId,
                sticker: InputFile.FromString("CAACAgIAAxkBAAEL..."));
        }

        private async Task SendChatId(ITelegramBotClient botClient, long chatId)
        {
            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: $"🆔 ID этого чата: `{chatId}`",
                parseMode: ParseMode.Markdown);
        }

        private async Task SendUserInfo(ITelegramBotClient botClient, Message message)
        {
            var user = message.From;
            var chat = message.Chat;

            var userInfo = $"👤 *Информация о пользователе:*\n\n" +
                          $"ID: `{user.Id}`\n" +
                          $"Имя: {user.FirstName}\n" +
                          $"Фамилия: {user.LastName ?? "Не указана"}\n" +
                          $"Username: @{user.Username ?? "Не указан"}\n" +
                          $"Язык: {user.LanguageCode ?? "Не указан"}\n\n" +
                          $"💬 *Информация о чате:*\n" +
                          $"Тип: {chat.Type}\n" +
                          $"Название: {chat.Title ?? "Личная переписка"}";

            await botClient.SendTextMessageAsync(
                chatId: chat.Id,
                text: userInfo,
                parseMode: ParseMode.Markdown);
        }

        private async Task EchoMessage(ITelegramBotClient botClient, long chatId, Message message)
        {
            if (message.Text != null)
            {
                // Простой эхо с обработкой текста
                var response = $"Вы сказали: {message.Text}\n\n" +
                              $"Длина сообщения: {message.Text.Length} символов";

                await botClient.SendTextMessageAsync(
                    chatId: chatId,
                    text: response);
            }
        }

        private async Task OnCallbackQueryReceived(ITelegramBotClient botClient, CallbackQuery callbackQuery)
        {
            await botClient.AnswerCallbackQueryAsync(
                callbackQueryId: callbackQuery.Id,
                text: $"Вы выбрали: {callbackQuery.Data}");

            if (callbackQuery.Message != null)
            {
                await botClient.EditMessageTextAsync(
                    chatId: callbackQuery.Message.Chat.Id,
                    messageId: callbackQuery.Message.MessageId,
                    text: $"✅ Выбрана опция: {callbackQuery.Data}",
                    replyMarkup: null);
            }
        }

        private async Task OnInlineQueryReceived(ITelegramBotClient botClient, InlineQuery inlineQuery)
        {
            var results = new List<InlineQueryResult>();

            // Простой пример inline результатов
            results.Add(new InlineQueryResultArticle(
                id: "1",
                title: "Приветствие",
                inputMessageContent: new InputTextMessageContent("Привет от бота! 👋")
            ));

            results.Add(new InlineQueryResultArticle(
                id: "2",
                title: "Текущее время",
                inputMessageContent: new InputTextMessageContent($"Текущее время: {DateTime.Now:HH:mm:ss}")
            ));

            await botClient.AnswerInlineQueryAsync(
                inlineQueryId: inlineQuery.Id,
                results: results,
                cacheTime: 0);
        }

        private async Task OnChosenInlineResultReceived(ITelegramBotClient botClient, ChosenInlineResult chosenInlineResult)
        {
            Console.WriteLine($"Пользователь выбрал inline результат: {chosenInlineResult.ResultId}");
        }

        private async Task OnEditedMessageReceived(ITelegramBotClient botClient, Message editedMessage)
        {
            if (editedMessage.Text != null)
            {
                await botClient.SendTextMessageAsync(
                    chatId: editedMessage.Chat.Id,
                    text: $"✏️ Вы отредактировали сообщение на: {editedMessage.Text}");
            }
        }

        private async Task OnMyChatMemberUpdated(ITelegramBotClient botClient, ChatMemberUpdated chatMemberUpdated)
        {
            var status = chatMemberUpdated.NewChatMember.Status;
            var chat = chatMemberUpdated.Chat;

            if (status == ChatMemberStatus.Kicked)
            {
                Console.WriteLine($"Бот был заблокирован в чате: {chat.Title ?? "Личный чат"}");
            }
            else if (status == ChatMemberStatus.Member)
            {
                Console.WriteLine($"Бот был добавлен в чат: {chat.Title ?? "Личный чат"}");
            }
        }

        private async Task OnChatMemberUpdated(ITelegramBotClient botClient, ChatMemberUpdated chatMemberUpdated)
        {
            // Обработка изменений статуса участников чата
            Console.WriteLine($"Изменен статус участника в чате: {chatMemberUpdated.Chat.Title}");
        }

        private async Task UnknownUpdateHandler(ITelegramBotClient botClient, Update update)
        {
            Console.WriteLine($"Получен неизвестный тип обновления: {update.Type}");
        }

        private Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            var errorMessage = exception switch
            {
                ApiRequestException apiRequestException
                    => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
                _ => exception.ToString()
            };

            Console.WriteLine(errorMessage);
            return Task.CompletedTask;
        }
    }
}