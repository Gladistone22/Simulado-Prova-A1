using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CadastroEstudanteApi.Data
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base (options)
        {
            
        }
        public DbSet<Models.Estudante>Estudante {get; set;}
        public object Estudantes { get; internal set; }
    }
}