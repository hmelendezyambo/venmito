using Microsoft.AspNetCore.Mvc;
using venmito.Classes;
using venmito.Helpers;
using venmito.Interfaces;
using venmito.Models.Transaction;

namespace venmito.Controllers;

public class TransactionController(IJsonService _jsonService, IHtmlSanitizerHelper _htmlSanitizerHelper) : Controller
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

    public async Task<IActionResult> GetTransactions(string term, int page = 1, int rowsPerPage = 10, string sortColumn = "storeName", string sortOrder = "asc", int? itemsQuantityFrom = null, int? itemsQuantityTo = null, DateTime? dateFrom = null, DateTime? dateTo = null)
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
            itemsQuantityFrom = itemsQuantityFrom.HasValue ? _htmlSanitizerHelper.Sanitize(itemsQuantityFrom.Value) : null;
            itemsQuantityTo = itemsQuantityTo.HasValue ? _htmlSanitizerHelper.Sanitize(itemsQuantityTo.Value) : null;

            var transactionsQuery = _jsonService.GetTransactions();

            // Text search filter
            if (!string.IsNullOrWhiteSpace(term))
            {
                transactionsQuery = transactionsQuery
                    .Where(x =>
                        x.StoreName.ToLower().Contains(term.ToLower()) ||
                        (x.Person is not null && x.Person.FullName.ToLower().Contains(term.ToLower())) ||
                        (x.Person is not null && x.Person.Email.ToLower().Contains(term.Replace("-", "").ToLower())))
                    .ToList();
            }

            // Created date range filter
            if (dateFrom.HasValue)
            {
                transactionsQuery = transactionsQuery
                    .Where(x => x.Date.Date >= dateFrom.Value.Date)
                    .ToList();
            }

            if (dateTo.HasValue)
            {
                transactionsQuery = transactionsQuery
                    .Where(x => x.Date.Date <= dateTo.Value.Date)
                    .ToList();
            }

            if (itemsQuantityFrom.HasValue)
            {
                transactionsQuery = transactionsQuery
                    .Where(x => x.Items.Count >= itemsQuantityFrom.Value)
                    .ToList();
            }

            if (itemsQuantityTo.HasValue)
            {
                transactionsQuery = transactionsQuery
                    .Where(x => x.Items.Count <= itemsQuantityTo.Value)
                    .ToList();
            }


            // Sorting
            switch (sortColumn)
            {
                case "storeName":
                    transactionsQuery = sortOrder == "asc" ? transactionsQuery.OrderBy(o => o.StoreName.ToLower().Trim()).ToList() : transactionsQuery.OrderByDescending(o => o.StoreName.ToLower().Trim()).ToList();
                    break;
                case "clientEmail":
                    transactionsQuery = sortOrder == "asc" ? transactionsQuery.OrderBy(o => o.Person.Email.ToLower().Trim()).ToList() : transactionsQuery.OrderByDescending(o => o.Person.Email.ToLower().Trim()).ToList();
                    break;
                case "clientPhoneNumber":
                    transactionsQuery = sortOrder == "asc" ? transactionsQuery.OrderBy(o => o.Person.PhoneNumber).ToList() : transactionsQuery.OrderByDescending(o => o.Person.PhoneNumber).ToList();
                    break;
                case "date":
                    transactionsQuery = sortOrder == "asc" ? transactionsQuery.OrderBy(o => o.Date).ToList() : transactionsQuery.OrderByDescending(o => o.Date).ToList();
                    break;
                case "itemsQuantity":
                    transactionsQuery = sortOrder == "asc" ? transactionsQuery.OrderBy(o => o.Items.Count).ToList() : transactionsQuery.OrderByDescending(o => o.Items.Count).ToList();
                    break;
                default:
                    transactionsQuery = transactionsQuery.OrderByDescending(o => o.Date).ToList();
                    break;
            }

            var totalRecords = transactionsQuery.Count;
            var totalPages = (int)Math.Ceiling(totalRecords / (double)rowsPerPage);
            var transactions = transactionsQuery
                .Skip((page - 1) * rowsPerPage)
                .Take(rowsPerPage)
                .Select(x => new
                {
                    x.Id,
                    x.StoreName,
                    ClientEmail = x.Person.Email,
                    ClientPhoneNumber = GlobalHelper.FormatPhoneNumber(x.Person.PhoneNumber),
                    Date = x.Date.ToString("MM/dd/yyyy"),
                    ItemsQuantity = x.Items.Count
                })
                .ToList();

            return Json(new { items = transactions, totalRecords, totalPages });
        }
        catch (Exception ex)
        {
            return Json(new { items = new List<Transaction>(), totalRecords = 0, totalPages = 0 });
        }
    }

    public IActionResult GetTransactionItems(int id)
    {
        try
        {
            id = _htmlSanitizerHelper.Sanitize(id);

            var transaction = _jsonService.GetTransactions().FirstOrDefault(x => x.Id == id);

            if (transaction is null)
                return Json(new { items = new List<object>(), storeName = "", date = "", grandTotal = 0 });

            var items = transaction.Items.Select(x => new
            {
                x.Name,
                x.Quantity,
                PricePerItem = x.PricePerItem,
                Total = x.Price
            }).ToList();

            return Json(new
            {
                items,
                storeName = transaction.StoreName,
                date = transaction.Date.ToString("MM/dd/yyyy"),
                grandTotal = transaction.Items.Sum(x => x.Price)
            });
        }
        catch (Exception ex)
        {
            return Json(new { items = new List<object>(), storeName = "", date = "", grandTotal = 0 });
        }
    }
}