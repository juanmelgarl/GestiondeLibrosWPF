using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

using System.IO;
using System.Text;

namespace WpfApp4.Infrastructure
{
    public class AppdbcontextFactory : IDesignTimeDbContextFactory<Appdbcontext>
    {
        public Appdbcontext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
     .SetBasePath(Directory.GetCurrentDirectory())
     .AddJsonFile("appsettings.json", optional: false)
     .Build();

            var optionsBuilder = new DbContextOptionsBuilder<Appdbcontext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));

            return new Appdbcontext(optionsBuilder.Options);
        }
    }
}
   