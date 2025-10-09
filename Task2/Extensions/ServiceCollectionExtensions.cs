using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Task2.Interfaces;
using Task2.Models;
using Task2.Services;

namespace Task2.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddNotificationSenders(this IServiceCollection services)
        {
            services.AddTransient<EmailSender>();
            services.AddTransient<SmsSender>();
            services.AddTransient<PushSender>();

            services.AddTransient<Func<NotificationType, INotificationSender>>(serviceProvider => key =>
            {
                return key switch
                {
                    NotificationType.Email => serviceProvider.GetService<EmailSender>(),
                    NotificationType.SMS => serviceProvider.GetService<SmsSender>(),
                    NotificationType.Push => serviceProvider.GetService<PushSender>(),
                    _ => throw new ArgumentException($"Неизвестный тип уведомления: {key}")
                };
            });

            return services;
        }
    }
}
