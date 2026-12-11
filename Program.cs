using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi;

class Program
{
    public static void Main(string[] args)
    {
        WebApplication app = GetWebAppWithRegisteredSvc(args);

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        #region Middleware
        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.Use(async (httpContext, next) =>
        {
            Console.WriteLine($"Request Method: {httpContext.Request.Method}");
            Console.WriteLine($"Request Path: {httpContext.Request.Path}");
            //This awaits the current delegate for the next task/delegate in the HTTP pipeline to complete. The control is restored once the next task/delegate is completed.
            await next();
            Console.WriteLine($"Request processing completed");

        });
        #endregion Middleware
        #region Routing

        #region Minimal API design

        app.MapGet("/hello", () =>
        {
            var jsonObj = new
            {
                message = "Welcome to Employee Management API",
                version = "1.0.0"
            };
            return Results.Ok(jsonObj);
        });

        app.MapGet("/db-demo/info", async (EmployeeDbContext dbContext) =>
        {
            //Since this is for temporary demo purpose, i am not using any interfaces or svc or repo layers.
            bool canConnect = await dbContext.Database.CanConnectAsync();
            return Results.Ok(new { CanConnect = canConnect, provider = dbContext.Database.ProviderName });
        });

        // app.MapGet("/test-exception", () =>
        // {
        //     throw new InvalidOperationException("Simulated internal application failure.");
        // });

        // app.MapGet("/employees", () =>
        // {
        //     return Results.Ok(_lstEmployees);
        // });

        #endregion Minimal API design

        #region Controller API design

        app.MapControllers();

        #endregion Controller API design

        #endregion Routing

        app.Run();
    }

    private static WebApplication GetWebAppWithRegisteredSvc(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        //This is to enable Container based REST APIs
        builder.Services.AddControllers();

        //the below line is equivalent to : builder.Services.AddSingleton<IExceptionHandler, GlobalExceptionHandler>();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        //This helps to return ProblemDetails object in the response body for unhandled exceptions. 
        //This is a standard format for error responses in REST APIs. 50x and 40x is converted to ProblemDetails object and returned in the response body. 
        builder.Services.AddProblemDetails();

        //This is to register the EmployeeService and EmployeeRepository with the DI container.
        builder.Services.AddScoped<IEmployeeService, EmployeeService>();
        builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        string conStr = GetConnectionString("EmployeeDb", builder);
        builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseNpgsql(conStr));
        return builder.Build();
    }

    private static string GetConnectionString(string conStrName, WebApplicationBuilder builder)
    {
        string? conStr = builder.Configuration.GetConnectionString(conStrName);
        if (string.IsNullOrWhiteSpace(conStr))
        {
            throw new InvalidOperationException($"Connection string '{conStrName}' not found.");
        }
        return conStr;
    }
}
//lsof -nP -iTCP:5210 -sTCP:LISTEN
