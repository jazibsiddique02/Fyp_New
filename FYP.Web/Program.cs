using FYP.DataAccess.Data;
using FYP.DataAccess.DbInitializer;
using FYP.DataAccess.Repository;
using FYP.DataAccess.Repository.IRepository;
using FYP.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Stripe;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("dbcs")));


builder.Services.AddIdentity<IdentityUser,IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
}).AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();





//Google Auth
IConfiguration configuration = builder.Configuration;

var googleAuthConfig = configuration.GetSection("Google");

string clientId = googleAuthConfig.GetValue<string>("ClientId");
string clientSecret = googleAuthConfig.GetValue<string>("ClientSecret");


builder.Services.AddAuthentication().AddGoogle(options =>
{
    options.ClientId = clientId;
    options.ClientSecret = clientSecret;
});







//registering UnitOfWork.It contains instances of other repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IDbInitializer, DbInitializer>();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


//registering dummy email sender. when we scaffold identity, it  adds IEmailSender to RegisterModel (to send confirmation emails),
//but you did not register any real or fake IEmailSender in your app . so app crashes. to avoid that crashing of register VIew , we implemented a dummy email sender that does nothing.
builder.Services.AddScoped<IEmailSender, EmailSender>();



builder.Services.AddRazorPages();





// configuring stripesettings class in Utility Project
builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));




// configuring stripe API key
// secret key is the API key
StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();





var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.UseSession();

SeedDb();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=User}/{controller=Home}/{action=Index}/{id?}");

app.Run();








void SeedDb()
{
    using(var scope = app.Services.CreateScope())
    {
        var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        dbInitializer.Initialize();
    }
}