using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces.CommentInterface
{
    public interface ICommentRepository
    {
        // Gets all comments from both the in-memory repository and the database
        IEnumerable<Comment> GetAllCommentsFromRepositoryAndDb();

        // Gets a comment by its ID
        Comment GetCommentById(int id);

        // Adds a new comment
        void AddComment(Comment comment);

        // Updates an existing comment
        void UpdateComment(Comment comment);

        // Deletes a comment by its ID
        void DeleteComment(int id);
    }
}
