using blazor_client.Components;
using blazor_client.Services;
using blazor_client.Common.Models;
using JustBazar.Web.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add configuration
builder.Services.Configure<NostrConfig>(
    builder.Configuration.GetSection("Nostr"));

// Register NostrService as a singleton
builder.Services.AddSingleton<NostrService>();

// Add browser service
builder.Services.AddScoped<INostrBrowserService, NostrBrowserService>();

// Add local storage service
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();

// Add HTTP client and payment service
builder.Services.AddHttpClient<PaymentService>();

// Add auction service
builder.Services.AddScoped<AuctionService>();

// Add logging
builder.Services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.AddDebug();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
