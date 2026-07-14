using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerOnboarding.Entities {
    internal class AMLDBContext : DbContext{
        public AMLDBContext(DbContextOptions<AMLDBContext> options) : base(options) { }
        public DbSet<CustomerProfilingTbl> customerProfilingTbl { get; set; }

    }
}
