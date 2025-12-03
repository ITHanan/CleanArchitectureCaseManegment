using ApplicationLayer.Interfaces.CommentInterface; // Update with correct namespace
using DomainLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepository;

        public CommentController(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        // GET: api/comment
        [HttpGet]
        public IActionResult GetAllComments()
        {
            var comments = _commentRepository.GetAllCommentsFromRepositoryAndDb();
            return Ok(comments);
        }

        // GET: api/comment/{id}
        [HttpGet("{id}")]
        public IActionResult GetCommentById(int id)
        {
            var comment = _commentRepository.GetCommentById(id);
            if (comment == null)
                return NotFound($"Comment with ID {id} not found.");

            return Ok(comment);
        }

        // POST: api/comment
        [HttpPost]
        public IActionResult CreateComment([FromBody] Comment comment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _commentRepository.AddComment(comment);
            return CreatedAtAction(nameof(GetCommentById), new { id = comment.CommentId }, comment);
        }

        // PATCH: api/comment/{id}
        [HttpPatch("{id}")]
        public IActionResult UpdateComment(int id, [FromBody] Comment updatedComment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingComment = _commentRepository.GetCommentById(id);
            if (existingComment == null)
                return NotFound($"Comment with ID {id} not found.");

            updatedComment.CommentId = id;
            _commentRepository.UpdateComment(updatedComment);
            return NoContent();
        }

        // DELETE: api/comment/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteComment(int id)
        {
            var existingComment = _commentRepository.GetCommentById(id);
            if (existingComment == null)
                return NotFound($"Comment with ID {id} not found.");

            _commentRepository.DeleteComment(id);
            return NoContent();
        }
    }
}
