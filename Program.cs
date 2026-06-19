using FinAccountApi.Services;
using FinAccountApi.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<MovementService>();
builder.Services.AddScoped<AccountSummaryService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<AccountMovementValidator>();
builder.Services.AddScoped<AccountMovementApplicationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
