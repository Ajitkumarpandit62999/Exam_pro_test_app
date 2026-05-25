using System.ComponentModel.DataAnnotations;

namespace TCSOnlineExamPortal.ViewModels.Validation;

[AttributeUsage(AttributeTargets.Property)]
public sealed class MustBeTrueAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is true;
}
