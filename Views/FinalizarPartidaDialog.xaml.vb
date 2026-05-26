Imports System.Windows
Imports System.Windows.Controls
Imports MonasteryBillarVB.Data
Imports MonasteryBillarVB.Models
Imports Microsoft.EntityFrameworkCore

Namespace MonasteryBillarVB.Views

    Partial Class FinalizarPartidaDialog
        Inherits Window

        Private ReadOnly _mesaId As Integer
        Private _partida As Partida

        Public Sub New(mesaId As Integer)
            InitializeComponent()
            _mesaId = mesaId
            CargarInfo()
        End Sub

        Private Sub CargarInfo()
            Using db As New BillarDbContext()
                _partida = db.Partidas.Include(Function(p) p.MesaBillar).
                              FirstOrDefault(Function(p) p.MesaBillarId = _mesaId AndAlso
                                                         p.Estado = EstadoPartida.EN_CURSO)
                If _partida Is Nothing Then
                    DialogResult = False
                    Return
                End If

                TxtTitulo.Text = _partida.MesaBillar.Nombre
                TxtCliente.Text = $"Cliente: {_partida.NombreCliente}"

                Dim duracion = DateTime.Now.Subtract(_partida.HoraInicio)
                Dim minutos = CInt(Math.Ceiling(duracion.TotalMinutes))
                Dim total = Math.Round(minutos * (_partida.PrecioPorHora / 60))

                TxtTiempo.Text = $"{minutos} min"
                TxtTotal.Text = $"${total:N0}"
            End Using
        End Sub

        Private Sub BtnFinalizar_Click(sender As Object, e As RoutedEventArgs)
            Using db As New BillarDbContext()
                Dim partida = db.Partidas.Find(_partida.Id)
                Dim horaFin = DateTime.Now
                Dim duracion = horaFin.Subtract(partida.HoraInicio)
                Dim minutos = CInt(Math.Ceiling(duracion.TotalMinutes))
                Dim total = Math.Round(minutos * (partida.PrecioPorHora / 60))

                partida.HoraFin = horaFin
                partida.MinutosCobrados = minutos
                partida.Total = total
                partida.Estado = EstadoPartida.FINALIZADA
                db.SaveChanges()
            End Using
            DialogResult = True
        End Sub

        Private Sub BtnCancelar_Click(sender As Object, e As RoutedEventArgs)
            DialogResult = False
        End Sub

    End Class

End Namespace
