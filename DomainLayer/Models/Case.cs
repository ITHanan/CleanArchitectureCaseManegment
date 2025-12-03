using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class Case
    {
        public required int CaseID { get; set; }

        public required string Title { get; set; }

        public required string Description { get; set; }

       public required string Status { get; set; } // (Open, In progress, Completed)

        public required DateTime CreatedAt { get; set; }

        public required DateTime LastUpdatedAt { get; set; }

        public required CaseHandler AssignedTo { get; set; }


    }
}
