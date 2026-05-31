using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using SmartCampus.Application;
using SmartCampus.Infrastructure;
using SmartCampus.Domain.Interfaces;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Katmanlı mimari servislerimizi bağımlılık enjeksiyonuna (DI) ekliyoruz
builder.Services.AddSingleton<ICampusDatabase, InMemoryDatabase>();
builder.Services.AddSingleton<CampusManager>();

var app = builder.Build();

// Statik dosyaları (HTML/CSS/JS) sunmak için gerekli özellikleri aktifleştiriyoruz
app.UseDefaultFiles();
app.UseStaticFiles();

// Demo için örnek kullanıcılar ekleyelim
var manager = app.Services.GetRequiredService<CampusManager>();
manager.RegisterUser("Ahmet Yılmaz", "Student", "ahmet@ogr.kampus.edu.tr", "+905551112233", new List<string> { "Email", "SMS" });
manager.RegisterUser("Dr. Ayşe Kaya", "Teacher", "ayse.kaya@kampus.edu.tr", "+905554445566", new List<string> { "Email", "Push" });
manager.RegisterUser("Mehmet Demir", "Student", "mehmet@ogr.kampus.edu.tr", "+905557778899", new List<string> { "SMS", "Push" });

// API Uç Noktaları (Endpoints)
app.MapGet("/api/users", (CampusManager mgr) => Results.Ok(mgr.GetUsers()));

app.MapPost("/api/users", (CampusManager mgr, UserRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Role))
    {
        return Results.BadRequest("İsim ve Rol alanları zorunludur.");
    }

    try
    {
        mgr.RegisterUser(
            req.Name,
            req.Role,
            req.Email ?? "",
            req.PhoneNumber ?? "",
            req.PreferredChannels ?? new List<string>()
        );
        return Results.Ok(new { message = "Kullanıcı başarıyla kaydedildi." });
    }
    catch (System.Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapGet("/api/announcements", (CampusManager mgr) => Results.Ok(mgr.GetAnnouncements()));

app.MapPost("/api/publish", (CampusManager mgr, AnnouncementRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Type) || string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Content))
    {
        return Results.BadRequest("Tür, Başlık ve İçerik alanları zorunludur.");
    }

    try
    {
        mgr.PublishAnnouncement(req.Type, req.Title, req.Content);
        return Results.Ok(new { message = "Duyuru başarıyla yayınlandı." });
    }
    catch (System.Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapGet("/api/logs", (CampusManager mgr) => Results.Ok(mgr.GetLogs()));

app.MapPost("/api/logs/clear", (CampusManager mgr) =>
{
    mgr.ClearLogs();
    return Results.Ok(new { message = "Sistem günlüğü başarıyla temizlendi." });
});

app.Run();

// API İstek Modelleri (DTOs)
public class UserRequest
{
    public string? Name { get; set; }
    public string? Role { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public List<string>? PreferredChannels { get; set; }
}

public class AnnouncementRequest
{
    public string? Type { get; set; }
    public string? Title { get; set; }
    public string? Content { get; set; }
}
