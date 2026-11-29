using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Trust the proxy (ngrok / your hosting server) so the app knows the visitor's original request was HTTPS.
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownNetworks.Clear();   // fine for testing; restrict to your proxy's address in production
    o.KnownProxies.Clear();
});

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<SiteMap.Core.Services.IBoothRepository, SiteMap.Core.Services.InMemoryBoothRepository>(); // swap for SQL repository later
builder.Services.AddSingleton<SiteMap.Core.Services.ISiteMapService, SiteMap.Core.Services.SiteMapService>();
var app = builder.Build();

app.UseForwardedHeaders();   // must run before UseHttpsRedirection

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Serve index.html and static assets from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();