using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Channels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NutryFlux.Domain.Configuration;
using NutryFlux.Domain.Dtos.ForEmail;
using NutryFlux.Domain.Models;
using NutryFlux.Repository;
using NutryFlux.Repository.Implementation;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Implementation;
using NutryFlux.Service.Implementation.ForApiClient;
using NutryFlux.Service.Implementation.ForEmail;
using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForApiClient;
using NutryFlux.Service.Interface.ForEmail;
using NutryFlux.Service.Jobs;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// ---------- Database ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ---------- Identity (Guid-based NutriUser) ----------
builder.Services.AddIdentity<NutriUser, IdentityRole<Guid>>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false; // студентски проект, без email confirmation flow
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ---------- Configuration bindings ----------
builder.Services.Configure<OpenFoodFactsSettings>(builder.Configuration.GetSection("OpenFoodFactsApi"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// ---------- Generic Repository ----------
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();

// ---------- Domain Services ----------
builder.Services.AddScoped<INutritionCalculatorService, NutritionCalculatorService>();

// ---------- Application Services ----------
builder.Services.AddScoped<IIngredientService, IngredientService>();
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<IRecipeIngredientService, RecipeIngredientService>();
builder.Services.AddScoped<IInventoryItemService, InventoryItemService>();
builder.Services.AddScoped<IMealPlanService, MealPlanService>();
builder.Services.AddScoped<IMealPlanEntryService, MealPlanEntryService>();
builder.Services.AddScoped<IMealPlanEntryAllocationService, MealPlanEntryAllocationService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<IExcelExportService, ExcelExportService>();

// ---------- OpenFoodFacts ETL ----------
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IOpenFoodFactsService, OpenFoodFactsService>();
builder.Services.AddScoped<IEtlService, IngredientEtlService>();

builder.Services.AddHttpClient<IOpenFoodFactsApiClient, OpenFoodFactsApiClient>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<OpenFoodFactsSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseAddress);
    client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
    client.DefaultRequestHeaders.Add("User-Agent", settings.UserAgent);
});

builder.Services.AddHostedService<IngredientEtlBackgroundService>();

// ---------- Email Queue ----------
builder.Services.AddSingleton(Channel.CreateUnbounded<EmailMessage>());
builder.Services.AddSingleton<IEmailQueue, ChannelEmailQueue>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddHostedService<EmailBackgroundService>();

builder.Services.AddHostedService<WeeklyReportBackgroundService>();

// ---------- Web Mappers ----------
builder.Services.AddScoped<IngredientMapper>();
builder.Services.AddScoped<RecipeMapper>();
builder.Services.AddScoped<InventoryItemMapper>();
builder.Services.AddScoped<MealPlanMapper>();
builder.Services.AddScoped<UserProfileMapper>();

// ---------- FluentValidation ----------
// builder.Services.AddFluentValidationAutoValidation();
// builder.Services.AddValidatorsFromAssemblyContaining<IngredientRequestValidator>();

// ---------- Controllers ----------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ---------- JWT ----------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthMapper>();

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    });

// ---SwaggerTest---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Middleware pipeline ----------
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();