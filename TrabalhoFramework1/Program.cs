using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrabalhoFramework1.Data;
using TrabalhoFramework1.Models;
using TrabalhoFramework1.Helpers;
using TrabalhoFramework1.Services; // Novo: Para CarrinhoService
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using System.Collections.Generic;
using System;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAÇÃO DO DB CONTEXT ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// --- 2. CONFIGURAÇÃO DO IDENTITY ---
builder.Services.AddIdentity<UsuarioBase, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;

    // Regras de Senha (Relaxadas para testes)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// --- 3. CONFIGURAÇÃO DA SESSION E SERVIÇOS CUSTOMIZADOS (Carrinho) ---

// Adiciona o serviço de Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tempo para a sessão expirar
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Adiciona o acesso ao contexto HTTP e registra o CarrinhoService
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<CarrinhoService>(); // Serviço customizado para gerenciar a Session

// Adiciona o serviço para Views e Controllers (MVC)
builder.Services.AddControllersWithViews();

// Adiciona o serviço para Razor Pages (Login, Registro, etc.)
builder.Services.AddRazorPages();

var app = builder.Build();

// ------------------------------------------------------------------
// 🛑 CORREÇÃO FINAL DE CULTURA: FORÇAR CULTURA BRASILEIRA NA INICIALIZAÇÃO
// Isso é crucial para o Model Binding correto de decimais (vírgula).
// ------------------------------------------------------------------
var cultureInfo = new CultureInfo("pt-BR");

// 1. Define a cultura padrão para todos os threads da aplicação (mais eficaz para Model Binding)
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// 2. Define a cultura para o pipeline de requisições web
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultureInfo),
    SupportedCultures = new List<CultureInfo> { cultureInfo },
    SupportedUICultures = new List<CultureInfo> { cultureInfo }
});
// ------------------------------------------------------------------

// Configure o HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// MIDDLEWARE DE SESSION (DEVE VIR ANTES DE AUTENTICAÇÃO/AUTORIZAÇÃO)
app.UseSession();

// ESSENCIAIS: Devem ser chamados nesta ordem
app.UseAuthentication();
app.UseAuthorization();

// --- MAPEAMENTO DE ROTAS ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// --- INICIALIZAÇÃO DO BANCO DE DADOS (SEEDED DATA) ---
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    try
    {
        DbInitializer.InitializeAsync(serviceProvider).Wait();
    }
    catch (Exception ex)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao popular o banco de dados.");
    }
}

app.Run();