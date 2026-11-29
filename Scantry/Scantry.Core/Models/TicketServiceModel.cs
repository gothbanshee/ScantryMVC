using Microsoft.EntityFrameworkCore;
using Scantry.GCommon.Enums;
using System.ComponentModel.DataAnnotations;
using static Scantry.GCommon.Constants.EntityValidationConstants;
using static Scantry.GCommon.Constants.UserValidationConstants;

namespace Scantry.Core.Models
{
    public class TicketServiceModel
    {
        public int TicketId { get; set; }

        [Required]
        [Display(Name = "Status")]
        public TicketStatus TicketStatus { get; set; }

        [Required]
        [Display(Name = "Subject")]
        public TicketTypes TicketType { get; set; }

        [Unicode(true)]
        [MaxLength(TicketTextMaxLength)]
        public string? Description { get; set; }

        [Unicode(true)]
        [StringLength(TicketTextMaxLength,
            ErrorMessage = "The Admin response must be between {2} and {1} characters long.")]
        [Display(Name = "Scantry Team Response")]
        public string? AdminResponse { get; set; }

        [Required]
        [Display(Name = "Created on")]
        public DateTime CreatedOn { get; set; }

        [Display(Name = "Completed on")]
        public DateTime? CompletedOn { get; set; }

        /* Relations */

        [Unicode(true)]
        [MaxLength(UserIdMaxLength)]
        [Display(Name = "Ticket creator")]
        public string? CreatedByUserId { get; set; }

        [Unicode(true)]
        [MaxLength(UserIdMaxLength)]
        public string? AssignedToAdminId { get; set; }

        [MaxLength(UserNameMaxLength)]
        [Display(Name = "Admin")]
        public string? AssignedToAdminName { get; set; }

        public int? ProductId { get; set; }

        [Display(Name = "Related product barcode")]
        [StringLength(BarcodeMaxLength, MinimumLength = BarcodeMinLength)]
        [Unicode(false)]
        public string? ProductBarcode { get; set; }

        public int? HouseholdId { get; set; }

        [Display(Name = "Related household")]
        [StringLength(HouseholdNameMaxLength, MinimumLength = HouseholdNameMinLength,
                ErrorMessage = "The Household name must be between {2} and {1} characters long.")]
        public string? HouseholdName { get; set; }
    }
}