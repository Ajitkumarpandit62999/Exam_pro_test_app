using System.ComponentModel.DataAnnotations;

namespace TCSOnlineExamPortal.ViewModels.Auth;

public class RegisterViewModel
{
    [Required, Display(Name = "Full name"), MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required, Display(Name = "College/Institute name"), MaxLength(200)]
    public string CollegeInstituteName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Qualification { get; set; } = string.Empty;

    public bool PrivacyPolicyAccepted { get; set; } = true;
}
