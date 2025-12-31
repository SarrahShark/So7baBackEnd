using AlSohba.API.Middlewares;
using AlSohba.Application.Interfaces;
using AlSohba.Application.Services.Cases;
using AlSohba.Application.Services.Volunteers;
using AlSohba.Domain.Entities;
using AlSohba.Infrastructure.Data;
using AlSohba.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// DbContext
// --------------------
builder.Services.AddDbContext<AlSohbaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --------------------
// Identity
// --------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AlSohbaDbContext>()
    .AddDefaultTokenProviders();

// --------------------
// JWT Authentication
// --------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var key = Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// --------------------
// Authorization (required when using JWT)
// --------------------
builder.Services.AddAuthorization();

// --------------------
// Repositories
// --------------------
//builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
//builder.Services.AddScoped<IVolunteerService, VolunteerService>();

// --------------------
// Controllers
// --------------------
builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(AlSohba.Application.Mapping.MappingProfile).Assembly);


// --------------------
// Swagger
// --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AlSohba API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter: Bearer {your token}"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAutoMapper(typeof(AlSohba.Application.Mapping.MappingProfile).Assembly);

builder.Services.AddScoped(typeof(AlSohba.Application.Interfaces.IBaseRepository<>),
                          typeof(AlSohba.Infrastructure.Repositories.BaseRepository<>));

builder.Services.AddScoped<AlSohba.Application.Services.Volunteers.IVolunteerService,
                          AlSohba.Application.Services.Volunteers.VolunteerService>();
builder.Services.AddScoped<AlSohba.Application.Services.Donators.IDonatorService,
                          AlSohba.Application.Services.Donators.DonatorService>();
builder.Services.AddScoped<
    AlSohba.Application.Services.Projects.IProjectService,
    AlSohba.Application.Services.Projects.ProjectService>();

builder.Services.AddScoped<ICaseService, CaseService>();



// ====================
// Build App
// ====================
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await DbSeeder.SeedAdminAsync(userManager, roleManager);
}

// --------------------
// Middleware
// --------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// لازم Authentication قبل Authorization
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExceptionMiddleware>();


app.MapControllers();

app.Run();
