using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2.Interfaces;
using Task2.Models;

namespace Task2.Services
{
    public class NotificationService
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger _logger;

        public NotificationService(INotificationSender notificationSender, ILogger logger)
        {
            _notificationSender = notificationSender ?? throw new ArgumentNullException(nameof(notificationSender));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void SendNotification(NotificationRequest request)
        {
            try
            {
                string formattedMessage = $"Уведомление: {request.Message}";
                _notificationSender.Send(request.Recipient, formattedMessage);
                _logger.Log($"Отправлено уведомление для {request.Recipient}");
            }
            catch (Exception ex)
            {
                _logger.Log($"Ошибка отправки уведомления: {ex.Message}");
                throw;
            }
        }
    }
}
