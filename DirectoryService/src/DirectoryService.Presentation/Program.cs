using DirectoryService.Infrastructure.Postgres;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<DirectoryServiceDbContext>(_ => 
    new DirectoryServiceDbContext(builder.Configuration.GetConnectionString("DirectoryServiceDbContext")!)
);

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "DirectoryService", Version = "v1", });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.Run();