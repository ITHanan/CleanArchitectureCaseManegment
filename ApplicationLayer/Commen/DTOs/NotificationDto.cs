using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Commen.DTOs
{
    public class NotificationDto
    {
        public required string NotificationName { get; set; } = string.Empty;

        public required User NotificationReciver { get; set; }

        public required string NotificationMessage { get; set; }
    }
}
