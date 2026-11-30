using Apex.Catering.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("CateringDbContext") ?? throw new InvalidOperationException("Connection string 'CateringDbContext' not found.");

// Add services to the container.

builder.Services.AddControllers();  // Register controllers with the framework

builder.Services.AddOpenApi(options =>
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0
);

builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CateringDbContext>();
builder.Services.AddScoped<DbTestDataInitialiser>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    AddTestData(app);
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Caterting.Api v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

void AddTestData(IHost app)
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var initialiser = services.GetRequiredService<DbTestDataInitialiser>();
        initialiser.Initialise();
    }
}