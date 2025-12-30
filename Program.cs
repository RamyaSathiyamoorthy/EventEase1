// Program.cs (Blazor WebAssembly)
using EventEaseClient;
using EventEaseClient.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Register services
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<UserSession>(); // Register UserSession as a scoped service

await builder.Build().RunAsync();
