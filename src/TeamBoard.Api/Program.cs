using Microsoft.EntityFrameworkCore;
using Npgsql;
using TeamBoard.Core;
using TeamBoard.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IBoardRepository, InMemoryBoardRepository>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOptions<BoardsOptions>().Bind(builder.Configuration.GetSection(nameof(BoardsOptions))).ValidateDataAnnotations().ValidateOnStart();
var database = builder.Configuration.GetRequiredSection("Database");
var connectionString = new NpgsqlConnectionStringBuilder
{
    Host = database["Host"],
    Port = database.GetValue("Port", 5432),
    Database = database["Name"],
    Username = database["Username"],
    Password = database["Password"]
}.ConnectionString;
builder.Services.AddDbContext<TeamBoardDbContext>(option => option.UseNpgsql(connectionString));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    options.SwaggerEndpoint("/openapi/v1.json", "TeamBoard API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
