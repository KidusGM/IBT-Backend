using System.Text;
using AddisEatsNew.Api.Authorization;
using AddisEatsNew.Api.Configuration;
using AddisEatsNew.Api.Middleware;
using AddisEatsNew.Api.Services.AuthServices;
using AddisEatsNew.Api.Services.FileServices;
using AddisEatsNew.Api.Services.MenuItemServices;
using AddisEatsNew.Api.Services.NotificationServices;
using AddisEatsNew.Api.Services.OrderServices;
using AddisEatsNew.Api.Services.ComplaintServices;
using AddisEatsNew.Api.Services.BackgroundJobs;
using AddisEatsNew.Api.HUBs;
using AddisEatsNew.Api.Services.RestaurantServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IMenuItemServices,MenuItemServices>();
builder.Services.AddScoped<IRestaurantService,RestaurantService>();
builder.Services.AddScoped<IOrderServices,OrderServices>();
builder.Services.AddSingleton<AuthStore>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IFileStorage,FileStorage>();
builder.Services.AddSingleton<NotificationQueue>();
builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddScoped<INotificationChannel,FileEmailChannel>();
builder.Services.AddScoped<FileSmsChannel>();
builder.Services.AddScoped<NotificationPublisher>();
builder.Services.AddScoped<IDailyDigestService,DailyDigestService>();
builder.Services.AddScoped<IOrphanFileSweeper,OrphanFileSweeper>();
builder.Services.AddHostedService<ScheduledJobsWorker>();
builder.Services.AddSingleton<OrderStatusNotifier>();
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection("AI"));
builder.Services.AddSingleton<ComplaintQueue>();
builder.Services.AddSingleton<ComplaintService>();
builder.Services.AddHttpClient<IAiClient,AiClient>((sp,http)=>
{
    var options=sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AiOptions>>().Value;
    http.Timeout=TimeSpan.FromSeconds(Math.Clamp(options.TimeoutSeconds,1,30));
});
builder.Services.AddHostedService<ComplaintClassificationWorker>();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwt=builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
var signingKey=builder.Configuration["Jwt:SigningKey"];
if(string.IsNullOrWhiteSpace(signingKey)) signingKey=Environment.GetEnvironmentVariable("JWT_SIGNING_KEY");
if(string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey)<32)
    throw new InvalidOperationException("Set Jwt:SigningKey or JWT_SIGNING_KEY to a secret of at least 32 bytes.");
jwt.SigningKey=signingKey;
builder.Services.PostConfigure<JwtOptions>(o=>o.SigningKey=signingKey);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options=>
{
    options.TokenValidationParameters=new TokenValidationParameters
    {
        ValidateIssuer=true,ValidIssuer=jwt.Issuer,
        ValidateAudience=true,ValidAudience=jwt.Audience,
        ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        ValidateLifetime=true,ClockSkew=TimeSpan.FromSeconds(30),
        NameClaimType="name",RoleClaimType="role"
    };
});
builder.Services.AddAuthorization(options=>
{
    options.FallbackPolicy=new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.AddPolicy("RestaurantManagers",p=>p.RequireAuthenticatedUser().RequireRole("RestaurantOwner","Admin"));
    options.AddPolicy("Couriers",p=>p.RequireAuthenticatedUser().RequireRole("Courier","Admin"));
    options.AddPolicy("OrderOwner",p=>p.Requirements.Add(new OrderOwnerRequirement()));
});
builder.Services.AddSingleton<IAuthorizationHandler,OrderOwnerHandler>();
builder.Services.AddSingleton<IAuthorizationHandler,RestaurantOwnerHandler>();
var origins=builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()??new[]{"http://localhost:3000"};
builder.Services.AddCors(o=>o.AddPolicy("frontend",p=>p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddRateLimiter(o=>
{
    o.RejectionStatusCode=429;
    o.AddFixedWindowLimiter("auth",x=>{x.PermitLimit=10;x.Window=TimeSpan.FromMinutes(1);x.QueueLimit=0;});
    o.AddFixedWindowLimiter("orders",x=>{x.PermitLimit=30;x.Window=TimeSpan.FromMinutes(1);x.QueueLimit=0;});
    o.OnRejected=async(ctx,ct)=>{ctx.HttpContext.Response.Headers.RetryAfter="60";await ctx.HttpContext.Response.WriteAsync("Rate limit exceeded.",ct);};
});
var app=builder.Build();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
else app.UseHsts();
app.Use(async(ctx,next)=>
{
    ctx.Response.OnStarting(()=>
    {
        ctx.Response.Headers["X-Content-Type-Options"]="nosniff";
        ctx.Response.Headers["X-Frame-Options"]="DENY";
        ctx.Response.Headers["Referrer-Policy"]="no-referrer";
        ctx.Response.Headers["Content-Security-Policy"]="default-src 'self'; frame-ancestors 'none'";
        ctx.Response.Headers.Remove("Server");
        return Task.CompletedTask;
    });
    await next();
});
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("frontend");
app.UseRateLimiter();
app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<OrderHub>("/hubs/orders").RequireAuthorization();
app.MapControllerRoute("auth-rate","api/v1/auth/{action}",new{controller="Auth"}).RequireRateLimiting("auth");
app.Run();