using InfoTrackAssignmentUI;
using InfoTrackAssignmentUI.Helpers;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7115/") });
builder.Services.AddScoped<ScrapeMSHelper>();
builder.Services.AddRadzenComponents();

await builder.Build().RunAsync();
