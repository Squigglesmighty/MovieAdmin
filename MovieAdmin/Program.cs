using System.Security.Claims;
using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MovieAdmin.Models;
using MovieAdmin.Services;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MovieAdminContext") ?? throw new InvalidOperationException("Connection string 'MovieAdminContext' not found.");

builder.Services.AddDbContext<MovieAdminContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IAzureStorageService, AzureStorageService>();

//Start Auth0 Setup
builder.Services.AddAuth0WebAppAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"];
    options.ClientId = builder.Configuration["Auth0:ClientId"];
    options.ClientSecret = builder.Configuration["Auth0:ClientSecret"];
    options.Scope = "openid profile email";

    // Add or update the user's record in UserSnapshot on every login
    options.OpenIdConnectEvents = new OpenIdConnectEvents
    {
        OnTokenValidated = async context =>
        {
            var email = context.Principal?.FindFirst("email")?.Value
                        ?? context.Principal?.FindFirst(ClaimTypes.Email)?.Value;
            var name = context.Principal?.FindFirst("name")?.Value
                       ?? context.Principal?.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(email)) return;

            var db = context.HttpContext.RequestServices.GetRequiredService<MovieAdminContext>();
            var snapshot = await db.UserSnapshot.FirstOrDefaultAsync(u => u.Email == email);

            if (snapshot == null)
            {
                db.UserSnapshot.Add(new UserSnapshot { Name = name ?? email, Email = email });
            }
            else
            {
                snapshot.Name = name ?? email;
            }

            await db.SaveChangesAsync();
        }
    };
});

builder.Services.Configure<OpenIdConnectOptions>(Auth0Constants.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        NameClaimType = "name",
        RoleClaimType = "https://localhost:7271/roles"
    };
});

//End Auth0 Setup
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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();