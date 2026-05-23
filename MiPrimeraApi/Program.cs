var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.MapGet("/", () => {
    return "¡Bienvenida Ana Lisbeth Mercedes Sánchez a tu primera Web API!";
});

app.MapGet("/Ana-Sánchez", () => "Ana-Sánchez");

app.Run();
