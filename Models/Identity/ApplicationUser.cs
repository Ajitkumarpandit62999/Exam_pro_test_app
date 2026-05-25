using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TCSOnlineExamPortal.Models.Identity;

public class ApplicationUser : IdentityUser
{
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? CollegeInstituteName { get; set; }

    [MaxLength(100)]
    public string? Qualification { get; set; }

    public bool PrivacyPolicyAccepted { get; set; }

    public DateTime? PrivacyPolicyAcceptedDateTime { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
