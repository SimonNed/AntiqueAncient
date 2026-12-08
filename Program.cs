using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using HigherLower;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<HighScoreState>(); /* registering a high score service which will track the high score 
this was originally going to be a leaderboard service  until i realised id have to fight statefulness in a wasm application which demands a server from*/



await builder.Build().RunAsync();
 /* registering a high score service which will track the high score 
this was originally going to be a leaderboard service  until i realised id have to fight statefulness in a wasm application which demands a server from*/