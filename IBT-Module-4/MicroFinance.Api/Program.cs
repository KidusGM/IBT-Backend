
using MicroFinance.Api.Authentication;
using MicroFinance.Api.BackgroundJobs.HostedServices;
using MicroFinance.Api.Configurations;
using MicroFinance.Api.Data;
using MicroFinance.Api.FileStorage.Services;
using MicroFinance.Api.Logging.Middleware;
using MicroFinance.Api.RealTime.Hubs;
using MicroFinance.Api.RealTime.Services;
using MicroFinance.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Logging configuration
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Controllers
builder.Services.AddControllers();

// Application services
builder.Services.AddSingleton<InMemoryDataStore>();
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<CustomerService>();
builder.Services.AddSingleton<SavingsService>();
builder.Services.AddSingleton<LoanEligibilityService>();
builder.Services.AddSingleton<LoanApplicationService>();
builder.Services.AddSingleton<LoanService>();
builder.Services.AddSingleton<RepaymentService>();
builder.Services.AddSingleton<CollateralService>();
builder.Services.AddSingleton<FileUploadService>();

// Email configuration
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddTransient<EmailService>();

// SignalR notification service
builder.Services.AddSingleton<NotificationService>();

// JWT settings
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT audience is missing.");

// JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),

        ClockSkew = TimeSpan.Zero
    };

    // Allow SignalR browser clients to send JWT through the query string.
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
                path.StartsWithSegments("/hubs/notifications"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

// Authorization
builder.Services.AddAuthorization();

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroFinance Loan & Savings API",
        Version = "v1",
        Description = "API for customer management, savings, loans and repayments."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter your JWT token. Swagger will send it as a Bearer token.",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// SignalR
builder.Services.AddSignalR();

// Background jobs
builder.Services.AddHostedService<OverdueLoanBackgroundService>();

// Build application
var app = builder.Build();

// Global exception handling
app.UseMiddleware<GlobalExceptionMiddleware>();

// HTTP request logging
app.UseMiddleware<RequestLoggingMiddleware>();

// Initialize demo data
var database = app.Services.GetRequiredService<InMemoryDataStore>();
var passwordHasher = app.Services.GetRequiredService<PasswordHasher>();

DemoDataSeeder.Seed(database, passwordHasher);

// HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.EnablePersistAuthorization();
        options.InjectJavascript("/swagger/persist-auth.js");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
