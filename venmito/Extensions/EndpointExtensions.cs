using venmito.Interfaces;

namespace venmito.Extensions;

public static class EndpointExtensions
{
    public static void MapVenmitoApi(this WebApplication app)
    {
        app.MapGet("/api/venmito", (IJsonService jsonService) =>
        {
            var data = new
            {
                People = jsonService.GetPeople(),
                Promotions = jsonService.GetPromotions(),
                Transactions = jsonService.GetTransactions(),
                Transfers = jsonService.GetTransfers()
            };

            return Results.Ok(data);
        });

        app.MapGet("/api/venmito/people", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetPeople());
        });

        app.MapGet("/api/venmito/promotions", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetPromotions());
        });

        app.MapGet("/api/venmito/transactions", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetTransactions());
        });

        app.MapGet("/api/venmito/transfers", (IJsonService jsonService) =>
        {
            return Results.Ok(jsonService.GetTransfers());
        });
    }
}
