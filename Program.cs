var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Middleware pipeline order:
// 1. Error handling middleware catches unhandled exceptions.
// 2. Authentication middleware checks the request token.
// 3. Logging middleware logs the request and response.
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

List<User> users = new List<User>
{
    new User
    {
        Id = 1,
        FirstName = "John",
        LastName = "Doe",
        Email = "john.doe@techhive.com",
        Department = "IT",
        Role = "Support Specialist"
    },
    new User
    {
        Id = 2,
        FirstName = "Jane",
        LastName = "Smith",
        Email = "jane.smith@techhive.com",
        Department = "HR",
        Role = "HR Coordinator"
    }
};

app.MapGet("/", () => Results.Ok(new
{
    message = "User Management API is running.",
    endpoints = new[]
    {
        "GET /api/users",
        "GET /api/users/{id}",
        "POST /api/users",
        "PUT /api/users/{id}",
        "DELETE /api/users/{id}"
    }
}));

app.MapGet("/api/users", () =>
{
    return Results.Ok(users);
});

app.MapGet("/api/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user == null)
    {
        return Results.NotFound(new { error = $"User with ID {id} was not found." });
    }

    return Results.Ok(user);
});

app.MapPost("/api/users", (User newUser) =>
{
    var validationError = ValidateUser(newUser);

    if (!string.IsNullOrEmpty(validationError))
    {
        return Results.BadRequest(new { error = validationError });
    }

    newUser.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
    users.Add(newUser);

    return Results.Created($"/api/users/{newUser.Id}", newUser);
});

app.MapPut("/api/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user == null)
    {
        return Results.NotFound(new { error = $"User with ID {id} was not found." });
    }

    var validationError = ValidateUser(updatedUser);

    if (!string.IsNullOrEmpty(validationError))
    {
        return Results.BadRequest(new { error = validationError });
    }

    user.FirstName = updatedUser.FirstName;
    user.LastName = updatedUser.LastName;
    user.Email = updatedUser.Email;
    user.Department = updatedUser.Department;
    user.Role = updatedUser.Role;

    return Results.Ok(user);
});

app.MapDelete("/api/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user == null)
    {
        return Results.NotFound(new { error = $"User with ID {id} was not found." });
    }

    users.Remove(user);

    return Results.Ok(new { message = $"User with ID {id} was deleted successfully." });
});

app.Run();

static string ValidateUser(User user)
{
    if (string.IsNullOrWhiteSpace(user.FirstName))
    {
        return "First name is required.";
    }

    if (string.IsNullOrWhiteSpace(user.LastName))
    {
        return "Last name is required.";
    }

    if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
    {
        return "A valid email address is required.";
    }

    if (string.IsNullOrWhiteSpace(user.Department))
    {
        return "Department is required.";
    }

    if (string.IsNullOrWhiteSpace(user.Role))
    {
        return "Role is required.";
    }

    return string.Empty;
}

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation("Incoming request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        await _next(context);

        _logger.LogInformation("Outgoing response: {StatusCode}",
            context.Response.StatusCode);
    }
}

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Internal server error."
            });
        }
    }
}

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string ValidToken = "my-secret-token";

    public TokenAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow Swagger and root endpoint without token so the project can be reviewed easily.
        if (context.Request.Path.StartsWithSegments("/swagger") || context.Request.Path == "/")
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.ContainsKey("Authorization"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Authorization token is missing."
            });
            return;
        }

        var token = context.Request.Headers["Authorization"].ToString();

        if (token != $"Bearer {ValidToken}")
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Invalid authorization token."
            });
            return;
        }

        await _next(context);
    }
}
