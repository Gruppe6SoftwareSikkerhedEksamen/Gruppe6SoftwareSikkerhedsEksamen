using System;
using WebGoatCore.Validation;

namespace WebGoatCore.Models
{
    public sealed class ShippingAddress
    {
        public const int MaxLength = 60;

        public string Value { get; }

        public ShippingAddress(string? value)
        {
            if (!ValidationRules.IsRequiredText(value, MaxLength))
            {
                throw new ArgumentException(
                    "Invalid shipping address.", nameof(value));
            }

            Value = value!;
        }
    }
}