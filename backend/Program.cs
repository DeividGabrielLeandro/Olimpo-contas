using Npgsql;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Caching.Memory;
using System.IO.Pipelines;
using backend.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://127.0.0.1:5500")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var connectionString = builder.Configuration.GetConnectionString("Olimpo")
    ?? throw new InvalidOperationException("Connection string 'Olimpo' não encontrada.");

builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));

builder.Services.AddAuthorization();
builder.Services.AddScoped<UserServices>();


var app = builder.Build();

app.UseCors();
// app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/api/user/register", async (CadastroRequest dados, UserServices user) =>
    {
        try
        {
            bool response = await user.CreateAccont(dados.Name, dados.Email, dados.Password);

            if (!response)
            {
                return Results.BadRequest();
            }
            return Results.Ok();
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23505")
            {
                return Results.Conflict();
            }
            throw;
        }
    });

app.Run();
