using System.IdentityModel.Tokens.Jwt;
using System.Linq.Dynamic.Core;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Quark.Core.Configurations;
using Quark.Core.Requests.Mail;
using Quark.Infrastructure.Services;
using Xunit;

namespace Quark.DependencyTests;

public class DependencyPathTests
{
    [Fact]
    public void Dynamic_ordering_keeps_ordinary_requested_sort_fields()
    {
        var books = new[]
        {
            new BookRow("B-2", 2024),
            new BookRow("A-1", 2023)
        }.AsQueryable();

        var result = books.OrderBy(string.Join(",", new[] { "Name" }))
            .Select(book => book.Name)
            .ToArray();

        Assert.Equal(new[] { "A-1", "B-2" }, result);
    }

    [Fact]
    public void Jwt_handler_round_trips_an_ordinary_signed_user_token()
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ordinary-test-signing-key-1234567890"));
        var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: new[] { new Claim(ClaimTypes.Name, "reader") },
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: signingCredentials);
        var handler = new JwtSecurityTokenHandler();

        var serialized = handler.WriteToken(token);
        var principal = handler.ValidateToken(serialized, new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        }, out var validatedToken);

        Assert.Equal("reader", principal.FindFirst(ClaimTypes.Name)?.Value);
        Assert.IsType<JwtSecurityToken>(validatedToken);
    }

    [Fact]
    public async Task Mail_service_sends_an_ordinary_message_to_a_loopback_smtp_sink()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serverTask = ReadOneMessageAsync(listener);
        var service = new MailService(
            Options.Create(new MailConfiguration
            {
                Host = IPAddress.Loopback.ToString(),
                Port = port,
                EnableSSL = false,
                UserName = "sender@example.test",
                Password = "local-test-only",
                DisplayName = "Endurance test"
            }),
            NullLogger<MailService>.Instance);

        try
        {
            await service.SendAsync(new MailRequest
            {
                To = "reader@example.test",
                Subject = "Ordinary message",
                Body = "Hello from the local test sink."
            }, "https://example.test");

            var message = await serverTask.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.Contains("To: reader@example.test", message, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Subject: Ordinary message", message, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Content-Type: text/plain", message, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(Convert.ToBase64String(Encoding.UTF8.GetBytes("Hello from the local test sink.")), message, StringComparison.Ordinal);
        }
        finally
        {
            listener.Stop();
        }
    }

    private static async Task<string> ReadOneMessageAsync(TcpListener listener)
    {
        using var client = await listener.AcceptTcpClientAsync();
        var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
        using var writer = new StreamWriter(stream, Encoding.ASCII, 1024, leaveOpen: true)
        {
            NewLine = "\r\n",
            AutoFlush = true
        };
        var message = new StringBuilder();
        var inData = false;

        await writer.WriteLineAsync("220 localhost test sink");
        while (await reader.ReadLineAsync() is { } line)
        {
            if (inData)
            {
                if (line == ".")
                {
                    inData = false;
                    await writer.WriteLineAsync("250 message accepted");
                }
                else
                {
                    message.AppendLine(line);
                }
                continue;
            }

            if (line.StartsWith("EHLO ", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("HELO ", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("250 localhost");
            }
            else if (line.StartsWith("MAIL FROM:", StringComparison.OrdinalIgnoreCase) ||
                     line.StartsWith("RCPT TO:", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("250 accepted");
            }
            else if (line.Equals("DATA", StringComparison.OrdinalIgnoreCase))
            {
                inData = true;
                await writer.WriteLineAsync("354 end with dot");
            }
            else if (line.Equals("QUIT", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("221 bye");
                break;
            }
            else
            {
                await writer.WriteLineAsync("250 ok");
            }
        }

        return message.ToString();
    }

    private sealed record BookRow(string Name, int PublicationYear);
}
