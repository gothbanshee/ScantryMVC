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
    public class TicketController(ITicketService ticketService) : Controller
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
        public IActionResult Create()
        {
            TicketServiceModel model = new()
            {
                TicketStatus = TicketStatus.New,
                AdminResponse = AdminResponseTicketCreated
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TicketServiceModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = InvalidTicketType;
                return View(model);
            }

            int ticketId = await ticketService.CreateTicketAsync(model, User.GetUserId());

            return RedirectToAction("Details", "Ticket", new { id = ticketId });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            TicketServiceModel? ticketModel = await ticketService.GetTicketByIdAsync(id);

            if (ticketModel == null)
            {
                TempData["ErrorMessage"] = TicketNotFound;
                return RedirectToAction("AllTickets", "Ticket");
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
                return RedirectToAction("AllTickets", "Ticket");
            }

            ViewBag.TicketTypes = new SelectList(GetTicketTypesList(), ticket.TicketType);
            ViewBag.TicketStatus = new SelectList(GetTicketStatusList(), ticket.TicketStatus);

            return View(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TicketServiceModel ticket)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TicketTypes = new SelectList(GetTicketTypesList(), ticket.TicketType);
                ViewBag.TicketStatus = new SelectList(GetTicketStatusList(), ticket.TicketStatus);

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

            return RedirectToAction("AllTickets", "Ticket");
        }

        private static List<string> GetTicketTypesList()
        {
            return [.. typeof(TicketTypes)
                .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .Select(f => (string)f.GetValue(null)!)];
        }

        private static List<string> GetTicketStatusList()
        {
            return [.. typeof(TicketStatus)
                .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .Select(f => (string)f.GetValue(null)!)];
        }
    }
}