using AwesomeAssertions;
using Reqnroll;
using WebShop.Tests.Pages;

namespace WebShop.Tests.StepDefinitions;

[Binding]
public sealed class AccountSteps(LoginPage login)
{
    [Given("que el cliente está en la página de inicio de sesión")]
    public void GivenTheCustomerIsOnTheLoginPage() => login.Open();

    [When("inicia sesión con un correo que no está registrado")]
    public void WhenLoggingInWithUnknownEmail() =>
        login.LogIn($"no-registrado-{Guid.NewGuid():N}@example.com", Guid.NewGuid().ToString("N"));

    [Then("ve el error {string}")]
    public void ThenSeesTheError(string message) => login.ErrorMessage.Should().Be(message);
}
