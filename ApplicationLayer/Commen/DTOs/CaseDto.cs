using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Commen.DTOs
{
    public class CaseDto
    {
        public required int CaseID { get; set; }
        public required string Title { get; set; }
        public required string Status { get; set; } // (Open, In progress, Completed)
        public required CaseHandler AssignedTo { get; set; }
    }
}
