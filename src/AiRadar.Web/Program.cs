using System.Globalization;
using AiRadar.UI.Services;
using AiRadar.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddLocalization();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<ContentService>();
builder.Services.AddScoped<ProgressService>();

var host = builder.Build();

// Pattern from Microsoft's Blazor globalization docs: read the saved choice from
// localStorage *before* the app starts so .NET loads the right culture + satellite assemblies.
var js = host.Services.GetRequiredService<IJSRuntime>();
var lang = AppCultures.Resolve(await js.InvokeAsync<string?>("blazorCulture.get"));
var culture = CultureInfo.GetCultureInfo(lang);
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

await host.RunAsync();
