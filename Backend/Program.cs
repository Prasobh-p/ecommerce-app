var builder = WebApplication.CreateBuilder(args);

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware order
app.UseStaticFiles(); // serve wwwroot images
app.UseRouting();

app.UseCors();        // <-- enable CORS before mapping controllers

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
