using WebGoatCore.Models;

namespace WebGoatMSUnitTests;

[TestClass]
[TestCategory("ShippingAddress")]
public sealed class ShippingAddressTests
{
    [TestMethod]
    public void Constructor_WithValidAddress_Succeeds()
    {
        // Arrange
        const string input = "Exam Street 12";

        // Act: the constructor validates before an instance is returned.
        var address = new ShippingAddress(input);

        // Assert
        Assert.AreEqual(input, address.Value);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_WithMissingOrWhitespaceAddress_ThrowsArgumentException(string? input)
    {
        Assert.ThrowsExactly<ArgumentException>(() => new ShippingAddress(input));
    }

    [TestMethod]
    [DataRow(59)]
    [DataRow(60)]
    public void Constructor_WithAddressWithinLengthBoundary_Succeeds(int length)
    {
        // Fixed lengths express the requirement independently of the production constant.
        var input = new string('A', length);

        var address = new ShippingAddress(input);

        Assert.AreEqual(input, address.Value);
    }

    [TestMethod]
    public void Constructor_With61Characters_ThrowsArgumentException()
    {
        var input = new string('A', 61);

        Assert.ThrowsExactly<ArgumentException>(() => new ShippingAddress(input));
    }

    [TestMethod]
    public void Value_HasNoSetter()
    {
        var property = typeof(ShippingAddress).GetProperty(nameof(ShippingAddress.Value));

        Assert.IsNotNull(property);
        // Include non-public accessors: even a private or init setter would fail this check.
        Assert.IsNull(property.GetSetMethod(nonPublic: true));
    }

    [TestMethod]
    public void Value_RetainsOriginalValueAfterAnotherAddressIsConstructed()
    {
        const string originalValue = "Exam Street 12";
        var originalAddress = new ShippingAddress(originalValue);

        var anotherAddress = new ShippingAddress("Other Street 34");

        Assert.AreEqual(originalValue, originalAddress.Value);
        Assert.AreEqual("Other Street 34", anotherAddress.Value);
        // Together with the no-setter test, this demonstrates an immutable instance value.
    }
}
