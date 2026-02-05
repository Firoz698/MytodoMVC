using MytodoMVC.Service;
using MytodoMVC.Service.Interface;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// =======================
// SERVICES
// =======================

// MVC
builder.Services.AddControllersWithViews();

// ✅ REQUIRED (HttpContext / Session access from services)
builder.Services.AddHttpContextAccessor();

// Session (JWT store করার জন্য)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddMvc();
builder.Services.AddDistributedMemoryCache();

// 🔗 API Base URL
var apiBaseUrl = "http://mytodo98.runasp.net/api/";

// 📌 User API Service
builder.Services.AddHttpClient<IUserApiService, UserApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});

// 📌 Todo API Service
builder.Services.AddHttpClient<ItodoApiServices, TodoApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});

builder.Services.AddHttpClient<IreminderApiServices, ReminderApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});




var app = builder.Build();

// =======================
// PIPELINE
// =======================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ Session before Authorization
app.UseSession();
app.UseAuthorization();

// =======================
// ROUTE
// =======================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();