using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Scantry.Core.Contracts;
using Scantry.Core.Models;
using Scantry.Data;
using Scantry.Extensions;
using Scantry.GCommon.Enums;
using static Scantry.Extensions.ClaimsPrincipalExtensions;
using static Scantry.GCommon.Messages.GeneralMessages;
using static Scantry.GCommon.Messages.TicketMessages;

namespace Scantry.Areas.Administrator.Controllers
{
    [Area("Administrator")]
    [Authorize(Roles = IdentitySeeder.AdminRoleName)]
    public class TicketController(ITicketService ticketService, IProductService productService, IHouseholdService householdService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> AllTickets()
        {
            List<TicketServiceModel> allTickets = await ticketService.GetAllTicketsAsync();

            return View("Index", allTickets);
        }

        [HttpGet]
        public async Task<IActionResult> OpenTickets()
        {
            List<TicketServiceModel> openTickets = await ticketService.GetAllOpenTicketsAsync();

            return View("Index", openTickets);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            TicketServiceModel model = new()
            {
                TicketStatus = TicketStatus.New,
                AdminResponse = AdminResponseTicketCreated
            };

            await PopulateProducts();
            await PopulateHouseholdsForTicketCreator(User.GetUserId());

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TicketServiceModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProducts();
                await PopulateHouseholdsForTicketCreator(User.GetUserId());

                ViewBag.ErrorMessage = InvalidTicketType;
                return View(model);
            }

            int ticketId = await ticketService.CreateTicketAsync(model, User.GetUserId());

            return RedirectToAction("Details", "Ticket", new { id = ticketId });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            TicketServiceModel? ticketModel = await ticketService.GetTicketByIdAsync(id, User.GetUserId(), User.IsInRole(IdentitySeeder.AdminRoleName));

            if (ticketModel == null)
            {
                TempData["ErrorMessage"] = TicketNotFound;
                return RedirectToAction(nameof(AllTickets));
            }

            return View(ticketModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            TicketServiceModel? ticket = await ticketService.GetTicketByIdTrackedAsync(id);

            if (ticket == null)
            {
                TempData["ErrorMessage"] = TicketNotFound;
                return RedirectToAction(nameof(AllTickets));
            }

            await PopulateProducts();

            if (ticket.CreatedByUserId != null)
            {
                await PopulateHouseholdsForTicketCreator(ticket.CreatedByUserId);
            }

            return View(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TicketServiceModel ticket)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProducts();

                if (ticket.CreatedByUserId != null)
                {
                    await PopulateHouseholdsForTicketCreator(ticket.CreatedByUserId);
                }

                return View(ticket);
            }

            ticket.AssignedToAdminId = User.GetUserId();

            bool isUpdated = await ticketService.UpdateTicketAsync(ticket);

            if (isUpdated)
            {
                TempData["SuccessMessage"] = UpdateTicketSuccess;
            }
            else
            {
                TempData["ErrorMessage"] = GeneralError;
            }

            return RedirectToAction(nameof(AllTickets));
        }

        private async Task PopulateProducts()
        {
            List<ProductServiceModel> products = await productService.GetAllProductsAsync();

            ViewBag.Products = products.Select(p => new SelectListItem
            {
                Value = p.ProductId.ToString(),
                Text = $"{p.Barcode} - {p.Brand} {p.Model}"
            })
                                       .ToList();
        }

        private async Task PopulateHouseholdsForTicketCreator(string userId)
        {
            List<HouseholdServiceModel> households = await householdService.GetAllHouseholdsForUserWithoutProductsAsync(userId);

            ViewBag.Households = households.Select(h => new SelectListItem
            {
                Value = h.HouseholdId.ToString(),
                Text = h.HouseholdName
            })
                                           .ToList();
        }
    }
}