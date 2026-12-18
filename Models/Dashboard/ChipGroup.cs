namespace Nouri.Web.Models.Dashboard;

/// <summary>Several yes/no choices shown as small pills. Name is the form field that receives the selected values.</summary>
public sealed record ChipGroup(string Legend, string Name, IEnumerable<ChipOption> Options);

public sealed record ChipOption(string Value, string Label, bool Selected);
