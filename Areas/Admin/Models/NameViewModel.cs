using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Areas.Admin.Models;

/// <summary>The form behind Add and Rename on the list pages (categories and tags).</summary>
public sealed class NameViewModel
{
    [Required(ErrorMessage = "Enter a name.")]
    [StringLength(60, ErrorMessage = "Use 60 characters or fewer.")]
    public string Name { get; set; } = "";
}
