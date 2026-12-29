using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieReviewer;
using MovieReviewer.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); // wykorzystać potem cachowanie

builder.Services.AddMemoryCache();

builder.Services.AddSingleton(sp =>
{
    var cfg = builder.Configuration;
    var uri = new Uri($"https://{cfg["Storage:AccountName"]}.blob.core.windows.net/{cfg["Storage:Container"]}");
    return new BlobContainerClient(uri, new DefaultAzureCredential());
});
if (builder.Environment.IsProduction())
{
    var keyVault = "https://kv-moviereviewer.vault.azure.net/";  //Jeszcze nie ma tam żadnego sekretu
    var keyVaultUri = new Uri(keyVault);                 

    builder.Configuration.AddAzureKeyVault(keyVaultUri,
        new DefaultAzureCredential(),
        new AzureKeyVaultConfigurationOptions
        {
            ReloadInterval = TimeSpan.FromMinutes(1)
        });
}

builder.Services.AddDbContext<RepositoryContext>(sp => sp.UseSqlServer(builder.Configuration.GetConnectionString("DbConnectionString"))); // Jeszcze wpisać komendy

builder.Services.AddIdentity<User, IdentityRole>(options =>
{

    // Konfiguracja hasła
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;          //Poprawić to jeszcze ładnie

    // Konfiguracja użytkownika
    options.User.RequireUniqueEmail = true;

    // Konfiguracja blokowania konta
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);

    // Wymaganie potwierdzenia e-maila
    options.SignIn.RequireConfirmedEmail = true;
})
    .AddEntityFrameworkStores<RepositoryContext>()        //No i jeszcze entity framework trzeba pobrać
    .AddDefaultTokenProviders();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

public partial class Program { }