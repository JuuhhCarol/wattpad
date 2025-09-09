using Microsoft.EntityFrameworkCore;
namespace wattpad.Models;
    public class wattpadDbContext : DbContext
    {
        // Construtor
        public wattpadDbContext(DbContextOptions<wattpadDbContext> options) : base(options)
        {
        }

        // DbSets - propriedades da classe, representam as tabelas no banco
        public DbSet<User> Users => Set<User>();
        public DbSet<Fanfic> Fanfics => Set<Fanfic>();
        public DbSet<List> Lists => Set<List>();

        // Configurações avançadas do modelo
        protected override void OnModelCreating(ModelBuilder model)
        {
            // User → Fanfic (1:N)
            model.Entity<User>()
                .HasMany(u => u.Fanfics)   // Um usuário tem muitas fanfics
                .WithOne(f => f.User)      // Cada fanfic tem um usuário
                .HasForeignKey(f => f.UserId)  // A chave estrangeira está em Fanfic
                .OnDelete(DeleteBehavior.NoAction);  // Ao deletar usuário, não apaga fanfics

            // User → List (1:N)
            model.Entity<User>()
                .HasMany(u => u.Lists)     // Um usuário tem muitas listas
                .WithOne(l => l.User)      // Cada lista pertence a um usuário
                .HasForeignKey(l => l.UserId) // Chave estrangeira na List
                .OnDelete(DeleteBehavior.NoAction); // Ao deletar usuário, não apaga listas

            // List → Fanfic (1:N)
            model.Entity<List>()
                .HasMany(l => l.Fanfics)   // Uma lista tem muitas fanfics
                .WithOne(f => f.List)      // Cada fanfic pode estar em uma lista
                .HasForeignKey(f => f.ListId) // Chave estrangeira na Fanfic
                .OnDelete(DeleteBehavior.NoAction); // Ao excluir lista, não apaga fanfics
        }
    }
    
