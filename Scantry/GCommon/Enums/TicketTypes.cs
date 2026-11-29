using System.ComponentModel.DataAnnotations;

namespace Scantry.GCommon.Enums
{
    public enum TicketTypes
    {
        [Display(Name = "Product information false or incomplete")]
        FalseProductInfo,

        [Display(Name = "General feedback for Scantry")]
        GeneralFeedback,

        [Display(Name = "Issues with a household")]
        HouseholdIssue,

        [Display(Name = "Product not found by barcode")]
        MissingProduct
    }
}