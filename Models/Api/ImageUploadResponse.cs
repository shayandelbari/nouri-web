namespace Nouri.Web.Models.Api;

/// <summary>What POST /api/images returns. ImagePath is what later requests send back. Mirrors ImageUploadResponse.java.</summary>
public sealed record ImageUploadResponse(string ImagePath, string Url);
