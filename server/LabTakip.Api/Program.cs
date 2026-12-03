using System.Text;
using System.Text.Json.Serialization;
using LabTakip.Api.Data;
using LabTakip.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var baglantiDizesi = builder.Configuration.GetConnectionString("Varsayilan")
    ?? "Host=localhost;Database=labtakip;Username=postgres;Password=postgres";

builder.Services.AddDbContext<LabTakipDbContext>(options =>
    options.UseNpgsql(baglantiDizesi));

builder.Services.AddScoped<IAuthServisi, AuthServisi>();
builder.Services.AddScoped<IEkipmanServisi, EkipmanServisi>();
builder.Services.AddScoped<IBildirimServisi, BildirimServisi>();
builder.Services.AddScoped<IRezervasyonServisi, RezervasyonServisi>();
builder.Services.AddScoped<IArizaServisi, ArizaServisi>();
builder.Services.AddScoped<IBakimServisi, BakimServisi>();

var jwtAnahtar = builder.Configuration["Jwt:Anahtar"]
    ?? "LabTakipGelistirmeIcinGeciciGizliAnahtar_EnAz32Karakter!";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Yayinci"] ?? "LabTakip.Api",
            ValidAudience = builder.Configuration["Jwt:HedefKitle"] ?? "LabTakip.Istemciler",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtAnahtar))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LabTakip API",
        Version = "v1",
        Description = "Laboratuvar ekipmani rezervasyon, ariza ve bakim takip sistemi API'si."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT token degerini girin (Basina 'Bearer ' yazmaniza gerek yoktur)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await LabTakip.Api.Services.GelistirmeVeriTohumlayici.TohumlaAsync(app.Services);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
