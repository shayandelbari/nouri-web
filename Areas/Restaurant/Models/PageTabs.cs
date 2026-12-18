namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The tabs of a branch's page. The first one opens by default: orders can't wait.</summary>
public enum BranchTab
{
    Orders,
    Postings,
    Details
}

/// <summary>The dashboard's tabs. The first one opens by default.</summary>
public enum DashboardTab
{
    Branches,
    Orders,
    Postings
}
