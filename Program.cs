
using CCMS.DAL.Data;
using CCMS.DAL.Interfaces;
using CCMS.DAL.Repositories;
using CCMS.DAL.Models;
using CCMS.BLL.Interfaces;
using CCMS.BLL.Services;
using CCMS.BLL.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Session Configuration
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cookie Authentication
builder.Services.AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ResidentOnly", policy =>
        policy.RequireRole("Resident"));

    options.AddPolicy("StaffOnly", policy =>
        policy.RequireRole("Staff"));

    options.AddPolicy("ManagerOnly", policy =>
        policy.RequireRole("Department Manager"));

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

// Business Logic Services
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

// Password Hasher
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// AutoMapper
builder.Services.AddAutoMapper(
    cfg => { },
    typeof(ComplaintProfile),
    typeof(DepartmentProfile),
    typeof(CategoryProfile)
);

// Controllers
builder.Services.AddControllers();

// Razor Pages with Role Authorization
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Resident", "ResidentOnly");
    options.Conventions.AuthorizeFolder("/Staff", "StaffOnly");
    options.Conventions.AuthorizeFolder("/Manager", "ManagerOnly");
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
})
.WithRazorPagesRoot("/Presentation/Pages");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();
