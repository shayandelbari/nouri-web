using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Areas.Admin.Models;

/// <summary>The form behind Reject and Suspend. The owner sees Reason on their dashboard and in a notification.</summary>
public sealed class StatusReasonViewModel
{
    [Required(ErrorMessage = "Write the reason the owner will see.")]
    [StringLength(500, ErrorMessage = "Use 500 characters or fewer.")]
    public string Reason { get; set; } = "";
}
