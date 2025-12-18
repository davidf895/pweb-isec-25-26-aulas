using GestaoLojaAPI.Data;
using GestaoLojaAPI.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//vamos adicionar o serviço de acesso à bd, temos que instalar nugget para isso (sql server, framework)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

builder.Services.AddEndpointsApiExplorer();

//registar serviço de autenticação com JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,  //validar quem emitiu o token
        ValidateAudience = true,    //validar para quem é o token
        ValidateLifetime = true,    //validar se o token não expirou
        ValidateIssuerSigningKey = true,    //validar assinatura do token
        ValidAudience = builder.Configuration["JWT:Audience"], //blazor app
        ValidIssuer = builder.Configuration["JWT:Issuer"], //esta app
        IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                            builder.Configuration["JWT:Key"]))
    };
});

//asp.net core identity para gestão de utillizadores (registo, login, roles, etc)
/*builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>(); // usar entity framework
    .AddDefaultTokenProviders()
    .AddApiEndpoints(); //tokens para username e email*/

//registar  serviços adicionais - autorizaçao e endpoints da api identity
builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();
    //.AddRoles<IdentityRole>();*/


var app = builder.Build();

app.MapGroup("/identity").MapIdentityApi<ApplicationUser>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowBlazorApp");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
