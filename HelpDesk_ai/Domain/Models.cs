using System;
using System.Collections.Generic;
using System.Linq;

namespace HelpDesk_ai.Domain
{
    public enum TicketStatus { Open, Assigned, InProgress, Resolved, Closed }
    public enum TicketPriority { Low, Medium, High, Critical }
    public enum UserRole { Employee, SupportAgent, Admin }

    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public abstract class User : BaseEntity
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public abstract UserRole Role { get; }
    }
    public class Employee : User { public override UserRole Role => UserRole.Employee; }
    public class SupportAgent : User { public override UserRole Role => UserRole.SupportAgent; }
    public class Admin : User { public override UserRole Role => UserRole.Admin; }
    public class Category : BaseEntity { public string Name { get; set; } = ""; }
    public class TicketComment : BaseEntity
    {
        public int TicketId { get; set; }
        public string Content { get; set; } = "";
    }
    public class TicketHistory : BaseEntity
    {
        public int TicketId { get; set; }
        public string Action { get; set; } = "";
    }
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int CreatedById { get; set; }
        public User? CreatedBy { get; set; }
        public int? AssignedAgentId { get; set; }
        public User? AssignedAgent { get; set; }
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }
        public List<TicketComment> Comments { get; set; } = new();
        public List<TicketHistory> History { get; set; } = new();
    }
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();
        void Add(T entity);
        void Remove(T entity);
        void Save();
    }
}