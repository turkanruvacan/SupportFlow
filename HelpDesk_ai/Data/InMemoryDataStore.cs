using System;
using System.Collections.Generic;
using System.Text;

using HelpDesk_ai.Models;

namespace HelpDesk_ai.Data
{
    public class InMemoryDataStore
    {
        public List<User> Users { get; } = new();

        public List<Ticket> Tickets { get; } = new();

        public List<Category> Categories { get; } = new();

        public List<TicketComment> Comments { get; } = new();

        public List<TicketHistory> TicketHistories { get; } = new();
    }
}
