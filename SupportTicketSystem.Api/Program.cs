
using SupportTicketSystem.Application;
using SupportTicketSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Services
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Register Application Layer
builder.Services.AddApplication();

// 3. Register Infrastructure Layer
builder.Services.AddInfrastructure(builder.Configuration);

// 4. Build Application
var app = builder.Build();

// 5. Configure HTTP Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 6. Run Application
app.Run();
