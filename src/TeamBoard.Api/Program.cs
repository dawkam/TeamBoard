using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text.Json.Serialization;
using TeamBoard.Core;
using TeamBoard.Infrastructure;
using TeamBoard.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IBoardRepository, EfBoardRepository>();
builder.Services.AddScoped<ITaskItemRepository, EfTaskItemRepository>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOptions<BoardsOptions>().Bind(builder.Configuration.GetSection(nameof(BoardsOptions))).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<TaskItemsOptions>().Bind(builder.Configuration.GetSection(nameof(TaskItemsOptions))).ValidateDataAnnotations().ValidateOnStart();

var connectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("Default"))
{
    Password = builder.Configuration["DbPassword"]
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
