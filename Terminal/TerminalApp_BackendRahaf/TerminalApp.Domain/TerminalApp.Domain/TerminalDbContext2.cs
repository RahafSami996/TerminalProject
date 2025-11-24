using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Domain.TerminalApp.Domain;

public partial class TerminalDbContext2 : DbContext
{
    public TerminalDbContext2()
    {
    }

    public TerminalDbContext2(DbContextOptions<TerminalDbContext2> options)
        : base(options)
    {
    }

    public virtual DbSet<UserLevel> UserLevels { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=83.101.151.154;Database=TIS;User Id=sa;Password=P@$$w0rd@SQL;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Arabic_CS_AS");

        modelBuilder.Entity<UserLevel>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LevelId });

            entity.ToTable("UserLevel");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
