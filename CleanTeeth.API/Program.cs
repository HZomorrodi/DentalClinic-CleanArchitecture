using CleanTeeth.API;
using CleanTeeth.API.Jobs;
using CleanTeeth.API.MiddleWares;
using CleanTeeth.Application;
using CleanTeeth.Infrastructure;
using CleanTeeth.Persistence;
using CleanTeeth.Security;
using CleanTeeth.Security.Model;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.OpenApi;
 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options => options.Filters.Add(new AuthorizeFilter("isadmin")));
builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices();
builder.Services.AddInfrastructureServices();
builder.Services.AddSecurityServices();
//builder.Services.AddHostedService<AppointmentReminderJob>();
builder.Services.AddHangfire(config =>
   config
       .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
       .UseSimpleAssemblyNameTypeSerializer()
       .UseSqlServerStorage(
           builder.Configuration.GetConnectionString("CleanTeethConnectionString"),
           new SqlServerStorageOptions
           {
               CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
               SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
               QueuePollInterval = TimeSpan.FromSeconds(15),
               UseRecommendedIsolationLevel = true
           }
       )
);
builder.Services.AddHangfireServer();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddHostedService<HangfireRecurringJobService>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "CleanTeeth API", Version = "v1" });
});
var app = builder.Build();
app.UseMiddleware<ErrorHandlingMiddleWare>();
app.MapIdentityApi<User>();
// Configure the HTTP request pipeline.
builder.Services.AddEndpointsApiExplorer();
 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CleanTeeth API V1");
    });
}
app.UseHangfireDashboard("/hangfire");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
