using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces.NotificationInterfase
{
    public interface INotificationRipository
    {

        // Performance: Async/Await for I/O operations

        /// <summary>
        /// Adds a single notification to the persistence store.
        /// </summary>
        Task<int> AddAsync(Notification notification);

        /// <summary>
        /// Adds a list of notifications (e.g., for bulk operations).
        /// </summary>
        Task AddRangeAsync(IEnumerable<Notification> notifications);

        /// <summary>
        /// Retrieves all notifications for a specific user, potentially paginated.
        /// </summary>
        Task<IEnumerable<Notification>> GetByUserIdAsync(int userId, int page, int pageSize);

        /// <summary>
        /// Marks a specific notification as read.
        /// </summary>
        Task MarkAsReadAsync(int notificationId);




        //// Gets all notifications from both the in-memory repository and the database
        //IEnumerable<Notification> GetAllNotificationsFromRepositoryAndDb();

        //// Gets a notification by its ID
        //Notification GetNotificationById(int id);

        //// Adds a new notification
        //void AddNotification(Notification notification);

        //// Updates an existing notification
        //void UpdateNotification(Notification notification);

        //// Deletes a notification by its ID
        //void DeleteNotification(int id);
    }
}
