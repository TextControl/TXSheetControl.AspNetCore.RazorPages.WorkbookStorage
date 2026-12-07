using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TXTextControl.TXSheetControl.AspNetCore;
using TXTextControl.TXSheetControl.Server;

namespace TXSheetControl.Razor.WorkbookStorage.Pages;
[RequestSizeLimit(10 * 1024 * 1024)]
public sealed class IndexModel(IWebHostEnvironment environment) : PageModel
{
    static readonly SemaphoreSlim Gate = new(1, 1);
    string License => System.IO.File.ReadAllText(Path.Combine(environment.ContentRootPath, "tx-sheet-control.license"));

    string WorkbookPath => Path.Combine(environment.ContentRootPath, "App_Data", "planning.xlsx");
    public TXSheetControlOptions Options => new()
    {
        License = License,
        Theme = "light",
        Locale = "en-US",
        Ribbon = new
        {
            layout = "compact"
        }
    };

    public async Task OnGetAsync()
    {
        await Gate.WaitAsync();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(WorkbookPath)!);
            if (!System.IO.File.Exists(WorkbookPath))
                System.IO.File.Copy(Path.Combine(environment.WebRootPath, "sales-report.xlsx"), WorkbookPath);
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<IActionResult> OnGetWorkbookAsync()
    {
        await Gate.WaitAsync();
        try
        {
            Response.Headers.CacheControl = "no-store";
            return File(await System.IO.File.ReadAllBytesAsync(WorkbookPath), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }
        finally
        {
            Gate.Release();
        }
    }

    // Razor Pages checks the antiforgery header before invoking this handler.
    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (Request.ContentType != "application/octet-stream" || Request.ContentLength is null or <= 0 or > 10 * 1024 * 1024)
            return BadRequest("Choose a workbook up to 10 MB.");
        try
        {
            using var buffer = new MemoryStream();
            await Request.Body.CopyToAsync(buffer, HttpContext.RequestAborted);
            await using var validation = new ServerSheetControl(new() { License = License });
            await validation.LoadAsync(buffer.ToArray(), StreamType.SpreadsheetML);
            var normalized = await validation.SaveAsync(StreamType.SpreadsheetML);
            await Gate.WaitAsync(HttpContext.RequestAborted);
            try
            {
                var temporary = WorkbookPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    await System.IO.File.WriteAllBytesAsync(temporary, normalized, HttpContext.RequestAborted);
                    System.IO.File.Move(temporary, WorkbookPath, true);
                }
                finally
                {
                    if (System.IO.File.Exists(temporary))
                        System.IO.File.Delete(temporary);
                }
            }
            finally
            {
                Gate.Release();
            }

            return new JsonResult(new { saved = true, bytes = normalized.Length, savedAt = DateTime.UtcNow });
        }
        catch (Exception error)when (error is not OperationCanceledException)
        {
            return BadRequest("The workbook could not be saved. Check the document and try again.");
        }
    }
}
