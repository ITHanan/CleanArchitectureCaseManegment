using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public  class Notification
    {
        public required int NotificationId { get; set; }

        public required string NotificationName { get; set; } = string.Empty;

        public required User NotificationReciver { get; set; }

        public required string NotificationMessage { get; set; }

        public required DateTime NotificationSentAt { get; set; }
    }
}
