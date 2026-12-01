using Microsoft.EntityFrameworkCore;
using Scantry.Core.Contracts;
using Scantry.Core.Extensions;
using Scantry.Core.Models;
using Scantry.Data.Models;
using Scantry.Data.Repositories;
using Scantry.GCommon.Enums;
using static Scantry.GCommon.Messages.TicketMessages;

namespace Scantry.Core.Services
{
    public class TicketService(IRepository repository) : ITicketService
    {
        public async Task<List<TicketServiceModel>> GetAllTicketsAsync()
        {
            List<TicketServiceModel> tickets = await repository.All<Ticket>()
                                                               .Include(t => t.Admin)
                                                               .Include(t => t.Product)
                                                               .Include(t => t.Household)
                                                               .OrderBy(t => t.CreatedOn)
                                                               .Select(t => t.ToServiceModel())
                                                               .ToListAsync();
            return tickets;
        }

        public async Task<List<TicketServiceModel>> GetAllOpenTicketsAsync()
        {
            List<TicketServiceModel> openTickets = await repository.All<Ticket>()
                                                                   .Where(t => t.TicketStatus == TicketStatus.New
                                                                            || t.TicketStatus == TicketStatus.InProgress)
                                                                   .Include(t => t.Admin)
                                                                   .Include(t => t.Product)
                                                                   .Include(t => t.Household)
                                                                   .OrderBy(t => t.CreatedOn)
                                                                   .Select(t => t.ToServiceModel())
                                                                   .ToListAsync();

            return openTickets;
        }

        public async Task<TicketServiceModel?> GetTicketByIdAsync(int ticketId, string userId, bool isAdmin)
        {
            Ticket? ticket = await repository.GetAllWithPredicate<Ticket>(t => t.TicketId == ticketId)
                                             .Include(t => t.Product)
                                             .Include(t => t.Household)
                                             .FirstOrDefaultAsync();

            if (ticket == null)
            {
                return null;
            }

            if (ticket.CreatedByUserId != userId && !isAdmin)
            {
                throw new UnauthorizedAccessException();
            }

            return ticket.ToServiceModel();
        }

        public async Task<TicketServiceModel?> GetTicketByIdTrackedAsync(int ticketId)
        {
            Ticket? ticket = await repository.AllTracked<Ticket>()
                                             .Include(t => t.Admin)
                                             .Include(t => t.Product)
                                             .Include(t => t.Household)
                                             .FirstOrDefaultAsync(t => t.TicketId == ticketId);

            if (ticket == null)
            {
                return null;
            }

            return ticket.ToServiceModel();
        }

        public async Task<int> CreateTicketAsync(TicketServiceModel ticketModel, string userId)
        {
            ticketModel.AdminResponse = AdminResponseTicketCreated;
            ticketModel.CreatedOn = DateTime.Now;
            ticketModel.CreatedByUserId = userId;

            Ticket ticket = ticketModel.ToEntity();

            await repository.AddAsync<Ticket>(ticket);
            int savedRows = await repository.SaveChangesAsync();

            if (savedRows == 0)
            {
                return 0;
            }

            int ticketId = ticket.TicketId;

            return ticketId;
        }

        public async Task<bool> UpdateTicketAsync(TicketServiceModel ticketModel)
        {
            Ticket? ticket = await repository.AllTracked<Ticket>()
                                             .Include(t => t.Admin)
                                             .Include(t => t.Product)
                                             .Include(t => t.Household)
                                             .FirstOrDefaultAsync(t => t.TicketId == ticketModel.TicketId);

            if (ticket == null)
            {
                return false;
            }

            ticketModel.ToUpdatedEntity(ticket);

            if (ticket.ProductId == null && ticketModel.ProductBarcode != null)
            {
                Product? relatedProduct = await repository.FirstOrDefaultAsync<Product>(p => p.Barcode == ticketModel.ProductBarcode);

                if (relatedProduct != null)
                {
                    ticket.ProductId = relatedProduct.ProductId;
                }
            }

            if (ticket.TicketStatus == TicketStatus.Completed)
            {
                ticket.CompletedOn = DateTime.Now;
            }

            return await repository.SaveChangesAsync() > 0;
        }

        public async Task<List<TicketServiceModel>> GetAllTicketForUserAsync(string userId)
        {
            List<TicketServiceModel> userTickets = await repository.GetAllWithPredicate<Ticket>(t => t.CreatedByUserId == userId)
                                                                   .Include(t => t.Product)
                                                                   .Include(t => t.Household)
                                                                   .Select(t => t.ToServiceModel())
                                                                   .ToListAsync();

            return userTickets;
        }
    }
}