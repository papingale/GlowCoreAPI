using GlowCoreAPI.Common;
using GlowCoreAPI.DependencyInjection;
using GlowCoreAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// =========================
// Configuration
// =========================
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// =========================
// Service Provider Validation
// =========================
builder.Host.UseDefaultServiceProvider(o =>
{
    o.ValidateScopes = true;
    o.ValidateOnBuild = true;
});

// =========================
// Layer Registration (Clean Architecture)
// =========================
builder.Services
    .AddApi()                                    // Presentation: Controllers, Filters, Validators
    .AddApplication()                            // Application: Services, CQRS, Business Logic
    .AddInfrastructure(builder.Configuration)    // Infrastructure: DbContext, External Services
    .AddRepositories()                           // Infrastructure: Repository Implementations
    .AddAdapters();                              // Infrastructure: DTO ↔ Entity Adapters

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
// To use the middle ware for request coming from APIM
app.UseMiddleware<RequestContextMiddleware>();

app.MapControllers();

app.Run();
