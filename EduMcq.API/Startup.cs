using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

public class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "EduMCQ API", Version = "v1" });
        });

        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
                policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
        });

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.SameSite = SameSiteMode.None;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        services.AddRepositories();
        services.AddServices();
        services.JWTAuthentication(_configuration);
        services.AddAuthorization();
    }

    public void Configure(IApplicationBuilder app)
    {
        var uploadRoot = Path.Combine(_environment.WebRootPath ?? "wwwroot", "images");
        Directory.CreateDirectory(Path.Combine(uploadRoot, "questions"));
        Directory.CreateDirectory(Path.Combine(uploadRoot, "answers"));

        app.ApplyDbMigrations(_configuration["EduMcqDatabaseConnection"]);

        if (_environment.IsDevelopment())
        {
            app.UseSwagger(options =>
                options.RouteTemplate = "openapi/{documentName}.json");
            app.UseSwaggerUI(options =>
                options.SwaggerEndpoint("/openapi/v1.json", "EduMCQ API v1"));
        }

        app.UseRouting();
        app.UseCors("AllowFrontend");
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseStaticFiles();
        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
}
