using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using WebGoatCore.Controllers;
using WebGoatCore.ViewModels;

namespace WebGoatMSUnitTests;

[TestClass]
public sealed class CheckoutControllerTests
{
    [TestMethod]
    public void CheckoutPost_InvalidModelState_ReturnsBadRequestBeforeUsingDependencies()
    {
        // Arrange: this branch must return before accessing session, files or repositories.
        // Leaving those dependencies unavailable makes accidental access fail the test.
        using var controller = new CheckoutController(
            userManager: null!,
            customerRepository: null!,
            hostEnvironment: new TestHostEnvironment(),
            configuration: new ConfigurationBuilder().Build(),
            shipperRepository: null!,
            orderRepository: null!);

        // Calling an action directly does not run MVC model validation.
        controller.ModelState.AddModelError(nameof(CheckoutViewModel.ShipTarget), "Name is required.");

        // Act
        IActionResult result = controller.Checkout(new CheckoutViewModel());

        // Assert
        var badRequest = Assert.IsInstanceOfType<BadRequestResult>(result);
        Assert.AreEqual(400, badRequest.StatusCode);
    }

    // The following tests check security CONFIGURATION, not HTTP enforcement.
    // Filters and request limits need integration tests to verify their runtime behavior.
    [TestMethod]
    public void Controller_RequiresAuthorization_WithoutAnonymousActions()
    {
        var controllerType = typeof(CheckoutController);

        Assert.IsNotNull(controllerType.GetCustomAttribute<AuthorizeAttribute>());
        Assert.IsNull(controllerType.GetCustomAttribute<AllowAnonymousAttribute>());
        foreach (var method in controllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            Assert.IsNull(method.GetCustomAttribute<AllowAnonymousAttribute>(),
                $"{method.Name} must not bypass checkout authorization.");
        }
    }

    [TestMethod]
    public void CheckoutPost_DeclaresPostAndAntiForgeryValidation()
    {
        MethodInfo action = GetCheckoutPost();

        Assert.IsNotNull(action.GetCustomAttribute<HttpPostAttribute>());
        Assert.IsNotNull(action.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        Assert.IsNull(action.GetCustomAttribute<IgnoreAntiforgeryTokenAttribute>());
    }

    [TestMethod]
    public void CheckoutPost_ConfiguresAnEightKiBRequestLimit()
    {
        var limit = GetCheckoutPost().GetCustomAttribute<RequestSizeLimitAttribute>();

        Assert.IsNotNull(limit);
        Assert.AreEqual(8192L, ((IRequestSizeLimitMetadata)limit).MaxRequestBodySize);
    }

    [TestMethod]
    public void CheckoutPost_ConfiguresFormValueLengthAndCountLimits()
    {
        var limits = GetCheckoutPost().GetCustomAttribute<RequestFormLimitsAttribute>();

        Assert.IsNotNull(limits);
        Assert.AreEqual(1024, limits.ValueLengthLimit);
        Assert.AreEqual(32, limits.ValueCountLimit);
    }

    private static MethodInfo GetCheckoutPost() => typeof(CheckoutController).GetMethod(
        nameof(CheckoutController.Checkout), new[] { typeof(CheckoutViewModel) })!;

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "WebGoatMSUnitTests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
