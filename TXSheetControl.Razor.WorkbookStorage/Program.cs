using TXTextControl.TXSheetControl.AspNetCore;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();
builder.Services.AddRazorPages();
builder.Services.AddMemoryCache();
builder.Services.AddAntiforgery(o => o.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddAuthentication("demo").AddCookie("demo", o =>
{
    o.Cookie.Name = "TXSheetRecipes";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Events.OnRedirectToLogin = c =>
    {
        c.Response.StatusCode = 401;
        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
// Local development identity only. Connect your existing Identity/OIDC system in production.
app.MapMethods("/api/demo/sign-in", new[] { "GET", "POST" }, async (HttpContext context) =>
{
    if (!app.Environment.IsDevelopment() || context.Connection.RemoteIpAddress is not { } ip || !System.Net.IPAddress.IsLoopback(ip))
        return Results.NotFound();
    await context.SignInAsync("demo", new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "local-demo-user") }, "demo")));
    return context.Request.Method == "GET" ? Results.Redirect("/") : Results.Ok();
});
app.UseTXSheetControlAssets();
app.MapStaticAssets();
app.MapRazorPages().RequireAuthorization();
app.Run();
