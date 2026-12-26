using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Interfaces
{
    public interface ICommentService
    {
        void AddComment(TicketComment comment);

        List<TicketComment> GetCommentsByTicketId(int ticketId);

        void DeleteComment(int commentId);
    }
}
