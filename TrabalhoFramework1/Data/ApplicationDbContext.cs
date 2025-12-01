using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrabalhoFramework1.Models;
using Microsoft.AspNetCore.Identity;
using TrabalhoFramework1.Models.ViewModels;

namespace TrabalhoFramework1.Data
{
    public class ApplicationDbContext : IdentityDbContext<UsuarioBase>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Funcionario> Funcionarios { get; set; } = null!;
        public DbSet<Produto> Produtos { get; set; } = null!;
        public DbSet<EquipamentoAlugavel> EquipamentosAlugaveis { get; set; } = null!;
        public DbSet<Venda> Vendas { get; set; } = null!;
        public DbSet<Aluguel> Alugueis { get; set; } = null!;
        public DbSet<Pagamento> Pagamentos { get; set; } = null!;
        public DbSet<ItemVenda> ItensVenda { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityUser>();

            modelBuilder.Entity<UsuarioBase>().ToTable("Usuarios");

            modelBuilder.Entity<UsuarioBase>()
                .HasDiscriminator<string>("TipoUsuario")
                .HasValue<Cliente>("Cliente")
                .HasValue<Funcionario>("Funcionario");

            modelBuilder.Entity<Venda>()
                .HasOne(v => v.Pagamento)
                .WithOne(p => p.Venda)
                .HasForeignKey<Pagamento>(p => p.VendaId);

            modelBuilder.Entity<Aluguel>()
                .HasOne(a => a.Pagamento)
                .WithOne(p => p.Aluguel)
                .HasForeignKey<Pagamento>(p => p.AluguelId);

            modelBuilder.Entity<Aluguel>()
                .Property(a => a.ValorTotal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<EquipamentoAlugavel>()
                .Property(e => e.ValorMensal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ItemVenda>()
                .Property(i => i.PrecoUnitario)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Pagamento>()
                .Property(p => p.Valor)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Venda>()
                .Property(v => v.ValorTotal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Produto>()
                .Property(p => p.PrecoVenda)
                .HasColumnType("decimal(18,2)");
        }
public DbSet<TrabalhoFramework1.Models.ViewModels.ClienteViewModel> ClienteViewModel { get; set; } = default!;
    }
}