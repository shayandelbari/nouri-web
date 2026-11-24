using Microsoft.Extensions.Options;
using Nouri.Web.Infrastructure;
using Nouri.Web.Options;
using Nouri.Web.Services.Firebase;
using Nouri.Web.Services.NouriApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Development only: keep wwwroot/css/app.css rebuilt from Styles/app.css while the app runs.
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHostedService<TailwindWatcher>();
}

// ---------- Configuration ----------
// Values come from appsettings*.json, user-secrets (development) and environment variables (deployment).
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
builder.Services.AddHttpClient<NouriApiClient>((services, client) =>
{
    var baseUrl = services.GetRequiredService<IOptions<NouriApiOptions>>().Value.BaseUrl;
    // The trailing slash matters: without it, relative paths like "api/me" would replace the last URL segment.
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
});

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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
