using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<MLService>();
builder.Services.AddRazorPages();
builder.Services.AddSingleton<MLService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

// Train model on startup
using (var scope = app.Services.CreateScope())
{
    var ml = scope.ServiceProvider.GetRequiredService<MLService>();
    ml.EnsureModel();
}

app.Run();