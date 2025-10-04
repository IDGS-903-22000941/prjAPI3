using prjAPI3.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<clsCatEmpleadosData>();


builder.Services.AddSingleton<clsCatEmpleadosData>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", app =>
    {
        app.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


if (app.Environment.IsDevelopment())
{
    // 3. Habilita el middleware de Swagger (genera el archivo swagger.json)
    app.UseSwagger();

    // 4. Habilita el middleware de Swagger UI (la interfaz web)
    app.UseSwaggerUI();

    // Nota: Eliminamos app.MapOpenApi();
}

app.UseCors("NuevaPolitica");

app.UseAuthorization();

app.MapControllers();

app.Run();
