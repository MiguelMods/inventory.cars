// @ClaudeCode: touch here - cookie authentication, global auth policy and car service
using inventory.cars.site.Models;
using inventory.cars.site.Services;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Every page requires a signed-in user unless marked [AllowAnonymous]
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "InventoryCars.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // @ClaudeCode: touch here - refreshes the API access token stored in the cookie
        options.EventsType = typeof(TokenRefreshCookieEvents);
    });

builder.Services.AddAuthorization();

// @ClaudeCode: touch here - API connection and auth client (replaces the temporary demo user)
builder.Services.AddOptions<ApiOptions>()
    .Bind(builder.Configuration.GetSection(ApiOptions.SectionName))
    .Validate(o => Uri.IsWellFormedUriString(o.BaseUrl, UriKind.Absolute), "Api:BaseUrl must be an absolute URL.")
    .ValidateOnStart();

builder.Services.AddHttpClient<IAuthClient, AuthClient>((serviceProvider, client) =>
{
    var api = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApiOptions>>().Value;
    client.BaseAddress = new Uri(api.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddMemoryCache();
builder.Services.AddScoped<TokenRefreshCookieEvents>();

// @ClaudeCode: touch here - account service handles cookie sign-in / sign-out
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAccountService, AccountService>();

// Mock data until the API is ready; swap this registration for the real service later
builder.Services.AddSingleton<ICarService, MockCarService>();

// @ClaudeCode: touch here - car images saved to wwwroot/uploads
builder.Services.AddSingleton<IImageStorageService, LocalImageStorageService>();

// @ClaudeCode: touch here - catalog clients (mock data now; replace with HttpClient-based API clients later)
builder.Services.AddSingleton<MockCatalogStore>();
builder.Services.AddSingleton<IMakeClient, MockMakeClient>();
builder.Services.AddSingleton<ICarModelClient, MockCarModelClient>();
builder.Services.AddSingleton<ICarVersionClient, MockCarVersionClient>();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
