// See https://aka.ms/new-console-template for more information

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Postgres.Data;


var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var conString = context.Configuration.GetConnectionString("Default") ??
                        throw new InvalidOperationException("Connection string 'Default' not found.");
        Console.WriteLine($"Using {conString}");
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(conString));
    })
    .Build();

Console.WriteLine("Hello, World!");

