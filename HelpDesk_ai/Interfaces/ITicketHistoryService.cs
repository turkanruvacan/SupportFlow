using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Interfaces
{
    public interface ITicketHistoryService
    {
        void AddHistory(TicketHistory history);

        List<TicketHistory> GetHistoryByTicketId(int ticketId);
    }
}
