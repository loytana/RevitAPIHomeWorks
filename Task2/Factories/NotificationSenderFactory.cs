using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Task2.Interfaces;
using Task2.Models;
using Task2.Services;

namespace Task2.Factories
{
    public class NotificationSenderFactory : INotificationSenderFactory
    {
        public INotificationSender CreateSender(NotificationType type)
        {
            return type switch
            {
                NotificationType.Email => new EmailSender(),
                NotificationType.SMS => new SmsSender(),
                NotificationType.Push => new PushSender(),
                _ => throw new ArgumentException($"Неизвестный тип уведомления: {type}")
            };
        }
    }
}
