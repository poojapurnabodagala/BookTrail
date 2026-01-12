using BookTrail.Application;
using BookTrail.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add Application + Infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication & Authorization (will be used later)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
