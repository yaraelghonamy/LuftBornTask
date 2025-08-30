using Course.Registration.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Registration.Data
{
    public class RegistrationDBContext : DbContext
    {

        public RegistrationDBContext(DbContextOptions<RegistrationDBContext> options) : base(options) { }
        public DbSet<Courses> Courses { get; set; }
    }
}
