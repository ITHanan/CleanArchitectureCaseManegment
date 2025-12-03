using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Commen.DTOs
{
    public class CaseHandlerDto
    {

        public int Id { get; set; }
        public required List<Case> HandledCases { get; set; }
    }
}
