using System.Text;
using Ganss.Xss;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using venmito.Attributes;
using venmito.Constants;
using venmito.Extensions;
using venmito.Helpers;
using venmito.Interfaces;
using venmito.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<SessionAuthorizeAttribute>();
});

builder.Configuration.AddUserSecrets<Program>(false, true);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

await builder.Services.TransformRawDataAndAddToCentralizedDataSource(builder.Configuration);

builder.Services.AddSingleton<IJsonService, JsonService>();

builder.Services.AddSingleton<IHtmlSanitizer, HtmlSanitizer>();

builder.Services.AddSingleton<IHtmlSanitizerHelper, HtmlSanitizerHelper>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = AuthConstants.JWT_ISSUER,
            ValidAudience = AuthConstants.JWT_AUDIENCE,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration[AuthConstants.JWT_SECRET_CONFIG_KEY]))
        };
    });

builder.Services.AddAuthorization();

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
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapVenmitoApi();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
