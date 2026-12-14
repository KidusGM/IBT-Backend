using AddisEats_Day_5_RestaurantService.AI;
using System.Text;
using System.Text.Json.Serialization;
using AddisEats_Day_5_RestaurantService.Authorization;
using AddisEats_Day_5_RestaurantService.Middleware;
using AddisEats_Day_5_RestaurantService.Services;
using AddisEats_Day_5_RestaurantService.Notifications;
using AddisEats_Day_5_RestaurantService.Hubs;
using AddisEats_Day_5_RestaurantService.RealTime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Do not expose the Kestrel Server response header.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

const long maxRequestBodySize = 5 * 1024 * 1024;
builder.WebHost.ConfigureKestrel(options =>
    options.Limits.MaxRequestBodySize = maxRequestBodySize);
builder.Services.Configure<IISServerOptions>(options =>
    options.MaxRequestBodySize = maxRequestBodySize);
builder.Services.Configure<FormOptions>(options =>
    options.MultipartBodyLengthLimit = maxRequestBodySize);

builder.Services.AddSignalR();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Reject unexpected properties such as role, totalEtb and customerId.
    options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<AiOptions>(builder.Configuration.GetSection("AI"));

builder.Services.AddHttpClient<OpenAiComplaintClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton<FakeAiClient>();
builder.Services.AddSingleton<IAiClient>(sp =>
{
    var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AiOptions>>().Value;
    return options.Enabled
        ? sp.GetRequiredService<OpenAiComplaintClient>()
        : sp.GetRequiredService<FakeAiClient>();
});
builder.Services.AddSingleton<ComplaintClassifier>();
builder.Services.AddSingleton<ComplaintService>();

builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<IEmailSender, FileEmailSender>();
builder.Services.AddSingleton<RetryingEmailDispatcher>();
builder.Services.AddSingleton<OrderConfirmationTemplate>();
builder.Services.AddSingleton<OrderPlacedNotificationHandler>();
builder.Services.AddSingleton<OrderStatusChangedHandler>();
builder.Services.AddSingleton(sp =>
{
    var orderService = new OrderService();
    var handler = sp.GetRequiredService<OrderPlacedNotificationHandler>();
    orderService.OrderPlaced += handler.Handle;
    var statusHandler = sp.GetRequiredService<OrderStatusChangedHandler>();
    orderService.OrderStatusChanged += statusHandler.Handle;
    return orderService;
});
builder.Services.AddSingleton<IAuthorizationHandler, OrderOwnerHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, RestaurantOrderHandler>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Jwt:Key is required. In Development, set it with dotnet user-secrets.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        // Query-string tokens are accepted only for the SignalR hub endpoint.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/hubs/orders"))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("VerifiedRestaurant", policy =>
    {
        policy.RequireRole("Restaurant");
        policy.RequireClaim("verified_restaurant", "true");
    });
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();
if (allowedOrigins.Length == 0)
    throw new InvalidOperationException("Configure at least one Cors:AllowedOrigins value.");

builder.Services.AddCors(options => options.AddPolicy("ReactFrontend", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry)
            ? Math.Max(1, (int)Math.Ceiling(retry.TotalSeconds))
            : 60;
        context.HttpContext.Response.Headers["Retry-After"] = retryAfter.ToString();
        return ValueTask.CompletedTask;
    };

    options.AddPolicy("auth", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0,
            AutoReplenishment = true
        }));

    options.AddPolicy("orders", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0,
            AutoReplenishment = true
        }));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<RequestBodyLimitMiddleware>(maxRequestBodySize);
app.UseHttpsRedirection();
app.UseCors("ReactFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapHub<OrderHub>("/hubs/orders");
app.Run();
