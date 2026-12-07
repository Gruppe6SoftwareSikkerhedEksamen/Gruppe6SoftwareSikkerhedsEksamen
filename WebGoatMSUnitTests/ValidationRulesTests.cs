using WebGoatCore.Validation;

namespace WebGoatMSUnitTests;

[TestClass]
[TestCategory("ShippingAddress")]
public sealed class ValidationRulesTests
{
    [TestMethod]
    public void IsRequiredText_WithValidAddress_ReturnsTrue()
    {
        bool isValid = ValidationRules.IsRequiredText("Exam Street 12", 60);

        Assert.IsTrue(isValid);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void IsRequiredText_WithMissingOrWhitespaceAddress_ReturnsFalse(string? input)
    {
        // The reusable rule reports validity; the domain constructor decides to throw.
        bool isValid = ValidationRules.IsRequiredText(input, 60);

        Assert.IsFalse(isValid);
    }

    [TestMethod]
    [DataRow(59, true)]
    [DataRow(60, true)]
    [DataRow(61, false)]
    public void IsRequiredText_AtAddressLengthBoundary_ReturnsExpectedResult(int length, bool expected)
    {
        var input = new string('A', length);

        bool isValid = ValidationRules.IsRequiredText(input, 60);

        Assert.AreEqual(expected, isValid);
    }

    [TestMethod]
    [DataRow(4, false)]
    [DataRow(5, true)]
    public void IsRequiredText_UsesTheSuppliedMaximumLength(int maximumLength, bool expected)
    {
        // Reusability: the same five-character value is checked against different limits.
        bool isValid = ValidationRules.IsRequiredText("ABCDE", maximumLength);

        Assert.AreEqual(expected, isValid);
    }
}
