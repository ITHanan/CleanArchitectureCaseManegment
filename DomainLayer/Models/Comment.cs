namespace DomainLayer.Models
{
    public class Comment
    {
        public required int CommentId { get; set; }

        public required string Auther { get; set; }

        public required string Text { get; set; }

        public required DateTime CreatedAt { get; set; }
    }
}
