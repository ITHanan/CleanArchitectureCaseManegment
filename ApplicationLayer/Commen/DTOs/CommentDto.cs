using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Commen.DTOs
{
    public class CommentDto
    {
        public required string Auther { get; set; }

        public required string Text { get; set; }

        public required DateTime CreatedAt { get; set; }
    }
}
