using ApplicationLayer.Interfaces.CaseHandlerInterface;
using ApplicationLayer.Interfaces.CommentInterface;
using ApplicationLayer.Interfaces.NotificationInterfase;
using ApplicationLayer.Interfaces.UserInterface;
using InfratructorLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfratructorLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraStructor(this IServiceCollection servises)
        {
            // Hear i rejester all the dipendence pakejes and servises from ApplicationLayer

            //Db + Repository 

            servises.AddScoped<IUserRepository, UserRepository>();
            servises.AddScoped<INotificationRipository, NotificationRepository>();
            servises.AddScoped<ICommentRepository, CommentRepository>();
            servises.AddScoped<ICaseHandlerRepository, CaseHandlerRepository>();
            servises.AddScoped<IUserRepository, UserRepository>();
           // servises.AddDbContext<AppDbContext>(options => options.UseSqlServer(Configuration.GetConn))




            return servises;

        }  
    }
}
