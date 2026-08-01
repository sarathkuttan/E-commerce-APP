using Ecommerce_web_api.Database;
using Ecommerce_web_api.Services.Categories;
using Ecommerce_web_api.Services.Products;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_web_api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
/////////////////////////////////////////////////////////////////////////////////////////////////
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddDbContext<DatabaseContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("mydb"));
            });
            
     
///////////////////////////////////////////////////////////////////////////////////////////////////
            // Add services to the container.

            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
//////////////////////////////////////////////////////////////////////////////////////////////////////
            builder.Services.AddCors(options =>                                                     
            {                                                 
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins("http://localhost:4200");
                });
            });

///////////////////////////////////////////////////////////////////////////////////////////////////////
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.UseCors();

            app.MapControllers();

            app.Run();
        }
    }
}