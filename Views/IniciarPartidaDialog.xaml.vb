Imports System.Windows
Imports System.Windows.Controls
Imports MonasteryBillarVB.Data
Imports MonasteryBillarVB.Models

Namespace MonasteryBillarVB.Views

    Partial Class IniciarPartidaDialog
        Inherits Window

        Private ReadOnly _mesaId As Integer

        Public Sub New(mesaId As Integer)
            InitializeComponent()
            _mesaId = mesaId
            Using db As New BillarDbContext()
                Dim mesa = db.MesasBillar.Find(mesaId)
                If mesa IsNot Nothing Then
                    TxtTitulo.Text = $"Iniciar en {mesa.Nombre}"
                End If
            End Using
        End Sub

        Private Sub BtnIniciar_Click(sender As Object, e As RoutedEventArgs)
            Dim cliente = TxtCliente.Text.Trim()
            If String.IsNullOrEmpty(cliente) Then
                MessageBox.Show("Ingresa el nombre del cliente.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Warning)
                Return
            End If

            Using db As New BillarDbContext()
                Dim mesa = db.MesasBillar.Find(_mesaId)
                Dim hoy = Date.Today
                Dim jornada = db.JornadasDiarias.FirstOrDefault(Function(j) j.Fecha = hoy)
                If jornada Is Nothing Then
                    jornada = New JornadaDiaria() With {.Fecha = hoy}
                    db.JornadasDiarias.Add(jornada)
                    db.SaveChanges()
                End If

                db.Partidas.Add(New Partida() With {
                    .MesaBillarId = _mesaId,
                    .NombreCliente = cliente,
                    .HoraInicio = DateTime.Now,
                    .PrecioPorHora = mesa.PrecioPorHora,
                    .Estado = EstadoPartida.EN_CURSO,
                    .JornadaFecha = hoy
                })
                db.SaveChanges()
            End Using
            DialogResult = True
        End Sub

        Private Sub BtnCancelar_Click(sender As Object, e As RoutedEventArgs)
            DialogResult = False
        End Sub

    End Class

End Namespace
