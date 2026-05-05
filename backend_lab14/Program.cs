var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("StrictPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:7030", "http://127.0.0.1:7030").WithMethods("GET", "POST").WithHeaders("Content-Type");

    });

    options.AddPolicy("OpenPolicy", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });


});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();



app.UseRouting();
app.UseCors("OpenPolicy");
app.MapControllers();


app.Run();

