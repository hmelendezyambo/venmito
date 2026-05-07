using Microsoft.AspNetCore.Mvc;
using venmito.Classes;
using venmito.Interfaces;
using venmito.Models.Transfer;

namespace venmito.Controllers;

public class TransferController(IJsonService _jsonService, IHtmlSanitizerHelper _htmlSanitizerHelper) : Controller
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

    public async Task<IActionResult> GetTransfers(string senderTerm, string recipientTerm, int page = 1, int rowsPerPage = 10, string sortColumn = "recipientName", string sortOrder = "asc", decimal? amountFrom = null, decimal? amountTo = null, DateTime? dateFrom = null, DateTime? dateTo = null)
    {
        try
        {
            senderTerm = _htmlSanitizerHelper.Sanitize(senderTerm);
            recipientTerm = _htmlSanitizerHelper.Sanitize(recipientTerm);
            page = _htmlSanitizerHelper.Sanitize(page);
            rowsPerPage = _htmlSanitizerHelper.Sanitize(rowsPerPage);
            sortColumn = _htmlSanitizerHelper.Sanitize(sortColumn);
            sortOrder = _htmlSanitizerHelper.Sanitize(sortOrder);
            dateFrom = dateFrom.HasValue ? _htmlSanitizerHelper.Sanitize(dateFrom.Value) : null;
            dateTo = dateTo.HasValue ? _htmlSanitizerHelper.Sanitize(dateTo.Value) : null;
            amountFrom = amountFrom.HasValue ? _htmlSanitizerHelper.Sanitize(amountFrom.Value) : null;
            amountTo = amountTo.HasValue ? _htmlSanitizerHelper.Sanitize(amountTo.Value) : null;

            var tranfersQuery = _jsonService.GetTransfers();
            tranfersQuery = tranfersQuery.Where(x => x.IsTransferValid).ToList();

            // Text search filter
            if (!string.IsNullOrWhiteSpace(senderTerm))
            {
                tranfersQuery = tranfersQuery
                    .Where(x => x.Sender is not null &&
                        (x.Sender.FullName.ToLower().Contains(senderTerm.ToLower()) ||
                        x.Sender.Email.ToLower().Contains(senderTerm.Replace("-", "").ToLower())))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(recipientTerm))
            {
                tranfersQuery = tranfersQuery
                    .Where(x => x.Recipient is not null &&
                        (x.Recipient.FullName.ToLower().Contains(recipientTerm.ToLower()) ||
                        x.Recipient.Email.ToLower().Contains(recipientTerm.Replace("-", "").ToLower())))
                    .ToList();
            }

            // Created date range filter
            if (dateFrom.HasValue)
            {
                tranfersQuery = tranfersQuery
                    .Where(x => x.Date.HasValue && x.Date.Value.Date >= dateFrom.Value.Date)
                    .ToList();
            }

            if (dateTo.HasValue)
            {
                tranfersQuery = tranfersQuery
                    .Where(x => x.Date.HasValue && x.Date.Value.Date <= dateTo.Value.Date)
                    .ToList();
            }

            if (amountFrom.HasValue)
            {
                tranfersQuery = tranfersQuery
                    .Where(x => x.Amount >= amountFrom.Value)
                    .ToList();
            }

            if (amountTo.HasValue)
            {
                tranfersQuery = tranfersQuery
                    .Where(x => x.Amount <= amountTo.Value)
                    .ToList();
            }


            // Sorting
            switch (sortColumn)
            {
                case "recipientName":
                    tranfersQuery = sortOrder == "asc" ? tranfersQuery.OrderBy(o => o.Recipient.FullName.ToLower().Trim()).ToList() : tranfersQuery.OrderByDescending(o => o.Recipient.FullName.ToLower().Trim()).ToList();
                    break;
                case "recipientEmail":
                    tranfersQuery = sortOrder == "asc" ? tranfersQuery.OrderBy(o => o.Recipient.Email.ToLower().Trim()).ToList() : tranfersQuery.OrderByDescending(o => o.Recipient.Email.ToLower().Trim()).ToList();
                    break;
                case "senderName":
                    tranfersQuery = sortOrder == "asc" ? tranfersQuery.OrderBy(o => o.Sender.FullName.ToLower().Trim()).ToList() : tranfersQuery.OrderByDescending(o => o.Sender.FullName.ToLower().Trim()).ToList();
                    break;
                case "senderEmail":
                    tranfersQuery = sortOrder == "asc" ? tranfersQuery.OrderBy(o => o.Sender.Email.ToLower().Trim()).ToList() : tranfersQuery.OrderByDescending(o => o.Sender.Email.ToLower().Trim()).ToList();
                    break;
                case "amount":
                    tranfersQuery = sortOrder == "asc" ? tranfersQuery.OrderBy(o => o.Amount).ToList() : tranfersQuery.OrderByDescending(o => o.Amount).ToList();
                    break;
                case "date":
                    tranfersQuery = sortOrder == "asc" ? tranfersQuery.OrderBy(o => o.Date).ToList() : tranfersQuery.OrderByDescending(o => o.Date).ToList();
                    break;
                default:
                    tranfersQuery = tranfersQuery.OrderByDescending(o => o.Date).ToList();
                    break;
            }

            var totalRecords = tranfersQuery.Count;
            var totalPages = (int)Math.Ceiling(totalRecords / (double)rowsPerPage);
            var transfers = tranfersQuery
                .Skip((page - 1) * rowsPerPage)
                .Take(rowsPerPage)
                .Select(x => new
                {
                    RecipientName = x.Recipient.FullName,
                    RecipientEmail = x.Recipient.Email,
                    SenderName = x.Sender.FullName,
                    SenderEmail = x.Sender.Email,
                    Amount = x.Amount.ToString("C"),
                    Date = x.Date.HasValue ? x.Date.Value.ToString("MM/dd/yyyy") : string.Empty,
                })
                .ToList();

            return Json(new { items = transfers, totalRecords, totalPages });
        }
        catch (Exception ex)
        {
            return Json(new { items = new List<Transfer>(), totalRecords = 0, totalPages = 0 });
        }
    }
}