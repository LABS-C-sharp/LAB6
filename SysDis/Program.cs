// Program.cs
using Microsoft.Extensions.DependencyInjection;
using SysDis.Data;
using SysDis.Services;

namespace SysDis.Forms;

static class Program {
   [STAThread]
   static void Main() {
      ApplicationConfiguration.Initialize();

      var services = new ServiceCollection();
      services.AddDbContext<HospitalDbContext>();
      services.AddScoped<HospitalService>();
      services.AddTransient<MainForm>();

      using var serviceProvider = services.BuildServiceProvider();

      using (var scope = serviceProvider.CreateScope()) {
         var db = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
         db.Database.EnsureCreated();
      }


      var mainForm = serviceProvider.GetRequiredService<MainForm>();
      Application.Run(mainForm);
   }
}