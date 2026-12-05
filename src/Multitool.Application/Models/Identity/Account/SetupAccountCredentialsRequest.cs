namespace Multitool.Application.Models.Identity;

/// <summary>
/// Request body for setting the authenticated user's own username and password
/// after logging in with a temporary password.
/// </summary>
public record SetupAccountCredentialsRequest(string Username, string Password);
