using System;
using System.Collections.Generic;
using HelpDesk_ai.Domain;

namespace HelpDesk_ai.Services
{
    public record TicketFilter(string Text = "", TicketStatus? Status = null, TicketPriority? Priority = null,
        int? CategoryId = null, bool Mine = false, bool OldestFirst = false);

    public interface ITicketService
    {
        List<Ticket> Search(User user, TicketFilter? filter = null);
        void Create(User user, string title, string description, int categoryId, TicketPriority priority);
        void Assign(User user, int ticketId, int agentId);
        void Advance(User user, int ticketId);
        void ChangePriority(User user, int ticketId, TicketPriority priority);
    }
    public interface ITicketHistoryService { void Log(Ticket ticket, User user, string action); }
    public interface ICommentService { void Add(User user, int ticketId, string content); }
    public interface IUserService
    {
        User Login(string email, string password);
        List<User> Agents();
    }
    public interface ICategoryService
    {
        List<Category> GetAll();
        void Save(User user, Category? category, string name);
        void Delete(User user, Category category);
    }
    public interface IReportService
    {
        List<Ticket> GetTickets(User user, DateTime? from, DateTime? to);
        string Summary(List<Ticket> list);
        string Details(List<Ticket> list);
        string Csv(List<Ticket> list);
    }
}