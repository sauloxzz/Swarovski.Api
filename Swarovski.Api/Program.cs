using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swarovski.Api.Context;
using Swarovski.Api.Interfaces;
using Swarovski.Api.Repositories;
using Swarovski.Api.Service;
using Swarovski.Api.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SwarovskiContext>(options => options.UseSqlServer(connectionString));


// Add services to the container.
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ConsultoriaService, ConsultoriaService>();
builder.Services.AddScoped<ContentSafetyService, ContentSafetyService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        // policy.AllowAnyOrigin()
        policy.WithOrigins("http://localhost:5173") //
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});



builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Coloque seu Bearer {token}"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});


// Habilitando AUTENTICAÇÃO via JWT
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CONFIGURANDO UMA ROTA ESTÁTICA PARA ACESSAR OS ARQUIVOS DE IMAGENS;
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "Uploads");

Directory.CreateDirectory(uploadsPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),

    // http://localhost:nroDaPorta/Uploads/nomeDoArquivo.png
    RequestPath = "/Uploads"
});

// Aplicar a politica de CORS
app.UseCors("AllowReact");

app.UseHttpsRedirection();

//disponibilizando o uso de autenticação
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();


//"email": "swarovski@joias.com",
//"senha": "1234"