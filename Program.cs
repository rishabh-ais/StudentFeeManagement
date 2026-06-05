using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.Cookie.Name = "UserAuthCookie";
        options.LoginPath = "/Login"; // Automatically redirect here if not logged in
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20); // Session timeout
    });

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();

builder.Services.AddMemoryCache();

builder.Services.AddMvc().AddRazorPagesOptions(option =>
{
    option.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute());
});

var app = builder.Build();




// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    var allowedMethods = new[] { "GET", "POST" };

    if (!allowedMethods.Contains(context.Request.Method.ToUpper()))
    {
        context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
        await context.Response.WriteAsync("HTTP Method Not Allowed");
        return;
    }

    await next();

});


// Add Headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Server", "xyz");
    context.Response.Headers.Add("Cache-Control", "no-store");
    await next();
});

app.UseAuthentication();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
