using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi;

[ApiController]
[Route("async-demo")]
public class AsyncDemoController : ControllerBase
{
    [HttpGet("employee")]
    public async Task<IActionResult> GetEmployeeAsync([FromQuery] bool simulateError = false)
    {
        string getEmployeeResult = await FetchEmployeeAsync(simulateError);
        // Return the result using Ok().
        return Ok(getEmployeeResult);
    }

    private async Task<string> FetchEmployeeAsync(bool simulateError)
    {
        await Task.Delay(3000);

        if (simulateError)
            throw new Exception("Simulated exception for demonstration purposes.");

        return "Employee retrieved successfully";
    }

    private async Task<string> FetchEmployeeDetailsAsync()
    {
        await Task.Delay(3000);
        return "Employee: Prassana";
    }

    private async Task<string> FetchDepartmentDetailsAsync()
    {
        await Task.Delay(2000);
        return "Department: IT";
    }

    [HttpGet("sequential")]
    public async Task<IActionResult> GetSequentialAsync()
    {
        // Start Stopwatch.
        Stopwatch stopwatch = Stopwatch.StartNew();
        // Fetch employee details using await.
        string employeeDetails = await FetchEmployeeDetailsAsync();
        // Fetch department details using await.
        string departmentDetails = await FetchDepartmentDetailsAsync();
        // Stop Stopwatch.
        stopwatch.Stop();
        // Return employee, department and elapsed milliseconds.
        return Ok(new
        {
            Employee = employeeDetails,
            Department = departmentDetails,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        });
    }

    [HttpGet("concurrent")]
    public async Task<IActionResult> GetConcurrentAsync()
    {
        // Start Stopwatch.
        Stopwatch stopwatch = Stopwatch.StartNew();
        // Initiate both asynchronous operations without awaiting.
        Task<string> employeeTask = FetchEmployeeDetailsAsync();
        Task<string> departmentTask = FetchDepartmentDetailsAsync();
        // Use Task.WhenAll().

        // Retrieve both results.
        await Task.WhenAll(employeeTask, departmentTask);

        // Stop Stopwatch.
        stopwatch.Stop();

        // Return employee, department and elapsed milliseconds.
        return Ok(new
        {
            Employee = await employeeTask,
            Department = await departmentTask,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        });
    }
}

// [ApiController]
// [Route("db-demo")]
// public class DbDemoController : ControllerBase
// {
//     private readonly EmployeeDbContext _dbContext;
//     public DbDemoController(EmployeeDbContext dbContext)
//     {
//         _dbContext = dbContext;
//     }

//     [HttpGet("info")]
//     public async Task<IActionResult> GetDBInfoAsync()
//     {
//         //Since this is for temporary demo purpose, i am not using any interfaces or svc or repo layers.
//         bool canConnect = await _dbContext.Database.CanConnectAsync();
//         return Ok(new { CanConnect = canConnect, provider = _dbContext.Database.ProviderName });
//     }
// }