using System;

namespace HelpDesk_ai.Services
{
    public class ValidationException : Exception { 
        public ValidationException(string m) : base(m) { }
    }
    public class InvalidTicketStatusException : Exception { 
        public InvalidTicketStatusException(string m) : base(m) { } 
    }
    public class TicketNotFoundException : Exception { 
        public TicketNotFoundException() : base("Talep bulunamadı.") { } 
    }
    public class UserNotFoundException : Exception { 
        public UserNotFoundException() : base("Kullanıcı bulunamadı.") { } 
    }
    public class InvalidUserRoleException : Exception {
        public InvalidUserRoleException() : base("Yalnızca destek çalışanı atanabilir.") { } 
    }
    public class UnauthorizedOperationException : Exception { 
        public UnauthorizedOperationException() : base("Bu işlem için yetkiniz yok.") { } 
    }
}