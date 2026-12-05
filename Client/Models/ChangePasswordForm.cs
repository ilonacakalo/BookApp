using System.ComponentModel.DataAnnotations;
using BookApp.Contracts;

namespace Client.Models;

/// <summary>
/// Form model for the change password page. Adds the confirmation field, which only exists in the UI.
/// </summary>
public class ChangePasswordForm : ChangePasswordRequest
{
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
