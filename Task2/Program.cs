namespace Task2
{
    using Microsoft.Extensions.DependencyInjection;
    using Task2.Factories;
    using Task2.Interfaces;
    using Task2.Models;
    using Task2.Services;

    class Program
    {
        static void Main()
        {
            var serviceProvider = new ServiceCollection()
                .AddTransient<INotificationSenderFactory, NotificationSenderFactory>()
                .AddTransient<ILogger, FileLogger>()
                .AddTransient<NotificationService>()
                .BuildServiceProvider();

            // ... остальной код Main
        }

        private static NotificationType GetNotificationType(string choice)
        {
            return choice switch
            {
                "1" => NotificationType.Email,
                "2" => NotificationType.SMS,
                "3" => NotificationType.Push,
                _ => throw new ArgumentException("Неверный выбор типа уведомления")
            };
        }
    }
}
