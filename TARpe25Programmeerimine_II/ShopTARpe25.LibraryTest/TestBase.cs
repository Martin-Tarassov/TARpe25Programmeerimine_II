using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ShopTARpe25.ApplicationServices.Services;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using ShopTARpe25.LibraryTest.Mock;
using ShopTARpe25.LibraryTest.Macros;

namespace ShopTARpe25.LibraryTest
{
    // xUnit loob iga testi jaoks uue TestBase'i eksemplari, seega iga test saab
    // oma teenuste komplekti ja oma unikaalse InMemory andmebaasi.
    public abstract class TestBase : IDisposable
    {
        protected IServiceProvider ServiceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();
            services.AddScoped<IFileServices, FileServices>();
            services.AddSingleton<IHostEnvironment, MockIHostEnvironment>();

            // Unikaalne andmebaasi nimi tagab, et testid ei jaga andmeid
            string dbName = "TEST_" + Guid.NewGuid();

            services.AddDbContext<ShopTARpe25Context>(x =>
            {
                x.UseInMemoryDatabase(dbName);
                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });

            RegisterMacros(services);
        }

        public void Dispose()
        {
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        protected T Svc<T>()
        {
            return ServiceProvider.GetService<T>();
        }

        private void RegisterMacros(IServiceCollection services)
        {
            var macroBaseType = typeof(IMacros);

            var macros = macroBaseType.Assembly.GetTypes()
                 .Where(t => macroBaseType.IsAssignableFrom(t)
                 && !t.IsInterface && !t.IsAbstract);

            foreach (var macro in macros)
            {
                services.AddSingleton(macro);
            }
        }
    }
}