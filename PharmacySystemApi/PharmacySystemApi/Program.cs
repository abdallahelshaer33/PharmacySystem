using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;

var builder = WebApplication.CreateBuilder(args);
var sql = builder.Configuration.GetConnectionString("conn");
// Add services to the container.
builder.Services.AddDbContext<PharmacyDBContext>(options => options.UseSqlServer(sql));
/**/

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(op =>
{
    op.IdleTimeout = TimeSpan.FromHours(1);
    op.Cookie.HttpOnly = true;
    op.Cookie.IsEssential = true;
});

builder.Services.AddCors();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseRouting();
app.UseSession();
app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200").AllowCredentials());
app.UseAuthorization();
app.MapControllers();

app.Run();
