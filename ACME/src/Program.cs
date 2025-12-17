using ACME.Extensions;
using ACME.Middlewares;
using dotenv.net;
using ACME.Db;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
DotEnv.Load();
var config = builder.Configuration.AddEnvironmentVariables().Build();

Log.Logger = new LoggerConfiguration()
  .ReadFrom.Configuration(config)
  .CreateLogger();
builder.Host.UseSerilog((ctx, services, lc) =>
  lc.ReadFrom.Configuration(ctx.Configuration)
);

// set up env var
bool isRunningInContainer = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";
var connectionString = isRunningInContainer ? config["CONNECTIONSTRINGS:MYSQLDOCKER"] : config["CONNECTIONSTRINGS:MYSQL"];
Console.WriteLine(connectionString);
builder.Services.AddDbContext<AppDb>(options =>
{
  options.UseMySql(
      connectionString,
      new MySqlServerVersion(new Version(8, 0, 21)));
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAcmeServer(config);
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// app.UseSerilogRequestLogging();
app.UseAcmeServer();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();