using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebVendasMvc.Models;

namespace WebVendasMvc.Data
{
    public class WebVendasMvcContext : DbContext
    {
        public WebVendasMvcContext (DbContextOptions<WebVendasMvcContext> options)
            : base(options)
        {
        }

        public DbSet<WebVendasMvc.Models.Departemento> Departemento { get; set; } = default!;
    }
}
