using System;
using System.Collections.Generic;
using System.Text;


namespace HelpDesk_ai.Models
{
    public class TicketHistory : BaseEntity
    {
        public int TicketId { get; set; }

        public int ChangedByUserId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }
    }
}
