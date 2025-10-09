using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Models
{
    public class NotificationRequest
    {
        public string Message { get; set; }
        public string Recipient { get; set; }
        public NotificationType Type { get; set; }
    }
}
