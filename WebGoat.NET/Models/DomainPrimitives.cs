using System;
using System.Text.RegularExpressions;
using WebGoatCore.Validation;

namespace WebGoatCore.Models
{
    public sealed class ShippingAddress
    {
        public const int MaxLength = 60;

        public const string Pattern =
            @"\A[\p{L}\p{M}0-9 .,'’/#&()-]+\z";

        public string Value { get; }

        public static bool IsValid(string? value)
        {
            return ValidationRules.IsRequiredText(value, MaxLength)
                && Regex.IsMatch(
                    value!,
                    Pattern,
                    RegexOptions.NonBacktracking);
        }

        public ShippingAddress(string? value)
        {
            if (!IsValid(value))
                throw new ArgumentException(
                    "Invalid shipping address.", nameof(value));

            Value = value!;
        }
    }
}