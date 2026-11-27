using Autofac;
using Cortex.Mediator.DependencyInjection;
using Demo.Application.Contracts;
using Demo.Application.Features.ProductManagement.Commands;
using Demo.Infrastructure.Data;
using Demo.Infrastructure.Extentions;
using Demo.web.Code;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("Logs/log-.log", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();


try
{

    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString, x=> x.MigrationsAssembly("Demo.Infrastructure")));
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
        .AddEntityFrameworkStores<ApplicationDbContext>();
    builder.Services.AddControllersWithViews();

    //builder.Services.AddScoped<IEmailSender, TextEmailSender>();
    builder.Services.AddScoped<IEmailSender>(provider =>
    {
        return new TextEmailSender("admin@gmail.com");
    });

    #region Autofac Configuration
    //builder.Host.UseServiceProviderFactory( new Autofac.Extensions.DependencyInjection.AutofacServiceProviderFactory() );
    //builder.Host.ConfigureContainer<Autofac.ContainerBuilder>(ContainerBuilder =>
    //{
    //    ContainerBuilder.RegisterType<TextEmailSender>().As<IEmailSender>();
    //});
    #endregion

    #region Serilog Configuration
    builder.Host.UseSerilog((context, lc) => lc
        .MinimumLevel.Debug()
        .MinimumLevel.Override("microsoft", Serilog.Events.LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(context.Configuration));

    #endregion

    #region
    builder.Services.AddDependency();

    #endregion

    #region Context Mediator Configuration
    builder.Services.AddCortexMediator(
        new[] { typeof(Program), typeof(IApplicationUnitOfWork) },
        options => options.AddDefaultBehaviors()
        );

    #endregion


    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseRouting();

    app.UseAuthorization();

    app.MapStaticAssets();

    app.MapControllerRoute(
       name: "area",
       pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
       .WithStaticAssets();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    app.MapRazorPages()
       .WithStaticAssets();

    app.Run();
}
//catch (Exception ex)
//{
//    Log.Fatal(ex, "applicadtion startup failed");
//}

catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");

    Console.WriteLine(ex.ToString());

    throw;
}

finally
{
    Log.CloseAndFlush();
}