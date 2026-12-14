using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RestaurantProjectBalzor;
using System.Net.Http.Json;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//ASSUME THIS IS MAIN();

//Load the MealLoadService class to fetch foods from API.
MealLoadService loadService = new MealLoadService();
await loadService.getFoodItemDB();
//

builder.Services.AddScoped<RestaurantProjectBalzor.NavigationObjectState>(); //Navigates reservation page with reservation object.
await builder.Build().RunAsync();