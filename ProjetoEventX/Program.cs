using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;
using ProjetoEventX.Models;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<EventXContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity para Auth
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()  // Para roles
    .AddEntityFrameworkStores<EventXContext>();

// Stripe
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

// SignalR para Chat
builder.Services.AddSignalR();

// OpenAI
builder.Services.AddSingleton<ChatClient>(sp => new ChatClient(builder.Configuration["OpenAI:ApiKey"]));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware padrão (HTTPS, Static Files, Routing, etc.)
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();  // Para Identity
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHub<ChatHub>("/chatHub");  // Para SignalR

app.Run();