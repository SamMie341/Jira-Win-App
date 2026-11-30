using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MyJira.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var path = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "src", "MyJira.Api", "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "MyJira.Api", "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "MyJira.Desktop","appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "..","MyJira.Desktop", "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")
        }.FirstOrDefault(File.Exists) ?? throw new FileNotFoundException("ไม่พบไฟล์ appsettings.json");

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var connectionString = doc.RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("DefaultConnection")
            .GetString() ?? throw new InvalidOperationException("ไม่พบ DefaultConnection");

        var optionBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionBuilder.UseNpgsql(connectionString);
        return new AppDbContext(optionBuilder.Options);
    }
}
