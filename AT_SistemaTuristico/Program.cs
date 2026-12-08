using AT_SistemaTuristico.Context;
using AT_SistemaTuristico.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

////////////////////////////////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////////
//! Para criar as migrações e atualizar o banco de dados (EX 09)

try
{
    var connectionString = builder.Configuration.GetConnectionString("SQLConnectionDocker");

    builder.Services.AddDbContext<ATContext>(options =>
        options.UseSqlServer(connectionString)); // EnableRetryOnFailure

    builder.Services.AddScoped<ISisTurService, SisTurService>(); // registrar o serviço de cidade para injeção de dependência
}
catch (Win32Exception ex)
{
    Console.WriteLine($"Erro ao configurar o contexto do banco de dados: {ex.Message}");
    throw; // Para não rodar com configurações erradas, lança-se a exceção para interromper a execução
}

////////////////////////////////////////////////////////////////////////////////////
//! Para criar a autorização por cookie (EX 12)

builder.Services.AddAuthentication( CookieAuthenticationDefaults.AuthenticationScheme
).AddCookie(options =>
{
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/AcessoNegado"; // opcional nesse caso mas daria par criar a página de acesso negado

    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization();

////////////////////////////////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////////

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Shared/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication(); // EX 12 - verifica o cookie
app.UseAuthorization(); // padrão - verifica se o usuário tem permissão para acessar a página

app.MapStaticAssets();

//app.MapGet("/", context => // EX 12 - redireciona para a página de login no começo
//{
//    context.Response.Redirect("/Login");
//    return Task.CompletedTask;
//});

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
