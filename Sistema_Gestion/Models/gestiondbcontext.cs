namespace Sistema_Gestion.Models

{
    using Microsoft.EntityFrameworkCore;
    public class gestiondbcontext : DbContext
    {
        public gestiondbcontext(DbContextOptions<gestiondbcontext> options) : base(options)
        {

        }

        public DbSet<eventosModel> eventos { get; set; }// DbSet para eventos

        public DbSet<participantesModel> participantesModels { get; set; }//    
    }

}

