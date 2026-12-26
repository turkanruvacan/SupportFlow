using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Data;
using HelpDesk_ai.Interfaces;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Services
{
    public class CommentService : ICommentService
    {
        private readonly InMemoryDataStore _store;

        public CommentService(InMemoryDataStore store)
        {
            _store = store;
        }

        public void AddComment(TicketComment comment)
        {
            if (comment == null)
                throw new ArgumentNullException(nameof(comment));

            if (string.IsNullOrWhiteSpace(comment.Content))
                throw new ArgumentException("Comment cannot be empty.");

            if (!_store.Tickets.Any(t => t.Id == comment.TicketId))
                throw new InvalidOperationException("Ticket not found.");

            if (!_store.Users.Any(u =>
                u.Id == comment.UserId && u.IsActive))
            {
                throw new InvalidOperationException("User not found or inactive.");
            }

            comment.Id = _store.Comments.Count == 0
                ? 1
                : _store.Comments.Max(c => c.Id) + 1;

            _store.Comments.Add(comment);
        }

        public List<TicketComment> GetCommentsByTicketId(int ticketId)
        {
            return _store.Comments
                .Where(c => c.TicketId == ticketId)
                .OrderBy(c => c.CreatedAt)
                .ToList();
        }

        public void DeleteComment(int commentId)
        {
            var comment = _store.Comments
                .FirstOrDefault(c => c.Id == commentId);

            if (comment == null)
                throw new InvalidOperationException("Comment not found.");

            _store.Comments.Remove(comment);
        }
    }
}
