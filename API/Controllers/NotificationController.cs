using ApplicationLayer.Interfaces.NotificationInterfase;
using DomainLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRipository _notificationRepository;

        public NotificationController(INotificationRipository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        // GET: api/notification
        [HttpGet]
        public IActionResult GetAllNotifications()
        {
            var notifications = _notificationRepository.GetAllNotificationsFromRepositoryAndDb();
            return Ok(notifications);
        }

        // GET: api/notification/{id}
        [HttpGet("{id}")]
        public IActionResult GetNotificationById(int id)
        {
            var notification = _notificationRepository.GetNotificationById(id);
            if (notification == null)
                return NotFound($"Notification with ID {id} not found.");

            return Ok(notification);
        }

        // POST: api/notification
        [HttpPost]
        public IActionResult CreateNotification([FromBody] Notification notification)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _notificationRepository.AddNotification(notification);
            return CreatedAtAction(nameof(GetNotificationById), new { id = notification.NotificationId }, notification);
        }

        // PATCH: api/notification/{id}
        [HttpPatch("{id}")]
        public IActionResult UpdateNotification(int id, [FromBody] Notification updatedNotification)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingNotification = _notificationRepository.GetNotificationById(id);
            if (existingNotification == null)
                return NotFound($"Notification with ID {id} not found.");

            updatedNotification.NotificationId = id;
            _notificationRepository.UpdateNotification(updatedNotification);
            return NoContent();
        }

        // DELETE: api/notification/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteNotification(int id)
        {
            var existingNotification = _notificationRepository.GetNotificationById(id);
            if (existingNotification == null)
                return NotFound($"Notification with ID {id} not found.");

            _notificationRepository.DeleteNotification(id);
            return NoContent();
        }
    }
}
