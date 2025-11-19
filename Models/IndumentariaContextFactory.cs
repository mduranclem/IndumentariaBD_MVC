using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace IndumentariaBD_MVC.Models
{
    // Esta clase le enseña a las herramientas de migración cómo crear el Contexto.
    public class IndumentariaContextFactory : IDesignTimeDbContextFactory<IndumentariaContext>
    {
        public IndumentariaContext CreateDbContext(string[] args)
        {
            // 1. Cargar la configuración desde el archivo appsettings.json
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // 2. Obtener la cadena de conexión
            string connectionString = configuration.GetConnectionString("DefaultConnection");

            // 3. Configurar el DbContext para SQL Server
            var builder = new DbContextOptionsBuilder<IndumentariaContext>();
            builder.UseSqlServer(connectionString);

            // 4. Devolver la instancia del Contexto
            return new IndumentariaContext(builder.Options);
        }
    }
}
