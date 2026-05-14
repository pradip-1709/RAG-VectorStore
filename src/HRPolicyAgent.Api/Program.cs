using HRPolicyAgent.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------
// 1. API + MVC infrastructure
// -------------------------------------------------------
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

// -------------------------------------------------------
// 2. Vector store (in-memory) + Azure OpenAI AI services
// -------------------------------------------------------
builder.Services.AddVectorStore(builder.Configuration);
builder.Services.AddAiServices(builder.Configuration);
builder.Services.AddIngestionPipeline();

// -------------------------------------------------------
// 3. Logging
// -------------------------------------------------------
builder.Logging.AddConsole();

var app = builder.Build();

// -------------------------------------------------------
// Middleware pipeline
// -------------------------------------------------------
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();


