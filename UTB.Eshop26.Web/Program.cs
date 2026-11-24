using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UTB.Eshop.Application.Abstraction;
using UTB.Eshop.Application.Implementation;
using UTB.Eshop.Domain.Entities.Interfaces.Managers;
using UTB.Eshop.Domain.Entities.Interfaces.Repository;
using UTB.Eshop.Domain.Entities.Interfaces.Storage;
using UTB.Eshop.Infrastructure.Database;
using UTB.Eshop.Infrastructure.Identity;
using UTB.Eshop.Infrastructure.Managers;
using UTB.Eshop.Infrastructure.Repository;
using UTB.Eshop26.Web.Validations.Adapters.Providers;
using System.Globalization;
using UTB.Eshop.Infrastructure.Storage;
using UTB.Eshop26.Web.File.Binders.Providers;

var builder = WebApplication.CreateBuilder(args);

//culture settings for server side if needed (it uses czech currency and uses decimal comma)
var cultInfo = new CultureInfo("cs-cz");
CultureInfo.DefaultThreadCurrentCulture = cultInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultInfo;

// Add services to the container.
builder.Services.AddControllersWithViews();
//Add MVC configuration
builder.Services.Configure<MvcOptions>(options =>
{
    //Insert at 0 index is used because we want to insert our binder provider for IFile at the beginning of the list so that it is used before any other binder providers.
    options.ModelBinderProviders.Insert(0, new FileModelBinderProvider());
});

string connectionString = builder.Configuration.GetConnectionString("MySQL");
ServerVersion serverVersion = MySqlServerVersion.AutoDetect(connectionString);
if (serverVersion == null)
{
    //if the AutoDetect() does not work, you can specify the version manually
    serverVersion = new MySqlServerVersion("8.0.43");
}
builder.Services.AddDbContext<EshopDbContext>(optionsBuilder => optionsBuilder.UseMySql(connectionString, serverVersion));

//Configuration for Identity
builder.Services.AddIdentity<User, Role>()
     .AddEntityFrameworkStores<EshopDbContext>()
     .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 1;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredUniqueChars = 1;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 10;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.User.RequireUniqueEmail = true;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.LoginPath = "/Security/Account/Login";
    options.LogoutPath = "/Security/Account/Logout";
    options.SlidingExpiration = true;
});


//configuration of session
builder.Services.AddDistributedMemoryCache(); // Adds a default in-memory implementation of IDistributedCache
builder.Services.AddSession(options =>
{
    // Set a short timeout for easy testing.
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    // Make the session cookie essential
    options.Cookie.IsEssential = true;
});


//validation adapter providers registration
builder.Services.AddSingleton<ValidationAttributeAdapterProvider>();
builder.Services.AddSingleton<IValidationAttributeAdapterProvider, ClientValidationAttributeAdapterProvider>();

//repository registration
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICarouselRepository, CarouselRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

//Account manager registration
builder.Services.AddScoped<IAccountManager<int>, AccountIdentityManager>();

//File storage manager registration
builder.Services.AddScoped<IFileStorage, FileStorage>(serviceProvider => new FileStorage(serviceProvider.GetService<IWebHostEnvironment>()?.WebRootPath ?? String.Empty));

//registration of application services
builder.Services.AddScoped<IProductAppService, ProductAppService>();
builder.Services.AddScoped<ICarouselAppService, CarouselAppService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IAccountService, AccountService<int>>();
builder.Services.AddScoped<IOrderAppService, OrderAppService>();
builder.Services.AddScoped<IOrderItemAppService, OrderItemAppService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrderCartService, OrderCartService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

//activation of session
app.UseSession();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
