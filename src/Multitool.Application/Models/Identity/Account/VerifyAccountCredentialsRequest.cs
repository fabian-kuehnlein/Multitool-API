namespace Multitool.Application.Models.Identity;

/// <summary>
/// Request body for confirming the authenticated user's current credentials
/// before they are allowed to enter new account data.
/// </summary>
public record VerifyAccountCredentialsRequest(string Username, string Password);
