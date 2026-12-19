using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Infrastructure;
using Nouri.Web.Options;
using Nouri.Web.Services.Auth;
using Nouri.Web.Services.Firebase;
using Nouri.Web.Services.NouriApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Every POST form must carry the anti-forgery token that <form asp-action> adds automatically.
    // This stops other sites from submitting forms on behalf of a logged-in user (CSRF).
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Development only: keep wwwroot/css/app.css rebuilt from Styles/app.css while the app runs.
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHostedService<TailwindWatcher>();
}
else
{
    // ASP.NET does these two by itself in Development only. The "production" launch profile needs them too,
    // because it runs the Production environment from the source code. Both do nothing on a published site.
    builder.Configuration.AddUserSecrets<Program>(optional: true); // the Firebase key
    builder.WebHost.UseStaticWebAssets();                          // the built CSS and JS files
}

// ---------- Configuration ----------
// Values come from appsettings*.json, user-secrets (your machine) and environment variables (a published site).
// ValidateOnStart: if a value is missing, the app refuses to start with a clear message,
// instead of failing later on the first login.
builder.Services.AddOptions<NouriApiOptions>()
    .BindConfiguration(NouriApiOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<FirebaseOptions>()
    .BindConfiguration(FirebaseOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// ---------- HTTP clients ----------
// AddHttpClient registers each client class and gives it a managed HttpClient (no `new HttpClient()` anywhere).
builder.Services.AddHttpClient<FirebaseAuthClient>();

// Lets BearerTokenHandler read the current user's cookie from outside a controller.
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerTokenHandler>();

builder.Services.AddHttpClient<NouriApiClient>((services, client) =>
    {
        var baseUrl = services.GetRequiredService<IOptions<NouriApiOptions>>().Value.BaseUrl;
        // The trailing slash matters: without it, relative paths like "api/me" would replace the last URL segment.
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    })
    .AddHttpMessageHandler<BearerTokenHandler>(); // every API call carries the signed-in user's ID token

// The signed-in restaurant's profile, loaded at most once per request.
builder.Services.AddScoped<CurrentRestaurant>();

// ---------- Authentication ----------
// Logged-in users are remembered with an encrypted, HttpOnly cookie. Services/Auth/AuthCookie.cs builds its contents.
builder.Services.AddAuthentication(AuthCookie.Scheme)
    .AddCookie(AuthCookie.Scheme, options =>
    {
        options.Cookie.Name = "Nouri.Auth";
        options.LoginPath = "/Account/Login";               // where [Authorize] sends users who aren't logged in
        options.AccessDeniedPath = "/Account/AccessDenied"; // where it sends users without the required role
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;                   // using the site pushes the expiry forward
        options.EventsType = typeof(AuthCookieEvents);      // refreshes the Firebase token inside the cookie
    });

// One instance per request, created by dependency injection (so it can use the HTTP clients).
builder.Services.AddScoped<AuthCookieEvents>();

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

app.UseAuthentication(); // reads the login cookie and sets `User`
app.UseAuthorization();  // then checks [Authorize] rules against `User`

app.MapStaticAssets();

// Each role has its own area: /Restaurant/Profile/Edit -> Areas/Restaurant, ProfileController, Edit.
// "exists" limits it to areas we really have, so /Account/Login still goes to the route below.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
