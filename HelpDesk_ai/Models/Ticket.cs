using System;
using System.Collections.Generic;
using System.Text;


using HelpDesk_ai.Enums;

namespace HelpDesk_ai.Models
{
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        public int CreatedByUserId { get; set; }

        public int? AssignedAgentId { get; set; }

        public int CategoryId { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }
}
