using System;
using System.Collections.Generic;
using System.Text;


using HelpDesk_ai.Models;
using HelpDesk_ai.Enums;

namespace HelpDesk_ai.Interfaces
{
    public interface ITicketService
    {
        void CreateTicket(Ticket ticket);

        Ticket? GetTicketById(int id);

        List<Ticket> GetAllTickets();

        void AssignTicket(int ticketId, int agentId);

        void ChangeStatus(int ticketId, TicketStatus status);

        void ChangePriority(int ticketId, TicketPriority priority);

        void CloseTicket(int ticketId);

        List<Ticket> SearchTickets(string keyword);
    }
}
