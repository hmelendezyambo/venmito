using Microsoft.AspNetCore.Mvc;
using venmito.Classes;
using venmito.Helpers;
using venmito.Interfaces;
using venmito.Models.Promotion;

namespace venmito.Controllers;

public class PromotionController(IJsonService _jsonService, IHtmlSanitizerHelper _htmlSanitizerHelper) : Controller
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

    public async Task<IActionResult> GetPromotions(string term, int page = 1, int rowsPerPage = 10, string sortColumn = "brand", string sortOrder = "asc", DateTime? dateFrom = null, DateTime? dateTo = null, bool? hasResponded = null)
    {
        try
        {
            term = _htmlSanitizerHelper.Sanitize(term);
            page = _htmlSanitizerHelper.Sanitize(page);
            rowsPerPage = _htmlSanitizerHelper.Sanitize(rowsPerPage);
            sortColumn = _htmlSanitizerHelper.Sanitize(sortColumn);
            sortOrder = _htmlSanitizerHelper.Sanitize(sortOrder);
            dateFrom = dateFrom.HasValue ? _htmlSanitizerHelper.Sanitize(dateFrom.Value) : null;
            dateTo = dateTo.HasValue ? _htmlSanitizerHelper.Sanitize(dateTo.Value) : null;
            hasResponded = hasResponded.HasValue ? _htmlSanitizerHelper.Sanitize(hasResponded.Value) : null;

            var promotionsQuery = _jsonService.GetPromotions();

            // Text search filter
            if (!string.IsNullOrWhiteSpace(term))
            {
                promotionsQuery = promotionsQuery
                    .Where(x =>
                        x.Brand.ToLower().Contains(term.ToLower()) ||
                        x.Person.FullName.ToLower().Contains(term.ToLower()) ||
                        x.Person.Email.ToLower().Contains(term.Replace("-", "").ToLower()))
                    .ToList();
            }

            // Created date range filter
            if (dateFrom.HasValue)
            {
                promotionsQuery = promotionsQuery
                    .Where(x => x.Date.HasValue && x.Date.Value.Date >= dateFrom.Value.Date)
                    .ToList();
            }

            if (dateTo.HasValue)
            {
                promotionsQuery = promotionsQuery
                    .Where(x => x.Date.HasValue && x.Date.Value.Date <= dateTo.Value.Date)
                    .ToList();
            }

            // IsDisabled filter
            if (hasResponded.HasValue)
            {
                promotionsQuery = promotionsQuery.Where(x => x.Responded == hasResponded.Value).ToList();
            }


            // Sorting
            switch (sortColumn)
            {
                case "brand":
                    promotionsQuery = sortOrder == "asc" ? promotionsQuery.OrderBy(o => o.Brand.ToLower().Trim()).ToList() : promotionsQuery.OrderByDescending(o => o.Brand.ToLower().Trim()).ToList();
                    break;
                case "clientEmail":
                    promotionsQuery = sortOrder == "asc" ? promotionsQuery.OrderBy(o => o.Person.Email.ToLower().Trim()).ToList() : promotionsQuery.OrderByDescending(o => o.Person.Email.ToLower().Trim()).ToList();
                    break;
                case "clientPhoneNumber":
                    promotionsQuery = sortOrder == "asc" ? promotionsQuery.OrderBy(o => o.Person.PhoneNumber).ToList() : promotionsQuery.OrderByDescending(o => o.Person.PhoneNumber).ToList();
                    break;
                case "responded":
                    promotionsQuery = sortOrder == "asc" ? promotionsQuery.OrderBy(o => o.Responded).ToList() : promotionsQuery.OrderByDescending(o => o.Responded).ToList();
                    break;
                case "date":
                    promotionsQuery = sortOrder == "asc" ? promotionsQuery.OrderBy(o => o.Date).ToList() : promotionsQuery.OrderByDescending(o => o.Date).ToList();
                    break;
                default:
                    promotionsQuery = promotionsQuery.OrderByDescending(o => o.Date).ToList();
                    break;
            }

            var totalRecords = promotionsQuery.Count;
            var totalPages = (int)Math.Ceiling(totalRecords / (double)rowsPerPage);
            var promotions = promotionsQuery
                .Skip((page - 1) * rowsPerPage)
                .Take(rowsPerPage)
                .Select(x => new
                {
                    x.Id,
                    x.Brand,
                    ClientEmail = x.Person.Email,
                    ClientPhoneNumber = GlobalHelper.FormatPhoneNumber(x.Person.PhoneNumber),
                    Responded = x.Responded ? "Yes" : "No",
                    Date = x.Date.HasValue ? x.Date.Value.ToString("yyyy-MM-dd") : string.Empty
                })
                .ToList();

            return Json(new { items = promotions, totalRecords, totalPages });
        }
        catch (Exception ex)
        {
            return Json(new { items = new List<Promotion>(), totalRecords = 0, totalPages = 0 });
        }
    }
}