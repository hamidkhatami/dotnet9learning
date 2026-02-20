using Microsoft.EntityFrameworkCore;
using Npgsql;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using sample.api.Data;
using System.Data;


var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlite("Data Source=app.db"));

//builder.Services.AddEndpointsApiExplorer();

// تنظیم Connection String به صورت مستقیم و بهینه
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    // اگر از PostgreSQL استفاده می‌کنی
    if (connectionString!.Contains("Host="))
    {
        options.UseNpgsql(connectionString);
    }
    // در غیر این صورت از SQLite استفاده کن
    else
    {
        options.UseSqlite(connectionString);
    }

    options.UseSnakeCaseNamingConvention();
});
builder.Services.AddScoped<IDbConnection>(sp =>
{
    return new NpgsqlConnection(connectionString!);
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();



//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//Half a = new Half(23);

//if (app.Environment.IsDevelopment())
//{
//    //app.UseSwagger();
//    //app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseAuthorization();
//app.MapControllers();
//app.Run();
