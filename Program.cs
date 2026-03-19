using LibraryApi.Services;

// CONCEPT: WebApplication.CreateBuilder — sets up the whole ASP.NET Core pipeline
var builder = WebApplication.CreateBuilder(args);

// ── Register services ────────────────────────────────────────
// CONCEPT: Dependency Injection container
// AddSingleton = one shared instance for the whole app lifetime (perfect for our in-memory store)
// AddScoped    = one instance per HTTP request (common for DB contexts)
// AddTransient = new instance every time it's requested
builder.Services.AddSingleton<LibraryService>();
builder.Services.AddControllers();

// CONCEPT: CORS (Cross-Origin Resource Sharing)
// Browsers block JS from calling an API on a different port unless the API allows it.
// Our HTML page runs on Live Server (port 5500) and our API runs on port 5000 — different origins!
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLiveServer", policy =>
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// ── Middleware pipeline ──────────────────────────────────────
// CONCEPT: Middleware — each request passes through these in order
app.UseCors("AllowLiveServer");   // must come before MapControllers
app.UseHttpsRedirection();
app.MapControllers();             // routes requests to our controller methods

app.Run();