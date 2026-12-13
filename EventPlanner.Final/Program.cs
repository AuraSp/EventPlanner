using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Get the SQL Server connection details from User Secrets.
var connection = builder.Configuration.GetConnectionString("EventPlanner")
                 ?? throw new Exception("Database connection string is missing.");

// Register our database with Dependency Injection.
builder.Services.AddDbContext<EventPlannerDbContext>(options =>
    options.UseSqlServer(connection));



builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<EventRepository>();
builder.Services.AddScoped<EventTaskRepository>();

builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<EventTaskService>();

// Authentication
builder.Services
    .AddAuthentication(BearerTokenDefaults.AuthenticationScheme)
    .AddBearerToken();

builder.Services.AddAuthorization();

// Enable API controllers and Swagger.
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Access token received after login."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("bearer", document)] = []
        });
});


var app = builder.Build();

// Enable Swagger in development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.UseResponseInterceptor("""
                                       (response) => {
                                           if (response.url?.includes("/api/auth/login") &&
                                               Number(response.status) === 200) {

                                               try {
                                                   const data = typeof response.data === "object"
                                                       ? response.data
                                                       : JSON.parse(response.text);

                                                   if (data?.accessToken)
                                                       window.ui.preauthorizeApiKey("bearer", data.accessToken);
                                               } catch {
                                                   console.warn("Automatic authorization failed.");
                                               }
                                           }

                                           return response;
                                       }
                                       """);
    });
}

app.UseAuthentication();
app.UseAuthorization();

// Connect controller routes to the API.
app.MapControllers();

app.MapGet("/", () => "EventPlanner API is running!");

app.Run();
