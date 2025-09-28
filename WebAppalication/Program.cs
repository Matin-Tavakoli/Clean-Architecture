using Clean_Architecture.Application.Orders;
using Clean_Architecture.Config;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


// ضروری برای Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "My API",
        Version = "v1",
        Description = "Sample ASP.NET Core Web API with Swagger"
    });

    // (اختیاری) پشتیبانی از JWT در Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "توکن را به صورت: Bearer {token} وارد کنید"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement{
        {
            new OpenApiSecurityScheme{ Reference = new OpenApiReference
                { Type = ReferenceType.SecurityScheme, Id = "Bearer" }}, new string[]{}
        }
    });
});
ProjectBootstrapper.Initialize(builder.Services);


var app = builder.Build();

// در حالت توسعه Swagger را فعال کن
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
        // آدرس UI: /swagger
        c.RoutePrefix = "swagger";
    });
}

// میانی‌افزارها
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();