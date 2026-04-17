using Microsoft.EntityFrameworkCore;
using ColegioAPI.Data;
using ColegioAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURACIÓN DE SERVICIOS (Contenedor DI) ---

// Agregar soporte para Controladores (Rutas tipo /api/courses)
builder.Services.AddControllers();

// Configurar Swagger (Interfaz gráfica para probar la API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar Entity Framework Core con SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar tus Servicios (Inyección de Dependencias)
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IStudentService, StudentService>();


var app = builder.Build();


// --- 2. CONFIGURACIÓN DEL PIPELINE HTTP ---

// Habilitar Swagger solo en entorno de desarrollo (Codespaces)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapear las peticiones hacia tus Controladores (CoursesController, StudentsController)
app.MapControllers();

app.Run();