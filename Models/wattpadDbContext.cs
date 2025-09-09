using Microsoft.EntityFrameworkCore;
using wattpad.models;

namespace wattpad.Models;

// Context do banco de dados, herda DbContext do EF Core
public class wattpadDbContext(DbContextOptions options) : DbContext(options)
{
    // DbSets representam as tabelas do banco, uma para cada entidade/modelo
    public DbSet<User> Users => Set<User>();
    public DbSet<Fanfic> Fanfics => Set<Fanfic>();
    public DbSet<List> Lists => Set<List>();

// Aqui definimos configurações avançadas, como relacionamentos entre tabelas
    protected override void OnModelCreating(ModelBuilder model)
    {   // Configura relacionamento entre RoomUser e User (muitos para um)
        //Em uma relação N para N não colocar o OnDelete!!

        // User → Fanfic (1:N)
        model.Entity<User>()
            .HasMany(u => u.Fanfics) // Um usuário tem muitas fanfics
            .WithOne(f => f.User)    // Cada fanfic tem um usuário
            .HasForeignKey(f => f.UserId) // A chave estrangeira está em Fanfic
            .OnDelete(DeleteBehavior.NoAction); // Ao deletar um usuário, não delete fanfics


        // User → List (1:N)
        model.Entity<User>()
            .HasMany(u => u.Lists) // Um usuário tem muitas listas
            .WithOne(l => l.User) // Cada lista pertence a um usuário
            .HasForeignKey(l => l.UserId) // A chave estrangeira está na List
            .OnDelete(DeleteBehavior.NoAction); // Ao deletar o usuário, não apaga as listas

        // List → Fanfic (1:N)
        model.Entity<List>()
            .HasMany(l => l.fanfics)  // Uma lista tem muitas fanfics
            .WithOne(f => f.List) // Cada fanfic pode estar em uma lista
            .HasForeignKey(f => f.ListId) // A chave estrangeira está em Fanfic
            .OnDelete(DeleteBehavior.NoAction);  // Ao excluir a lista, não apague fanfics
    }
}
