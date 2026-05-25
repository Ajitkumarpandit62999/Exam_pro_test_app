using System.ComponentModel.DataAnnotations;

namespace TCSOnlineExamPortal.ViewModels.Auth;

public class ForgotPasswordViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}
