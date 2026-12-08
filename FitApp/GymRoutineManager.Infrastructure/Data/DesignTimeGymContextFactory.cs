using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GymRoutineManager.Infrastructure.Data
{
    public class DesignTimeGymContextFactory : IDesignTimeDbContextFactory<GymContext>
    {
        public GymContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GymContext>();

            var conexion = Environment.GetEnvironmentVariable("FITAPP_CONNECTION")
    ?? throw new InvalidOperationException("Falta configurar la conexion");

            optionsBuilder.UseMySql(
                conexion,
                new MySqlServerVersion(new Version(8, 0, 0))
            );

            return new GymContext(optionsBuilder.Options);
        }
    }
}