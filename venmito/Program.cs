using Ganss.Xss;
using venmito.Extensions;
using venmito.Helpers;
using venmito.Interfaces;
using venmito.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Configuration.AddUserSecrets<Program>(false, true);

await builder.Services.TransformRawDataAndAddToCentralizedDataSource();

builder.Services.AddSingleton<IJsonService, JsonService>();

builder.Services.AddSingleton<IHtmlSanitizer, HtmlSanitizer>();

builder.Services.AddSingleton<IHtmlSanitizerHelper, HtmlSanitizerHelper>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapVenmitoApi();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
