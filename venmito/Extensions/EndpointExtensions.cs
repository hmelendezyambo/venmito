using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using venmito.Classes;
using venmito.Constants;
using venmito.Interfaces;

namespace venmito.Extensions;

public static class EndpointExtensions
{
    public static void MapVenmitoApi(this WebApplication app)
    {
        app.MapPost("/api/venmito/authenticate", (AuthenticateRequest request, IConfiguration configuration) =>
        {
            try
            {
                var email = request.Email;

                ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

                if (!Regex.IsMatch(email, GlobalConstants.EMAIL_REGEX_PATTERN))
                    return Results.BadRequest(new { message = "Invalid email format." });

                var domain = email.Split('@')[1];

                var isAllowed = email.Equals(AuthConstants.ALLOWED_EMAIL, StringComparison.OrdinalIgnoreCase) || domain.Contains(AuthConstants.ALLOWED_DOMAIN, StringComparison.OrdinalIgnoreCase);

                if (!isAllowed)
                    return Results.Unauthorized();

                var secret = configuration[AuthConstants.JWT_SECRET_CONFIG_KEY];

                if (string.IsNullOrWhiteSpace(secret))
                    return Results.InternalServerError(new { message = "A key value is not configured." });

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: AuthConstants.JWT_ISSUER,
                    audience: AuthConstants.JWT_AUDIENCE,
                    claims: [new Claim(ClaimTypes.Email, email)],
                    expires: DateTime.UtcNow.AddHours(4),
                    signingCredentials: credentials);

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Results.Ok(new { token = tokenString });
            }
            catch (Exception ex)
            {
                return Results.InternalServerError(new { message = "An error occurred during authentication.", error = ex.Message });
            }
        });

        app.MapGet("/api/venmito/all", (IJsonService jsonService) =>
        {
            var data = new
            {
                People = jsonService.GetPeople(),
                Promotions = jsonService.GetPromotions(),
                Transactions = jsonService.GetTransactions(),
                Transfers = jsonService.GetTransfers()
            };

            return Results.Ok(data);
        }).RequireAuthorization();

        app.MapGet("/api/venmito/people", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetPeople());
        }).RequireAuthorization();

        app.MapGet("/api/venmito/promotions", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetPromotions());
        }).RequireAuthorization();

        app.MapGet("/api/venmito/transactions", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetTransactions());
        }).RequireAuthorization();

        app.MapGet("/api/venmito/transfers", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetTransfers());
        }).RequireAuthorization();
    }
}

