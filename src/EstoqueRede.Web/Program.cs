using EstoqueRede.Application;
using EstoqueRede.Domain;
using EstoqueRede.Infrastructure;
using EstoqueRede.Web.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options => options.Filters.Add<ErroDeDominioFilter>());
builder.Services.AddDbContext<EstoqueContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Estoque")
        ?? throw new InvalidOperationException("Configure a conexão Estoque.")));
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IEquipamentoRepository, EquipamentoRepository>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<EquipamentoService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Equipamentos}/{action=Index}/{id?}");
app.Run();
