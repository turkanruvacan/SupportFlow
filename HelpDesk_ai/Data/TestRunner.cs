using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Enums;
using HelpDesk_ai.Models;
using HelpDesk_ai.Services;

namespace HelpDesk_ai.Data
{
    public static class TestRunner
    {
        public static void Run()
        {
            var store = new InMemoryDataStore();

            var userService = new UserService(store);
            var categoryService = new CategoryService(store);
            var ticketService = new TicketService(store);

            SeedData.Initialize(userService, categoryService);

            var ticket = new Ticket
            {
                Title = "Internet Connection Problem",
                Description = "Cannot connect to company network.",
                CreatedByUserId = 3,
                CategoryId = 3,
                Priority = TicketPriority.High
            };

            ticketService.CreateTicket(ticket);

            Console.WriteLine("Ticket created successfully!");
            Console.WriteLine($"Ticket ID: {ticket.Id}");
            Console.WriteLine($"Title: {ticket.Title}");
            Console.WriteLine($"Status: {ticket.Status}");

            ticketService.AssignTicket(ticket.Id, 2);

            Console.WriteLine("\nTicket assigned successfully!");

            ticketService.ChangeStatus(
                ticket.Id,
                TicketStatus.InProgress);

            Console.WriteLine("\nTicket status updated!");

            Console.WriteLine($"Current Status: {ticket.Status}");

            ticketService.ChangeStatus(
                ticket.Id,
                TicketStatus.Resolved);

            Console.WriteLine("\nTicket resolved!");

            Console.WriteLine($"Final Status: {ticket.Status}");
        }
    }
}
