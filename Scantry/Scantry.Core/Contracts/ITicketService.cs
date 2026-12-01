using Scantry.Core.Models;

namespace Scantry.Core.Contracts
{
    public interface ITicketService
    {
        Task<List<TicketServiceModel>> GetAllTicketsAsync();

        Task<List<TicketServiceModel>> GetAllOpenTicketsAsync();

        Task<TicketServiceModel?> GetTicketByIdAsync(int ticketId, string userId, bool isAdmin);

        Task<TicketServiceModel?> GetTicketByIdTrackedAsync(int ticketId);

        Task<int> CreateTicketAsync(TicketServiceModel ticketModel, string userId);

        Task<bool> UpdateTicketAsync(TicketServiceModel ticketModel);

        Task<List<TicketServiceModel>> GetAllTicketForUserAsync(string userId);
    }
}