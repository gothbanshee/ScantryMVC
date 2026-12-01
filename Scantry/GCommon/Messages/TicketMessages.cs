namespace Scantry.GCommon.Messages
{
    public static class TicketMessages
    {
        /* Admin Response */
        public const string AdminResponseTicketCreated = "We received your ticket and will get back to you as soon as possible.";
        public const string AdminResponseProductAdded = "The product was added to the catalogue. You can now add it to your households.\nThank you for your report - we appreciate your help in making Scantry better! Have a nice day! :)";

        /* General */
        public const string NoTicketsForAdmin = "No tickets found.";
        public const string NoTicketsForUser = "You haven't created any tickets yet.";
        public const string TicketNotFound = "Ticket with this ID was not found.";
        public const string NoDescriptionProvided = "No description provided.";

        /* Create */
        public const string InvalidTicketType = "Please choose a ticket type.";
        public const string GeneralMessageOnCreate = "Submit a request, report an issue or send feedback to the Scantry team. Let's get better together!";
        public const string DescriptionPlaceholder = "Describe the issue or feedback...";
        public const string MissingProductBarcodeHint = "When reporting a missing product, please include the barcode or the product's brand and model in the description above.";
        /* Update */
        public const string UpdateTicketSuccess = "Ticket was updated successfully.";
    }
}