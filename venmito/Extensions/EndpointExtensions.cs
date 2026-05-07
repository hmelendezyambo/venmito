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
        var api = app.MapGroup("/api/venmito")
            .AddEndpointFilter(async (context, next) =>
            {
                var result = await next(context);
                var headers = context.HttpContext.Response.Headers;
                // Security headers applied to every API response
                headers.Append("X-Content-Type-Options", "nosniff");           // Prevent MIME-type sniffing
                headers.Append("X-Frame-Options", "DENY");                     // Disallow embedding in iframes (clickjacking protection)
                headers.Append("Referrer-Policy", "no-referrer");              // Do not send referrer information
                headers.Append("Cache-Control", "no-store");                   // Prevent sensitive responses from being cached
                headers.Append("Permissions-Policy", "geolocation=(), microphone=()"); // Disable access to browser features
                headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains"); // Enforce HTTPS for 1 year
                return result;
            });

        api.MapPost("/authenticate", (AuthenticateRequest request, IConfiguration configuration) =>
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

        api.MapGet("/all", (IJsonService jsonService) =>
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

        api.MapGet("/people", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetPeople());
        }).RequireAuthorization();

        api.MapGet("/promotions", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetPromotions());
        }).RequireAuthorization();

        api.MapGet("/transactions", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetTransactions());
        }).RequireAuthorization();

        api.MapGet("/transfers", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetTransfers());
        }).RequireAuthorization();
    }
}