using Anthropic;
using Microsoft.Extensions.AI;
using WhatTheForkMVC.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddSignalR();

String apiKey = builder.Configuration["Anthropic:ApiKey"];
String model = builder.Configuration["Anthropic:Model"];
IChatClient chatClient = new AnthropicClient { ApiKey = apiKey }
    .AsIChatClient(model, 2048)
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
builder.Services.AddSingleton(chatClient);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");
app.MapHub<ChatHub>("/chatHub");
app.MapHub<RestaurantHub>("/restaurantHub");


app.Run();
