using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>A branch's page: the branch and its postings. Postings is null if they couldn't be loaded.</summary>
public sealed record BranchPageViewModel(BranchResponse Branch, IReadOnlyList<PostingCardViewModel>? Postings);
