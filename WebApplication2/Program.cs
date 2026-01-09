using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Hosting;
using System;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();



if (app.Environment.IsStaging() || app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}


app.Use(async (context, next) =>
{
    var requestLog = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "requestLog.txt");
    File.WriteAllText(requestLog, context.Request.Host.Value);
    await next();
});

app.Use(async (context, next) =>
{
    Console.WriteLine(context.Request.Host.Value + context.Request.Path);
    await next();
});

app.Map("", async context =>
{
    await context.Response.WriteAsync("HELLO");
});

app.Map("/config", Config);
app.Map("/about", About);

app.Run(async context =>
{
    await context.Response.WriteAsync("PAGE NOT FOUND");
});

static void MainPage(IApplicationBuilder app)
{
    app.Run(async (context) =>
    {
        await context.Response.WriteAsync("MAIN PAGE");
    });
}

static void Config(IApplicationBuilder app)
{
    app.Run(async (context) =>
    {
        await context.Response.WriteAsync("CONFIG");
    });
}
static void About(IApplicationBuilder app)
{
    app.Run(async context =>
    {
        await context.Response.WriteAsync("ABOUT");

    });
}

app.Run();