using MCAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Reflection;
using MCAPI.Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;
using MCAPI.Application.Services;
using MCAPI.Application.IRepository;
using MCAPI.Application;
using MCAPI.Helper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddDIServices();
builder.Services.AddConfigurationServices(builder.Configuration);

builder.Services.AddDbContext<MCApiContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("MCAPI")));
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

app.UseSwagger();
//app.UseSwaggerUI();
app.UseSwaggerUI(options =>
{
    options.DefaultModelsExpandDepth(-1); // Disable swagger schemas at bottom
    options.SwaggerEndpoint("./v1/swagger.json", "MC API"); //swagger
});

app.UseExceptionHandler("/error");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<SlidingWindowRateLimiter>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


