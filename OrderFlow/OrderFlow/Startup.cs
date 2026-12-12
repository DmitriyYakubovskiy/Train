using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Models;
using OrderFlow.Api.Services;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Repositories;
using System.Globalization;

namespace Renk72Lk;

public class Startup
{
    private readonly IConfiguration configuration;

    public Startup(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        var connectionString = configuration.GetConnectionString("DbConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString!));

        services.AddResponseCaching(options =>
        {
            options.MaximumBodySize = 1024 * 1024 * 256; // 256 MB максимальный размер тела кэша
            options.UseCaseSensitivePaths = true; // учитывать регистр в путях
        });

        services.AddScoped<IService<OrderModel>, OrderService>();
        services.AddScoped<IService<ItemModel>, ItemService>();
        services.AddScoped<IOrderItemService, OrderItemService>();
        services.AddScoped<IOrderItemRepositroy, OrderItemRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IRepository<ItemEntity>, ItemRepository>();

        services.AddSwaggerGen();
        services.AddHttpContextAccessor();
        services.AddMvc();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IHostApplicationLifetime lifetime)
    {


        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
        }

        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("ru-RU"),
            SupportedCultures = new[] { new CultureInfo("ru-RU") },
            SupportedUICultures = new[] { new CultureInfo("ru-RU") }
        });


        app.UseRouting();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}