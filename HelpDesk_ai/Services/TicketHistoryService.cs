using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Data;
using HelpDesk_ai.Interfaces;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Services
{
    public class TicketHistoryService : ITicketHistoryService
    {
        private readonly InMemoryDataStore _store;

        public TicketHistoryService(InMemoryDataStore store)
        {
            _store = store;
        }

        public void AddHistory(TicketHistory history)
        {
            if (history == null)
                throw new ArgumentNullException(nameof(history));

            if (!_store.Tickets.Any(t => t.Id == history.TicketId))
                throw new InvalidOperationException("Ticket not found.");

            if (!_store.Users.Any(u =>
                u.Id == history.ChangedByUserId))
            {
                throw new InvalidOperationException("User not found.");
            }

            if (string.IsNullOrWhiteSpace(history.Action))
                throw new ArgumentException("Action is required.");

            history.Id = _store.TicketHistories.Count == 0
                ? 1
                : _store.TicketHistories.Max(h => h.Id) + 1;

            _store.TicketHistories.Add(history);
        }

        public List<TicketHistory> GetHistoryByTicketId(int ticketId)
        {
            return _store.TicketHistories
                .Where(h => h.TicketId == ticketId)
                .OrderByDescending(h => h.CreatedAt)
                .ToList();
        }
    }
}
