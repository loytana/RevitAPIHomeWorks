using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2.Interfaces;

namespace Task2.Services
{
    public class PushSender : INotificationSender
    {
        public void Send(string recipient, string message)
        {
            string formattedMessage = $"Push для {recipient}: {message}";
            Console.WriteLine(formattedMessage);
        }
    }
}
