using Microsoft.EntityFrameworkCore;
using sample.api.Data;

namespace sample.api
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite("Data Source=app.db"));
        }

    }
}
