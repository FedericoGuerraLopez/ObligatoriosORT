using DataAccess;
using DataAccess.Repositorios;
using DataAccess.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;
using Servicios;
using Servicios.Interfaces;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ContextoSQL>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IRepoFechaHora, RepoFechaHora>();
builder.Services.AddScoped<IFechaHoraServicio>(sp =>
    new FechaHoraServicio(
        sp.GetRequiredService<IRepoFechaHora>(),
        () => DateTime.Now)); // FechaHoraPorDefecto

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
