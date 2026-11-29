namespace Scantry.GCommon.Messages
{
    public static class TicketMessages
    {
        /* Admin Response */
        public const string AdminResponseTicketCreated = "We received your ticket and will get back to you as soon as possible.";
        public const string AdminResponseProductAdded = "The product was added to the catalogue. You can now add it to your households.\nThank you for your report - we appreciate your help in making Scantry better! Have a nice day! :)";

        /* General */
        public const string NoTickets = "No tickets found.";

        public const string TicketNotFound = "Ticket with this ID was not found.";

        /* Create */
        public const string InvalidTicketType = "Please choose a ticket type.";

        /* Update */
        public const string UpdateTicketSuccess = "Ticket was updated succedssfully.";
    }
}