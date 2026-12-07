using WebGoatCore.Models;

namespace WebGoatMSUnitTests;

[TestClass]
public sealed class OrderInvariantTests
{
    [TestMethod]
    [TestCategory("InvariantEnforcement")]
    public void ShipAddress_WhenChangedToEmptyString_RejectsInvalidState()
    {
        // Arrange: start with an address validated by the domain primitive.
        var shippingAddress = new ShippingAddress("Exam Street 12");
        var order = new Order { ShipAddress = shippingAddress.Value };
        Assert.AreEqual(shippingAddress.Value, order.ShipAddress);

        // Act and assert: this SHOULD reject the invalid change.
        // Intentionally fails while Order.ShipAddress has an unrestricted setter.
        Assert.ThrowsExactly<ArgumentException>(() =>
        {
            order.ShipAddress = string.Empty;
        });

        // Rejection should also preserve the previously valid state.
        Assert.AreEqual(shippingAddress.Value, order.ShipAddress);
    }
}
