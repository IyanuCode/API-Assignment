using BinarryAss.EntityFramwork;           // For FamilyDbContext
using BinarryAss.EntityFramwork.Repository; // For IFamily and FamilyCrud
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------- Add services -----------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------- Register DbContext -----------------
builder.Services.AddDbContext<FamilyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------- Register Repository/Service -----------------
builder.Services.AddScoped<IFamily, FamilyCrud>();

var app = builder.Build();

// ----------------- Configure middleware -----------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// ----------------- Map Controllers -----------------
app.MapControllers();

app.Run();
