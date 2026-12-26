using System;
using System.Collections.Generic;
using System.Text;


namespace HelpDesk_ai.Models
{
    public class TicketComment : BaseEntity
    {
        public int TicketId { get; set; }

        public int UserId { get; set; }

        public string Content { get; set; } = string.Empty;

        public bool IsInternal { get; set; } = false;
    }
}
