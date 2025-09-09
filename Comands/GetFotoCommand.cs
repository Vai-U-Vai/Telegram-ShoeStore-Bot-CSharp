using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using File = System.IO.File;

namespace Shoes_Telegram_bot_WpfApp.Comands
{
    internal class GetFotoCommand : ICommand
    {        
        private readonly Func<Message, string, Stream?, string?, Task> _sendMessage;

        public GetFotoCommand(Func<Message, string, Stream?, string?, Task> sendMessage)
        {            
            _sendMessage = sendMessage;
        }

        public async Task ExecuteAsync(Message message)
        {
            string picturesFolderPath = "D:\\Программы\\VS_Projects\\NET\\Shoes_Telegram_bot_WpfApp\\Shoes_Pictures";
            string imagePath = Path.Combine(picturesFolderPath, "12345.jpg");//"D:\\Программы\\VS_Projects\\NET\\Shoes_Telegram_bot_WpfApp\\Shoes_Pictures\\12345.jpg";// 

            if (File.Exists(imagePath))
            {
                using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    await _sendMessage(message,"Это фото", stream, null);
                }
            }
        }


    }
}
