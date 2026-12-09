namespace Multitool.Application.Models.Identity;

/// <summary>
/// Request body for setting a new temporary password.
/// </summary>
public record ResetPasswordRequest(string Password);
