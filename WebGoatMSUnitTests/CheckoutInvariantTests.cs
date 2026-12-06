using System.ComponentModel.DataAnnotations;
using WebGoatCore.ViewModels;

namespace WebGoatMSUnitTests;

// These tests demonstrate what input annotations do and do not guarantee.
// The input DTO may remain mutable after domain primitives are introduced.
// Add invariant tests for those primitives; update the missing-rule tests
// when their input validation rules are implemented.
[TestClass]
[TestCategory("CurrentLimitations")]
public sealed class CheckoutInvariantTests
{
    [TestMethod]
    public void Constructor_CurrentlyAllowsAnInvalidModel()
    {
        var model = new CheckoutViewModel();
        var errors = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            model, new ValidationContext(model), errors, validateAllProperties: true);

        Assert.IsFalse(isValid);
        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(model.ShipTarget))));
        // The object already exists despite missing required input.
        Assert.IsNull(model.ShipTarget);
    }

    [TestMethod]
    public void ValidModel_CanBeMutatedIntoAnInvalidState()
    {
        var model = CheckoutViewModelTests.CreateValidModel();
        var errors = new List<ValidationResult>();
        Assert.IsTrue(Validator.TryValidateObject(
            model, new ValidationContext(model), errors, validateAllProperties: true));

        // StringLength does not execute when the property setter is called.
        model.ShipTarget = new string('A', 41);
        bool isValidAfterMutation = Validator.TryValidateObject(
            model, new ValidationContext(model), errors, validateAllProperties: true);

        Assert.AreEqual(41, model.ShipTarget.Length);
        Assert.IsFalse(isValidAfterMutation);
        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(model.ShipTarget))));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(13)]
    public void InvalidExpirationMonth_IsCurrentlyAcceptedByAnnotations(int month)
    {
        var model = CheckoutViewModelTests.CreateValidModel();
        model.ExpirationMonth = month;

        bool isValid = Validator.TryValidateObject(
            model, new ValidationContext(model), new List<ValidationResult>(), validateAllProperties: true);

        // Required on int does not enforce the calendar range 1..12.
        Assert.IsTrue(isValid, "This documents the missing month range, not a valid expiry.");
    }

    [TestMethod]
    public void ZeroShippingMethod_IsCurrentlyAcceptedByAnnotations()
    {
        var model = CheckoutViewModelTests.CreateValidModel();
        model.ShippingMethod = 0;

        bool isValid = Validator.TryValidateObject(
            model, new ValidationContext(model), new List<ValidationResult>(), validateAllProperties: true);

        Assert.IsTrue(isValid, "Required on int does not prove a shipper exists.");
    }

    [TestMethod]
    public void NonCardText_IsCurrentlyAcceptedByAnnotations()
    {
        var model = CheckoutViewModelTests.CreateValidModel();
        model.CreditCard = "not a card number";

        bool isValid = Validator.TryValidateObject(
            model, new ValidationContext(model), new List<ValidationResult>(), validateAllProperties: true);

        // DataType describes display metadata; it is not CreditCardAttribute.
        // This does not claim that the controller's later card check accepts this value.
        Assert.IsTrue(isValid, "The view model itself does not validate the card format.");
    }
}
