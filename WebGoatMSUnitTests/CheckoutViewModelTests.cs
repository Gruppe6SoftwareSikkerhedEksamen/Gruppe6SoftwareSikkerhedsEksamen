using System.ComponentModel.DataAnnotations;
using WebGoatCore.ViewModels;

namespace WebGoatMSUnitTests;

[TestClass]
public sealed class CheckoutViewModelTests
{
    [TestMethod]
    public void ValidCheckout_PassesDataAnnotationValidation()
    {
        // Arrange
        var model = CreateValidModel();
        var errors = new List<ValidationResult>();

        // Act: direct unit tests must explicitly run the validation attributes.
        bool isValid = Validator.TryValidateObject(
            model, new ValidationContext(model), errors, validateAllProperties: true);

        // Assert
        Assert.IsTrue(isValid);
        Assert.AreEqual(0, errors.Count);
    }

    [TestMethod]
    [DataRow(nameof(CheckoutViewModel.ShipTarget))]
    [DataRow(nameof(CheckoutViewModel.Address))]
    [DataRow(nameof(CheckoutViewModel.City))]
    [DataRow(nameof(CheckoutViewModel.Region))]
    [DataRow(nameof(CheckoutViewModel.PostalCode))]
    [DataRow(nameof(CheckoutViewModel.Country))]
    [DataRow(nameof(CheckoutViewModel.CreditCard))]
    public void RequiredField_WhenMissingOrWhitespace_IsInvalid(string propertyName)
    {
        foreach (string? value in new string?[] { null, "", "   " })
        {
            bool isValid = ValidateProperty(propertyName, value);

            Assert.IsFalse(isValid, $"{propertyName} must reject null, empty and whitespace input.");
        }
    }

    [TestMethod]
    [DataRow(nameof(CheckoutViewModel.ShipTarget), 40)]
    [DataRow(nameof(CheckoutViewModel.Address), 60)]
    [DataRow(nameof(CheckoutViewModel.City), 15)]
    [DataRow(nameof(CheckoutViewModel.Region), 15)]
    [DataRow(nameof(CheckoutViewModel.PostalCode), 10)]
    [DataRow(nameof(CheckoutViewModel.Country), 15)]
    public void ShippingField_AtMaximumLength_IsValid(string propertyName, int maximumLength)
    {
        var value = new string('A', maximumLength);

        bool isValid = ValidateProperty(propertyName, value);

        Assert.IsTrue(isValid, $"{propertyName} must allow exactly {maximumLength} characters.");
    }

    [TestMethod]
    [DataRow(nameof(CheckoutViewModel.ShipTarget), 40)]
    [DataRow(nameof(CheckoutViewModel.Address), 60)]
    [DataRow(nameof(CheckoutViewModel.City), 15)]
    [DataRow(nameof(CheckoutViewModel.Region), 15)]
    [DataRow(nameof(CheckoutViewModel.PostalCode), 10)]
    [DataRow(nameof(CheckoutViewModel.Country), 15)]
    public void ShippingField_AboveMaximumLength_IsInvalid(string propertyName, int maximumLength)
    {
        var value = new string('A', maximumLength + 1);

        bool isValid = ValidateProperty(propertyName, value);

        Assert.IsFalse(isValid, $"{propertyName} must reject more than {maximumLength} characters.");
    }

    [TestMethod]
    public void ShipTarget_WithApostropheAndDanishLetters_IsValid()
    {
        bool isValid = ValidateProperty(nameof(CheckoutViewModel.ShipTarget), "Søren O'Neill");

        Assert.IsTrue(isValid, "Legitimate names must not be rejected as an injection defence.");
    }

    [TestMethod]
    public void RememberCreditCard_WhenFalse_IsValid()
    {
        bool isValid = ValidateProperty(nameof(CheckoutViewModel.RememberCreditCard), false);

        Assert.IsTrue(isValid, "The customer must be allowed to decline remembering the card.");
    }

    // These values are deliberately ordinary and do not depend on a database or session.
    // Display collections are omitted: TryValidateObject checks explicit annotations,
    // not MVC's implicit required rules for non-nullable reference properties.
    internal static CheckoutViewModel CreateValidModel() => new()
    {
        ShipTarget = "Søren O'Neill",
        Address = "Exam Street 12",
        City = "Odense",
        Region = "Syddanmark",
        PostalCode = "5000",
        Country = "Denmark",
        ShippingMethod = 1,
        CreditCard = "4111111111111111", // Test number only.
        ExpirationMonth = 12,
        ExpirationYear = DateTime.Today.Year + 1,
        RememberCreditCard = false
    };

    private static bool ValidateProperty(string propertyName, object? value)
    {
        var model = CreateValidModel();
        var context = new ValidationContext(model) { MemberName = propertyName };

        return Validator.TryValidateProperty(value, context, new List<ValidationResult>());
    }
}
