using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfratructorLayer
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option): base(option) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Case> Cases { get; set; }

        public DbSet<Comment>Comments { get; set; }

        public DbSet<Notification>Notifications { get; set; }
        
        public DbSet<CaseHandler> CaseHandlers { get; set; }    


    }
}
