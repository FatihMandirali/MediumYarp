using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRateLimiter(options =>
    {
        options.AddFixedWindowLimiter("fixedWindowPolicy", policyOptions =>
        {
            policyOptions.Window = TimeSpan.FromSeconds(30);
            policyOptions.PermitLimit = 2;
        });
    })
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = "yourapp",
            ValidAudience = "yourappusers",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("super-gizli-key-1234567890654563")),
        };
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("access", p=>p.RequireAuthenticatedUser());
    
    options.AddPolicy("jwt-policy", p => p.RequireClaim(ClaimTypes.Role, "admin"));
});


var app = builder.Build();

app.Map("/login", (string username, string password, string role= "user") =>
{
    if (username == "admin" && password == "admin")
    {
        return Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity([
                new Claim("sub", Guid.NewGuid().ToString()),
                new Claim("id", Guid.NewGuid().ToString()),
                new Claim("role", role),
                
            ], BearerTokenDefaults.AuthenticationScheme)),
            authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
    }
    else
    {
        return Results.Unauthorized();
    }
});

app.UseAuthentication();

app.UseAuthorization();

app.MapReverseProxy();

app.UseRateLimiter();

app.Run();