using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2.Interfaces;

namespace Task2.Services
{
    public class SmsSender : INotificationSender
    {
        public void Send(string recipient, string message)
        {
            string formattedMessage = $"SMS для {recipient}: {message}";
            Console.WriteLine(formattedMessage);
        }
    }
}
