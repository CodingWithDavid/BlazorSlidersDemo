using BlazorSliders;
using BlazorSlidersDemo;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Required by BlazorSliders (JS interop for dragging splitters)
builder.Services.AddScoped<SliderInterop>();

await builder.Build().RunAsync();
