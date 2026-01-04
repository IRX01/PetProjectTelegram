using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.ReplyMarkups;


namespace PetTelegram
{
    enum UserState
    {
        None,               // пользователь только зашёл
        WaitingForPetType,  // ждём тип питомца
        WaitingForPetName,  // ждём имя питомца
        Playing             // питомец создан, играем
    }

    class Program
    {
        static ITelegramBotClient? bot;

        // Храним питомцев по chatId
        static Dictionary<long, PET> pets = new();
        static Dictionary<long, UserState> userStates = new();
        static Dictionary<long, string> tempPetTypes = new();


        static async Task Main()
        {
            bot = new TelegramBotClient("8573886580:AAHeEQZ4s0u8hYh9X70hAT7f6ZF5Jw_fJxo");

            using CancellationTokenSource cts = new();

            bot.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler: HandleErrorAsync
);

            
            Console.WriteLine($"Бот запущен");

            Console.ReadLine();
            cts.Cancel();
        }

        static async Task HandleUpdateAsync(
            ITelegramBotClient botClient,
            Update update,
            CancellationToken cancellationToken)
        {
            if (update.Type != UpdateType.Message)
                return;

            if (update.Message!.Type != MessageType.Text)
                return;

            long chatId = update.Message.Chat.Id;
            string text = update.Message.Text!.ToLower();

            if (text == "/start")
            {
                // Если питомец уже существует
                if (pets.ContainsKey(chatId))
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ У тебя уже есть питомец!\n"
                    );
                    return;
                }

                // Если питомца ещё нет — начинаем создание
                userStates[chatId] = UserState.WaitingForPetType;

                await botClient.SendMessage(
                    chatId,
                    "Привет! 🐾\nВыбери тип питомца:\nЛиса\nКошка\nСобака\nПингвин", replyMarkup: TypeKeyboard());

                return;
            }

            

            if (userStates.ContainsKey(chatId) &&
                userStates[chatId] == UserState.WaitingForPetType)
            {
                if (text != "🦊лиса" && text != "🐱кошка" && text != "🐶собака" && text != "🐧пингвин")
                {
                    await botClient.SendMessage(chatId, "Пожалуйста, выбери: Лиса, Кошка или Собака");
                    return;
                }

                tempPetTypes[chatId] = text;
                userStates[chatId] = UserState.WaitingForPetName;

                await botClient.SendMessage(chatId, "Отлично! Теперь введи имя питомца 🐶🐱🦊", replyMarkup: new ReplyKeyboardRemove());
                return;
            }

            if (userStates[chatId] == UserState.WaitingForPetName)
            {
                string petName = update.Message.Text!;
                string petType = tempPetTypes[chatId];

                PET pet = new PET();
                pet.Сharacteristics(petType, petName); 

                pets[chatId] = pet;
                userStates[chatId] = UserState.Playing;

                await botClient.SendMessage(
                    chatId,
                    $"🐾 Питомец создан!\n" +
                    $"Тип: {petType}\n" +
                    $"Имя: {petName}\n",
                    replyMarkup: GetMainKeyboard()
                );

                return;
            }
            PET animal = pets[chatId];

            // обновляем состояние каждый апдейт
            animal.PetUpdate();
            animal.MinMaxValues();
            animal.Sleep();

            

                switch (text)
                {
                    case "🍖 покормить":
                        if (animal.caneat)
                        {
                            animal.Eat();
                            await botClient.SendMessage(chatId, "🍖 Питомец поел", replyMarkup: GetMainKeyboard());
                        }
                        else
                        {
                            await botClient.SendMessage(chatId, "❌ Питомец сейчас не голоден", replyMarkup: GetMainKeyboard());
                        }

                        await botClient.SendMessage(chatId, GetStatus(animal));
                        break;


                    case "🎾 поиграть":
                        animal.Play(); //метод изменения характеристик
                        await botClient.SendMessage(chatId, "🎾 Вы поиграли", replyMarkup: GetMainKeyboard()); //отправка сообщения пользователю
                        await botClient.SendMessage(chatId,GetStatus(animal)); //отправка статуса питомца
                        break;

                    case "🤍 погладить":
                        
                        animal.Massage(); //метод изменения характеристик
                        await botClient.SendMessage(chatId, "🤍 Питомцу приятно", replyMarkup: GetMainKeyboard()); //отправка сообщения пользователю
                        await botClient.SendMessage(chatId,GetStatus(animal)); //отправка статуса питомца
                        break;
                    
                    case "💤 спать":
                        animal.GoToSleep(); //метод для присвоения isSleep= true
                        animal.Sleep(); //метод изменения характеристик
                        await botClient.SendMessage(chatId, "💤 Питомец уснул", replyMarkup: GetMainKeyboard()); //отправка сообщения пользователю

                        while(!animal.Awaiking) //цикл сна питомца(отправка статуса раз в 3 секунды)
                        {
                            animal.Sleep();
                            await Task.Delay(3000);
                            await botClient.SendMessage(chatId,GetStatus(animal));
                        }
                        if(animal.Awaiking)
                         await botClient.SendMessage(chatId,"🌞Питомец проснулся", replyMarkup: GetMainKeyboard()); //отправка сообщения пользователю
                        break;

                    case "📋 статус":
                    await botClient.SendMessage(chatId,GetStatus(animal));
                    break;
                    default: //обработка неверных команд
                        await botClient.SendMessage(
                            chatId,
                            "Неверная команда!", replyMarkup: GetMainKeyboard()
                        );
                        break;
                    
                }
            
            
            if (userStates.ContainsKey(chatId) && //обработка неверных комманд до создания питомца
                userStates[chatId] != UserState.Playing)
            {
                await botClient.SendMessage(chatId, "⏳ Сначала закончим создание питомца", replyMarkup: GetMainKeyboard());
            }
        }

        static Task HandleErrorAsync(
            ITelegramBotClient botClient,
            Exception exception,
            CancellationToken cancellationToken)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
            return Task.CompletedTask;
        }

        static string GetStatus(PET pet)
        {
            return
                $"🐶 Состояние питомца:\n" +
                $"Голод: {pet.hungerValue}\n" +
                $"Энергия: {pet.energyValue}\n" +
                $"Счастье: {pet.happinesValue}\n" +
                $"Спит: {(pet.issleep ? "да" : "нет")}";
        }

        static ReplyKeyboardMarkup GetMainKeyboard()
        {
            return new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "🍖 Покормить", "🎾 Поиграть" },
                new KeyboardButton[] { "🤍 Погладить", "💤 Спать", "📋 Статус" }
            })
            {
                ResizeKeyboard = true
            };
        }

        static ReplyKeyboardMarkup TypeKeyboard()
        {
            return new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "🐶Собака", "🐱Кошка" },
                new KeyboardButton[] { "🦊Лиса", "🐧Пингвин" }
            })
            {
                ResizeKeyboard = true
            };
        }
    }
}