using Microsoft.AspNetCore.Mvc;
using venmito.Classes;
using venmito.Helpers;
using venmito.Interfaces;
using venmito.Models.People;

namespace venmito.Controllers;

public class PeopleController(IJsonService _jsonService, IHtmlSanitizerHelper _htmlSanitizerHelper) : Controller
{
    public IActionResult List()
    {
        try
        {
            return View(new ListViewModel());
        }
        catch (Exception ex)
        {
            return View(new ListViewModel());
        }
    }

    public async Task<IActionResult> GetPeople(string term, int page = 1, int rowsPerPage = 10, string sortColumn = "name", string sortOrder = "asc")
    {
        try
        {
            term = _htmlSanitizerHelper.Sanitize(term);
            page = _htmlSanitizerHelper.Sanitize(page);
            rowsPerPage = _htmlSanitizerHelper.Sanitize(rowsPerPage);
            sortColumn = _htmlSanitizerHelper.Sanitize(sortColumn);
            sortOrder = _htmlSanitizerHelper.Sanitize(sortOrder);

            var peopleQuery = _jsonService.GetPeople();

            // Text search filter
            if (!string.IsNullOrWhiteSpace(term))
            {
                peopleQuery = peopleQuery
                    .Where(x =>
                        x.FullName.ToLower().Contains(term.ToLower()) ||
                        x.Email.ToLower().Contains(term.ToLower()) ||
                        x.PhoneNumber.ToLower().Contains(term.Replace("-", "").ToLower()))
                    .ToList();
            }

            // Sorting
            switch (sortColumn)
            {
                case "name":
                    peopleQuery = sortOrder == "asc" ? peopleQuery.OrderBy(o => o.FullName.ToLower().Trim()).ToList() : peopleQuery.OrderByDescending(o => o.FullName.ToLower().Trim()).ToList();
                    break;
                case "email":
                    peopleQuery = sortOrder == "asc" ? peopleQuery.OrderBy(o => o.Email.ToLower().Trim()).ToList() : peopleQuery.OrderByDescending(o => o.Email.ToLower().Trim()).ToList();
                    break;
                case "phoneNumber":
                    peopleQuery = sortOrder == "asc" ? peopleQuery.OrderBy(o => o.PhoneNumber).ToList() : peopleQuery.OrderByDescending(o => o.PhoneNumber).ToList();
                    break;
                case "dateOfBirth":
                    peopleQuery = sortOrder == "asc" ? peopleQuery.OrderBy(o => o.DateOfBirth).ToList() : peopleQuery.OrderByDescending(o => o.DateOfBirth).ToList();
                    break;
                case "city":
                    peopleQuery = sortOrder == "asc" ? peopleQuery.OrderBy(o => o.City).ToList() : peopleQuery.OrderByDescending(o => o.City).ToList();
                    break;
                case "country":
                    peopleQuery = sortOrder == "asc" ? peopleQuery.OrderBy(o => o.Country).ToList() : peopleQuery.OrderByDescending(o => o.Country).ToList();
                    break;
                default:
                    peopleQuery = peopleQuery.OrderBy(o => o.FullName).ToList();
                    break;
            }

            var totalRecords = peopleQuery.Count;
            var totalPages = (int)Math.Ceiling(totalRecords / (double)rowsPerPage);
            var people = peopleQuery
                .Skip((page - 1) * rowsPerPage)
                .Take(rowsPerPage)
                .Select(x => new
                {
                    x.Id,
                    Name = x.FullName,
                    x.Email,
                    PhoneNumber = GlobalHelper.FormatPhoneNumber(x.PhoneNumber),
                    DateOfBirth = x.DateOfBirth.ToString("MM/dd/yyyy"),
                    x.City, 
                    x.Country
                })
                .ToList();

            return Json(new { items = people, totalRecords, totalPages });
        }
        catch (Exception ex)
        {
            return Json(new { items = new List<Person>(), totalRecords = 0, totalPages = 0 });
        }
    }

    public IActionResult GetPersonDetails(int id)
    {
        try
        {
            var promotions = _jsonService.GetPromotions()
                .Where(p => p.Person?.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Brand,
                    p.Responded,
                    Date = p.Date.HasValue ? p.Date.Value.ToString("MM/dd/yyyy") : "-"
                }).ToList();

            var transactions = _jsonService.GetTransactions()
                .Where(t => t.Person?.Id == id)
                .Select(t => new
                {
                    t.Id,
                    t.StoreName,
                    Total = t.Items.Sum(i => i.Price),
                    ItemCount = t.Items.Sum(i => i.Quantity),
                    Date = t.Date.ToString("MM/dd/yyyy")
                }).ToList();

            var transfers = _jsonService.GetTransfers();

            var transfersReceived = transfers
                .Where(t => t.Recipient?.Id == id && t.IsTransferValid)
                .Select(t => new
                {
                    From = t.Sender?.FullName ?? "-",
                    t.Amount,
                    Date = t.Date.HasValue ? t.Date.Value.ToString("MM/dd/yyyy") : "-"
                }).ToList();

            var transfersSent = transfers
                .Where(t => t.Sender?.Id == id && t.IsTransferValid)
                .Select(t => new
                {
                    To = t.Recipient?.FullName ?? "-",
                    t.Amount,
                    Date = t.Date.HasValue ? t.Date.Value.ToString("MM/dd/yyyy") : "-"
                }).ToList();

            return Json(new { promotions, transactions, transfersReceived, transfersSent });
        }
        catch (Exception ex)
        {
            return Json(new { promotions = new List<object>(), transactions = new List<object>(), transfersReceived = new List<object>(), transfersSent = new List<object>() });
        }
    }
}