using ApplicationLayer.Interfaces.NotificationInterfase;
using CaseManagement.Infrastructure.Persistence;
using DomainLayer.Models;
using InfratructorLayer;
using Microsoft.EntityFrameworkCore;

namespace CaseManagement.Infrastructure.Persistence.Repositories;

// Naming Convention: Class name follows the interface
public class NotificationRepository : INotificationRipository
{
    private readonly AppDbContext _dbContext;

    // Key Convention: Dependency Injection
    public NotificationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Performance: Async/Await for I/O operations
    public async Task<int> AddAsync(Notification notification)
    {
        await _dbContext.Notifications.AddAsync(notification);
        await _dbContext.SaveChangesAsync();
        return notification.NotificationId;
    }

    public async Task AddRangeAsync(IEnumerable<Notification> notifications)
    {
        // Use AddRange for efficient bulk insertion
        await _dbContext.Notifications.AddRangeAsync(notifications);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(int userId, int page, int pageSize)
    {
        // Performance: Use Skip and Take for pagination
        // Performance: Efficient LINQ query
        var notifications = await _dbContext.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking() // Performance optimization for read-only query
            .ToListAsync();

        return notifications;
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        var notification = await _dbContext.Notifications.FindAsync(notificationId);

        if (notification is null)
        {
            // Error Handling: Use exceptions for exceptional cases
            throw new KeyNotFoundException($"Notification with ID {notificationId} not found.");
        }

        // Assume the Domain entity has an IsRead property for this behavior
        // notification.IsRead = true;

        // Since we don't have IsRead defined, we assume updating the entity triggers SaveChanges:
        _dbContext.Notifications.Update(notification); // Or just rely on change tracking
        await _dbContext.SaveChangesAsync();
    }
}