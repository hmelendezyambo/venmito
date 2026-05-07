using Microsoft.AspNetCore.Mvc;
using venmito.Interfaces;

namespace venmito.Controllers;

public class InsightsController(IJsonService _jsonService) : Controller
{
    public IActionResult Index(string entity = "stores")
    {
        ViewData["Title"] = "Insights";
        ViewData["Entity"] = entity;
        return View();
    }

    public IActionResult GetStoreInsights()
    {
        var transactions = _jsonService.GetTransactions();

        var storeRevenue = transactions
            .GroupBy(t => t.StoreName)
            .Select(g => new
            {
                store = g.Key,
                revenue = g.Sum(t => t.Items.Sum(i => i.Price)),
                transactionCount = g.Count()
            })
            .OrderByDescending(x => x.revenue)
            .Take(10)
            .ToList();

        var bestSellerItems = transactions
            .SelectMany(t => t.Items)
            .GroupBy(i => i.Name)
            .Select(g => new
            {
                item = g.Key,
                totalQuantity = g.Sum(i => i.Quantity),
                totalRevenue = g.Sum(i => i.Price)
            })
            .OrderByDescending(x => x.totalQuantity)
            .Take(10)
            .ToList();

        var monthlyRevenue = transactions
            .GroupBy(t => new { t.Date.Year, t.Date.Month })
            .Select(g => new
            {
                month = $"{g.Key.Year}-{g.Key.Month:D2}",
                revenue = g.Sum(t => t.Items.Sum(i => i.Price)),
                transactionCount = g.Count()
            })
            .OrderBy(x => x.month)
            .ToList();

        return Json(new { storeRevenue, bestSellerItems, monthlyRevenue });
    }

    public IActionResult GetPeopleInsights()
    {
        var people = _jsonService.GetPeople();
        var transactions = _jsonService.GetTransactions();

        var topSpenders = transactions
            .Where(t => t.Person != null)
            .GroupBy(t => t.Person.Email)
            .Select(g => new
            {
                email = g.Key,
                name = g.First().Person.FullName,
                totalSpent = g.Sum(t => t.Items.Sum(i => i.Price)),
                transactionCount = g.Count()
            })
            .OrderByDescending(x => x.totalSpent)
            .Take(10)
            .ToList();

        var deviceDist = people
            .Where(p => p.Devices != null)
            .SelectMany(p => p.Devices)
            .GroupBy(d => d.ToString())
            .Select(g => new { device = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .ToList();

        var topCities = people
            .Where(p => !string.IsNullOrEmpty(p.City))
            .GroupBy(p => p.City)
            .Select(g => new { city = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        return Json(new { topSpenders, deviceDist, topCities });
    }

    public IActionResult GetPromotionInsights()
    {
        var promotions = _jsonService.GetPromotions();

        var brandStats = promotions
            .GroupBy(p => p.Brand)
            .Select(g => new
            {
                brand = g.Key,
                total = g.Count(),
                responded = g.Count(p => p.Responded),
                notResponded = g.Count(p => !p.Responded),
                responseRate = Math.Round(g.Count(p => p.Responded) * 100.0 / g.Count(), 1)
            })
            .OrderByDescending(x => x.total)
            .Take(10)
            .ToList();

        var overallResponseRate = promotions.Count > 0
            ? Math.Round(promotions.Count(p => p.Responded) * 100.0 / promotions.Count, 1)
            : 0;

        var monthlyPromos = promotions
            .Where(p => p.Date.HasValue)
            .GroupBy(p => new { p.Date!.Value.Year, p.Date!.Value.Month })
            .Select(g => new
            {
                month = $"{g.Key.Year}-{g.Key.Month:D2}",
                total = g.Count(),
                responded = g.Count(p => p.Responded)
            })
            .OrderBy(x => x.month)
            .ToList();

        return Json(new { brandStats, monthlyPromos, overallResponseRate });
    }

    public IActionResult GetTransferInsights()
    {
        var transfers = _jsonService.GetTransfers();

        var topSenders = transfers
            .Where(t => t.Sender != null)
            .GroupBy(t => t.Sender.Email)
            .Select(g => new
            {
                email = g.Key,
                name = g.First().Sender.FullName,
                totalSent = g.Sum(t => t.Amount),
                transferCount = g.Count()
            })
            .OrderByDescending(x => x.totalSent)
            .Take(10)
            .ToList();

        var topRecipients = transfers
            .Where(t => t.Recipient != null)
            .GroupBy(t => t.Recipient.Email)
            .Select(g => new
            {
                email = g.Key,
                name = g.First().Recipient.FullName,
                totalReceived = g.Sum(t => t.Amount),
                transferCount = g.Count()
            })
            .OrderByDescending(x => x.totalReceived)
            .Take(10)
            .ToList();

        var monthlyVolume = transfers
            .Where(t => t.Date.HasValue)
            .GroupBy(t => new { t.Date!.Value.Year, t.Date!.Value.Month })
            .Select(g => new
            {
                month = $"{g.Key.Year}-{g.Key.Month:D2}",
                totalAmount = g.Sum(t => t.Amount),
                count = g.Count()
            })
            .OrderBy(x => x.month)
            .ToList();

        return Json(new { topSenders, topRecipients, monthlyVolume });
    }
}
