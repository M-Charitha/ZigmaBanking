using Microsoft.EntityFrameworkCore;

using ZigmaBanking.Data;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext

builder.Services.AddDbContext<ZigmaDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Add CORS service

builder.Services.AddCors(options =>

{

    options.AddPolicy("AllowAngular",

        policy =>

        {

            policy.WithOrigins("http://localhost:4200") // Angular dev server

                  .AllowAnyHeader()

                  .AllowAnyMethod();

        });

});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())

{

    app.UseSwagger();

    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

// ✅ Enable CORS (must be before Authorization)

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
