using Microsoft.EntityFrameworkCore;
using Shoes_Telegram_bot_WpfApp.Connect;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Shoes_Telegram_bot_WpfApp.Structure.Factory
{
    public class ServiceFactory : IServiceFactory
    {             
        public IProductService<TEntity> CreateService<TEntity>() where TEntity : class
        {
            // Получение строки подключения из App.config
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            var optionsBuilder = new DbContextOptionsBuilder<ApDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            var dbContext = new ApDbContext(optionsBuilder.Options);
            
            var repositoryType = typeof(SqlRepository<>).MakeGenericType(typeof(TEntity));
            var serviceType = typeof(ProductService<>).MakeGenericType(typeof(TEntity));
           
            var repository = Activator.CreateInstance(repositoryType, dbContext);
            var service = Activator.CreateInstance(serviceType, repository);

            return (IProductService<TEntity>)service;
        }
    }
}
