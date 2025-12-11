var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IIdentityCheckService, IdentityCheckService>();

var app = builder.Build();

app.MapControllers();

app.Run();
