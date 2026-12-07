using System.ComponentModel.DataAnnotations;

namespace WebGoatCore.Validation
{
    public static class ValidationRules
    {
        public static bool IsRequiredText(
            string? value, int maxLength)
        {
            return new RequiredAttribute().IsValid(value)
                && new StringLengthAttribute(maxLength).IsValid(value);
        }
    }
}