using ApiPruebaTecnica.Data;
using ApiPruebaTecnica.Repositorios;
using ApiPruebaTecnica.Repositorios.IRepositorios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Controlador
builder.Services.AddControllers();

//Conectar base ded datos
var nombreBd = "CadenaSql";
builder.Services.AddScoped<DataDbContext>(provider =>
{
    var cadenaSql = builder.Configuration.GetConnectionString(nombreBd);
    return new DataDbContext(cadenaSql);
});

//cors
var corsPolicyName = "AllowAll";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

//repositorios
builder.Services.AddScoped<IPacienteRepositorio, PacienteRepositorio>();

//Documentacion Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(corsPolicyName);

app.UseAuthorization();
app.MapControllers();

app.Run();
