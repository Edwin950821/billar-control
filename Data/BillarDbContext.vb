Imports Microsoft.EntityFrameworkCore
Imports MonasteryBillarVB.Models

Namespace MonasteryBillarVB.Data

    Public Class BillarDbContext
        Inherits DbContext

        Public Property MesasBillar As DbSet(Of MesaBillar)
        Public Property Partidas As DbSet(Of Partida)
        Public Property JornadasDiarias As DbSet(Of JornadaDiaria)

        Protected Overrides Sub OnConfiguring(optionsBuilder As DbContextOptionsBuilder)
            Dim connectionString As String =
                "Server=(localdb)\MSSQLLocalDB;Database=MonasteryBillar;Trusted_Connection=True;"
            optionsBuilder.UseSqlServer(connectionString)
        End Sub

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            modelBuilder.Entity(Of MesaBillar)().Property(Function(m) m.PrecioPorHora).HasPrecision(18, 2)
            modelBuilder.Entity(Of Partida)().Property(Function(p) p.PrecioPorHora).HasPrecision(18, 2)
            modelBuilder.Entity(Of Partida)().Property(Function(p) p.Total).HasPrecision(18, 2)
            modelBuilder.Entity(Of Partida)().Property(Function(p) p.Estado).HasConversion(Of String)()
        End Sub

    End Class

End Namespace
