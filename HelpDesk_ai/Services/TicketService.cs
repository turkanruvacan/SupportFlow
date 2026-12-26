using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Data;
using HelpDesk_ai.Enums;
using HelpDesk_ai.Interfaces;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Services
{
    public class TicketService : ITicketService
    {
        private readonly InMemoryDataStore _store;

        public TicketService(InMemoryDataStore store)
        {
            _store = store;
        }

        public void CreateTicket(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (string.IsNullOrWhiteSpace(ticket.Title))
                throw new ArgumentException("Ticket title cannot be empty.");

            if (string.IsNullOrWhiteSpace(ticket.Description))
                throw new ArgumentException("Ticket description cannot be empty.");

            if (!_store.Users.Any(u => u.Id == ticket.CreatedByUserId && u.IsActive))
                throw new InvalidOperationException("Ticket creator does not exist or is inactive.");

            if (!_store.Categories.Any(c => c.Id == ticket.CategoryId && c.IsActive))
                throw new InvalidOperationException("Category does not exist or is inactive.");

            ticket.Id = _store.Tickets.Count == 0
                ? 1
                : _store.Tickets.Max(t => t.Id) + 1;

            ticket.Status = TicketStatus.Open;

            _store.Tickets.Add(ticket);

            _store.TicketHistories.Add(new TicketHistory
            {
                Id = _store.TicketHistories.Count + 1,
                TicketId = ticket.Id,
                ChangedByUserId = ticket.CreatedByUserId,
                Action = "Ticket Created",
                NewValue = ticket.Status.ToString()
            });
        }

        public Ticket? GetTicketById(int id)
        {
            return _store.Tickets.FirstOrDefault(t => t.Id == id);
        }

        public List<Ticket> GetAllTickets()
        {
            return _store.Tickets.ToList();
        }

        public void AssignTicket(int ticketId, int agentId)
        {
            var ticket = GetTicketById(ticketId)
                ?? throw new InvalidOperationException("Ticket not found.");

            var agent = _store.Users.FirstOrDefault(u =>
                u.Id == agentId &&
                u.Role == UserRole.SupportAgent &&
                u.IsActive);

            if (agent == null)
                throw new InvalidOperationException("Valid support agent not found.");

            if (ticket.Status == TicketStatus.Closed)
                throw new InvalidOperationException("Closed tickets cannot be assigned.");

            ticket.AssignedAgentId = agentId;
            ticket.Status = TicketStatus.Assigned;
            ticket.MarkAsUpdated();

            AddHistory(ticketId, agentId, "Agent Assigned", null, agent.FullName);
        }

        public void ChangeStatus(int ticketId, TicketStatus status)
        {
            var ticket = GetTicketById(ticketId)
                ?? throw new InvalidOperationException("Ticket not found.");

            if (ticket.Status == TicketStatus.Closed)
                throw new InvalidOperationException("Closed tickets cannot be changed.");

            if (!Enum.IsDefined(typeof(TicketStatus), status))
                throw new ArgumentException("Invalid ticket status.");

            if (status == TicketStatus.Assigned && ticket.AssignedAgentId == null)
                throw new InvalidOperationException("Assign an agent first.");

            if (status == TicketStatus.InProgress && ticket.AssignedAgentId == null)
                throw new InvalidOperationException("Assign an agent first.");

            if (status == TicketStatus.Resolved)
                ticket.ResolvedAt = DateTime.UtcNow;

            if (status == TicketStatus.Closed && ticket.Status != TicketStatus.Resolved)
                throw new InvalidOperationException("Only resolved tickets can be closed.");

            var oldStatus = ticket.Status;

            ticket.Status = status;
            ticket.MarkAsUpdated();

            AddHistory(ticketId, 0, "Status Changed",
                oldStatus.ToString(), status.ToString());
        }

        public void ChangePriority(int ticketId, TicketPriority priority)
        {
            var ticket = GetTicketById(ticketId)
                ?? throw new InvalidOperationException("Ticket not found.");

            if (!Enum.IsDefined(typeof(TicketPriority), priority))
                throw new ArgumentException("Invalid priority.");

            if (ticket.Status == TicketStatus.Closed)
                throw new InvalidOperationException("Closed tickets cannot be changed.");

            var oldPriority = ticket.Priority;

            ticket.Priority = priority;
            ticket.MarkAsUpdated();

            AddHistory(ticketId, 0, "Priority Changed",
                oldPriority.ToString(), priority.ToString());
        }

        public void CloseTicket(int ticketId)
        {
            ChangeStatus(ticketId, TicketStatus.Closed);
        }

        public List<Ticket> SearchTickets(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllTickets();

            return _store.Tickets
                .Where(t =>
                    t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void AddHistory(
            int ticketId,
            int userId,
            string action,
            string? oldValue,
            string? newValue)
        {
            _store.TicketHistories.Add(new TicketHistory
            {
                Id = _store.TicketHistories.Count + 1,
                TicketId = ticketId,
                ChangedByUserId = userId,
                Action = action,
                OldValue = oldValue,
                NewValue = newValue
            });
        }
    }
}
