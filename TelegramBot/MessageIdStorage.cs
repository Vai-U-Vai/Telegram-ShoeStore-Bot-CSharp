using Shoes_Telegram_bot_WpfApp.Help;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.User;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot
{
    public static class MessageIdStorage
    {
        private static readonly Dictionary<string, UpdatedMessage> _store = new Dictionary<string, UpdatedMessage>();
        public static  Dictionary<string, UpdatedMessage> Cart { get; set; } = new Dictionary<string, UpdatedMessage>();
        public static int SearchMenuIItemId { get; set; } = -1;
        public static int MainSearchMenuId { get; set; } = -1;
        public static int AllFindedMessagesButtonId { get; set; } = -1;
        public static int InfoMessageId { get; set; } = -1;
        public static int CommandMessageId { get; set; } = -1;
        public static int ErrorMessageId { get; set; } = -1;
        public static int StoreCount { get => _store.Count; }
        public static bool IsKeepAllChecked { get; set; } = false;
        public static bool IsSaveToCartAllChecked { get; set; } = false;
        public static bool IsSaveToCartMenuSent { get; set; } = false;
        public static UpdatedMessage GetIds(string key)
        {
            if (_store.ContainsKey(key))
            {
                return _store[key];
            }
            return new UpdatedMessage();
        }
        public static bool SetCartItem(string key,CartItem item)
        {
            if (_store.ContainsKey(key))
            {
            _store[key].CartItem = item;
                return true;
            }
            return false;
        }
        public static bool DeleteItemFromCart(string key)
        {
            if (Cart.ContainsKey(key))
            {
                Cart.Remove(key);
                return true;
            }
            return false;
        }
        public static async Task DeleteCartItemMessageByKeyAsync(ITelegramBotClient botClient, long chatId, string key)
        {
            if (Cart.ContainsKey(key))
            {
                try
                {
                    await botClient.DeleteMessageAsync(chatId, Cart[key].PhotoId );
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }
                try
                {
                    await botClient.DeleteMessageAsync(chatId, Cart[key].ButtonsId);
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }
            }
        }
        public static async Task DeleteCartMessageAsync(ITelegramBotClient botClient, long chatId)
        {
            foreach(var item in Cart)
            {
                await DeleteCartItemMessageByKeyAsync(botClient, chatId, item.Key);
            }
        }
        public static bool AddPhotoPath(string key, string photoPath)
        {
            if (_store.ContainsKey(key))
            {
                if (_store[key].CartItem == null)
                {
                    _store[key].CartItem = new CartItem();
                }
                _store[key].CartItem!.PhotoPath = photoPath;
                return true;
            }
            return false;
        }
            public static bool AddDiscription(string key, string discription)
        {
            if (_store.ContainsKey(key))
            {
                if(_store[key].CartItem == null)
                {
                    _store[key].CartItem = new CartItem();
                }                
                _store[key].CartItem!.Discription = discription;
                return true;
            }
            return false;
        }
        public static bool AddId(string key, int value, IdTypes idType)
        {
            if (!_store.ContainsKey(key))
            {
                _store[key] = new UpdatedMessage();
            }
            if (idType == IdTypes.PhotoId)
            {
                _store[key].PhotoId = value;
            }
            if (idType == IdTypes.DiscriptionId)
            {
                _store[key].DiscriptionId = value;
            }
            if (idType == IdTypes.ButtonsId)
            {
                _store[key].ButtonsId = value;
            }
            return true;
        }

        public static bool RemoveIdsByKey(string key)
        {
            if (_store.ContainsKey(key))
            {
                _store.Remove(key);
                return true;
            }
            return false;
        }

        public static bool RemoveId(string key)
        {
            if (_store.ContainsKey(key))
            {
                return _store.Remove(key);
            }
            return false;
        }

        public static void ClearAll()
        {
            _store.Clear();
        }

        public static async Task DeleteMessagesByKeyAsync(ITelegramBotClient botClient, long chatId, string key)
        {
            if (_store.ContainsKey(key))
            {
                try
                {
                    await botClient.DeleteMessageAsync(chatId, _store[key].PhotoId!);
                    await botClient.DeleteMessageAsync(chatId, (int)_store[key].DiscriptionId!);
                    await botClient.DeleteMessageAsync(chatId, _store[key].ButtonsId!);
                }
                catch (Exception ex)
                {
                    // Логируем ошибку в файл
                    await MyLogger.LogErrorAsync(ex);
                }
                _store.Remove(key);
            }
        }

        public static async Task DeleteAllMessagesAsync(ITelegramBotClient botClient, long chatId)
        {
            foreach (var pair in _store.ToList())
            {
                if (pair.Value.IsKeeped)
                {
                    continue;
                }
                try
                {
                    if (pair.Value.PhotoId != -1)
                    {
                        try
                        {
                            await botClient.DeleteMessageAsync(chatId, pair.Value.PhotoId!);
                        }
                        catch (Telegram.Bot.Exceptions.ApiRequestException ex)
                        {
                            if (ex.Message.Contains("message to delete not found"))
                            {
                                // Сообщение уже удалено, можно игнорировать
                                await MyLogger.LogInfoAsync($"Message with PhotoId {pair.Value.PhotoId} уже удалено.");
                            }
                            else
                            {
                                throw; // пробрасываем другие исключения
                            }
                        }
                    }

                    if (pair.Value.DiscriptionId != null)
                    {
                        try
                        {
                            await botClient.DeleteMessageAsync(chatId, (int)pair.Value.DiscriptionId!);
                        }
                        catch (Telegram.Bot.Exceptions.ApiRequestException ex)
                        {
                            if (ex.Message.Contains("message to delete not found"))
                            {
                                await MyLogger.LogInfoAsync($"Message with DiscriptionId {pair.Value.DiscriptionId} уже удалено.");
                            }
                            else
                            {
                                throw;
                            }
                        }
                    }

                    if (pair.Value.ButtonsId != -1)
                    {
                        try
                        {
                            await botClient.DeleteMessageAsync(chatId, (int)pair.Value.ButtonsId!);
                        }
                        catch (Telegram.Bot.Exceptions.ApiRequestException ex)
                        {
                            if (ex.Message.Contains("message to delete not found"))
                            {
                                await MyLogger.LogInfoAsync($"Message with ButtonsId {pair.Value.ButtonsId} уже удалено.");
                            }
                            else
                            {
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }

                _store.Remove(pair.Key);
            }
        }
        public static int KeepAllFindedMessages()
        {
            int count = 0;
            foreach (var pair in _store)
            {
                if (pair.Value.IsKeeped)
                {
                    pair.Value.IsKeeped = false;
                }
                else
                {
                    pair.Value.IsKeeped = true;
                    count++;
                }
            }
            return count;
        }
        public static IEnumerable<KeyValuePair<string, UpdatedMessage>> GetAllItems()
        {
            return _store;
        }

    }
}
