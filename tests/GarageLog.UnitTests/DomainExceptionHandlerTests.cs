using System.Text;
using System.Text.Json;
using GarageLog.Domain;
using GarageLog.ServiceDefaults;
using Microsoft.AspNetCore.Http;

namespace GarageLog.UnitTests;

public sealed class DomainExceptionHandlerTests
{
    [Fact]
    public async Task HandlesDomainExceptionAsJson500WithMessage()
    {
        var responseBody = new MemoryStream();
        var context = new DefaultHttpContext
        {
            Response =
            {
                Body = responseBody
            }
        };
        var handler = new Extensions.GarageLogExceptionHandler();

        var handled = await handler.TryHandleAsync(
            context,
            new DomainException("Mileage cannot decrease."),
            CancellationToken.None);

        responseBody.Position = 0;
        var body = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(responseBody);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal("application/json", context.Response.ContentType);
        Assert.NotNull(body);
        Assert.Equal("Mileage cannot decrease.", body["message"]);
    }

    [Fact]
    public async Task DoesNotHandleNonDomainException()
    {
        var context = new DefaultHttpContext();
        var handler = new Extensions.GarageLogExceptionHandler();

        var handled = await handler.TryHandleAsync(
            context,
            new InvalidOperationException("Unexpected failure."),
            CancellationToken.None);

        Assert.False(handled);
    }
}
