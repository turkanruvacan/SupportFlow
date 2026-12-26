using HelpDesk_ai.Services;

namespace HelpDesk_ai.Data
{
    public sealed class AppServices
    {
        public InMemoryDataStore Store { get; }

        public UserService UserService { get; }

        public CategoryService CategoryService { get; }

        public TicketService TicketService { get; }

        public CommentService CommentService { get; }

        public TicketHistoryService TicketHistoryService { get; }

        public AppServices()
        {
            Store = new InMemoryDataStore();

            UserService = new UserService(Store);
            CategoryService = new CategoryService(Store);
            TicketService = new TicketService(Store);
            CommentService = new CommentService(Store);
            TicketHistoryService = new TicketHistoryService(Store);
        }
    }
}
