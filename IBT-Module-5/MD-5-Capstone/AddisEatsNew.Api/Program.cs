
using AddisEatsNew.Api.Middleware;
//using AddisEatsNew.Api.Services.FileServices;
using AddisEatsNew.Api.Services.MenuItemServices;
using AddisEatsNew.Api.Services.OrderServices;
using AddisEatsNew.Api.Services.RestaurantServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Use the API standard's stable 422 validation envelope instead of ASP.NET's default 400.
    options.InvalidModelStateResponseFactory = context =>
    {
        // Keep malformed JSON separate from valid JSON that fails field-level validation.
        if (context.ModelState.TryGetValue(string.Empty, out var bodyErrors) && bodyErrors.Errors.Count > 0)
        {
            return new BadRequestObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Malformed request body",
                Detail = "The request body must be valid JSON matching the documented content type."
            });
        }

        var fieldErrors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .SelectMany(entry => entry.Value!.Errors.Select(error => new
            {
                pointer = "/" + string.Join("/", entry.Key.Split('.', StringSplitOptions.RemoveEmptyEntries)
                    .Select(segment => JsonNamingPolicy.CamelCase.ConvertName(segment)
                        .Replace("~", "~0").Replace("/", "~1"))),
                rule = GetValidationRule(entry.Key, error.ErrorMessage),
                message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "The supplied value is invalid."
                    : error.ErrorMessage
            }))
            .ToArray();

        return new UnprocessableEntityObjectResult(new
        {
            code = "VALIDATION_FAILED",
            message = "One or more fields failed validation. Correct the listed fields and submit the request again.",
            fieldErrors
        });
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IMenuItemServices, MenuItemServices>();
builder.Services.AddScoped <IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IOrderServices, OrderServices>();
//builder.Services.AddScoped<IFileStorage, FileStorage>();


//builder.Services.Configure<JwtBearerOptions>(
// builder.Configuration.GetSection("Jwt"));

//var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);




/////////////


//var thePhoneNumber = builder.Configuration.GetValue<string>("data:Conatct:Phone");
//Console.WriteLine(thePhoneNumber);


//////////////
///

builder.Services.AddCors(options =>
options.AddPolicy("frontend", Policy =>
Policy.WithOrigins("http://localhost:3000")
.AllowAnyHeader()
.AllowAnyMethod()));


var app = builder.Build();

static string GetValidationRule(string field, string message)
{
    var name = field.Split('.').LastOrDefault() ?? field;
    if (message.Contains("not allowed", StringComparison.OrdinalIgnoreCase)) return "unknown-property";
    if (message.Contains("required", StringComparison.OrdinalIgnoreCase)) return "required";
    if (name.Equals("CustomerPhone", StringComparison.OrdinalIgnoreCase)) return "ethiopian-mobile-pattern";
    if (name.Equals("PaymentMethod", StringComparison.OrdinalIgnoreCase)) return "payment-method-enum";
    if (name.Equals("SpecialInstructions", StringComparison.OrdinalIgnoreCase)) return "max-items-5";
    if (name.Equals("CustomerName", StringComparison.OrdinalIgnoreCase)) return "string-length-1-to-80";
    if (name.Equals("DeliveryAddress", StringComparison.OrdinalIgnoreCase)) return "string-length-5-to-120";
    if (name.Equals("Quantity", StringComparison.OrdinalIgnoreCase)) return "integer-range-1-to-50";
    if (name.Equals("TotalAmountSantim", StringComparison.OrdinalIgnoreCase)) return "integer-range-1-to-100000000";
    if (name.Equals("RestaurantId", StringComparison.OrdinalIgnoreCase) || name.Equals("MenuItemId", StringComparison.OrdinalIgnoreCase)) return "positive-integer";
    return "invalid-value";
}


//Custom Middleware
app.Use(async(context, next) => 
{
    Console.WriteLine("The Requests is comming in");
    await next(context);

    Console.WriteLine("The Requests is going out");

});

//Custom Middleware


app.Use(async (context, next) =>
{
    Console.WriteLine("The Requests is still comming in");
    await next(context);

    Console.WriteLine("The Requests is still going out");

});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("frontend");
app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
