using Microsoft.AspNetCore.Authentication.Cookies;
using TMS.BAL;
using TMS.DAL;
using TMS.DAL.Repositories;
using TMS.Middlewares;
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<AppDbContext>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IProjectConfigurationRepository, ProjectConfigurationRepository>();
builder.Services.AddScoped<IProjectConfigurationService, ProjectConfigurationService>();
builder.Services.AddTransient<EmailService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(
    o => { o.LoginPath = "/"; o.AccessDeniedPath = "/unauthorized";o.ExpireTimeSpan = TimeSpan.FromMinutes(30);o.SlidingExpiration = true; });
var app = builder.Build();
app.UseGlobalExceptionMiddleware();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Account/Error");
    app.UseHsts();
}
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}");

app.Run();
