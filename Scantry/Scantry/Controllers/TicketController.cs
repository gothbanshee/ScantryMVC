using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Scantry.Core.Contracts;
using Scantry.Core.Models;
using Scantry.Data;
using Scantry.Extensions;
using Scantry.GCommon.Enums;
using static Scantry.GCommon.Messages.TicketMessages;

namespace Scantry.Controllers
{
    [Authorize]
    public class TicketController(ITicketService ticketService, IProductService productService, IHouseholdService householdService) : Controller
    {
        public async Task<IActionResult> MyTickets()
        {
            List<TicketServiceModel> userTickets = await ticketService.GetAllTicketForUserAsync(User.GetUserId());

            return View(userTickets);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            TicketServiceModel model = new()
            {
                TicketStatus = TicketStatus.New,
                AdminResponse = AdminResponseTicketCreated
            };

            await PopulateProductsAndHouseholds();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TicketServiceModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProductsAndHouseholds();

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
                return RedirectToAction(nameof(MyTickets));
            }



            return View(ticketModel);
        }

        private async Task PopulateProductsAndHouseholds()
        {
            List<ProductServiceModel> products = await productService.GetAllProductsAsync();

            ViewBag.Products = products.Select(p => new SelectListItem
            {
                Value = p.ProductId.ToString(),
                Text = $"{p.Barcode} - {p.Brand} {p.Model}"
            })
                                       .ToList();

            List<HouseholdServiceModel> households = await householdService.GetAllHouseholdsForUserWithoutProductsAsync(User.GetUserId());

            ViewBag.Households = households.Select(h => new SelectListItem
            {
                Value = h.HouseholdId.ToString(),
                Text = h.HouseholdName
            })
                                           .ToList();
        }
    }
}