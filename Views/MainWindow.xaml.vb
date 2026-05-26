Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Threading
Imports MonasteryBillarVB.Data
Imports MonasteryBillarVB.Models
Imports Microsoft.EntityFrameworkCore

Namespace MonasteryBillarVB.Views

    Partial Class MainWindow
        Inherits Window

        Private _timer As DispatcherTimer

        Public Sub New()
            InitializeComponent()
            InicializarBaseDeDatos()
            IniciarTimer()
            CargarMesas()
        End Sub

        Private Sub InicializarBaseDeDatos()
            Using db As New BillarDbContext()
                db.Database.EnsureCreated()
            End Using
        End Sub

        Private Sub IniciarTimer()
            _timer = New DispatcherTimer()
            _timer.Interval = TimeSpan.FromSeconds(1)
            AddHandler _timer.Tick, AddressOf Timer_Tick
            _timer.Start()
        End Sub

        Private Sub Timer_Tick(sender As Object, e As EventArgs)
            TxtFecha.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm:ss",
                                                  New Globalization.CultureInfo("es-CO"))
        End Sub

        Private Sub CargarMesas()
            PanelMesas.Children.Clear()
            Using db As New BillarDbContext()
                Dim mesas = db.MesasBillar.Where(Function(m) m.Activo).
                               Include(Function(m) m.Partidas).
                               OrderBy(Function(m) m.Numero).ToList()
                For Each mesa In mesas
                    Dim card = CrearCardMesa(mesa)
                    PanelMesas.Children.Add(card)
                Next
            End Using
        End Sub

        Private Function CrearCardMesa(mesa As MesaBillar) As Border
            Dim partidaActiva = mesa.Partidas?.FirstOrDefault(
                Function(p) p.Estado = EstadoPartida.EN_CURSO)
            Dim ocupada = partidaActiva IsNot Nothing

            Dim card As New Border()
            card.Width = 200
            card.Height = 220
            card.Margin = New Thickness(8)
            card.Background = New SolidColorBrush(
                If(ocupada, Color.FromRgb(34, 197, 94), Color.FromRgb(26, 26, 26)))
            card.CornerRadius = New CornerRadius(12)
            card.Padding = New Thickness(16)
            card.Cursor = Cursors.Hand

            Dim stack As New StackPanel()
            stack.Orientation = Orientation.Vertical

            Dim lblNumero As New TextBlock()
            lblNumero.Text = mesa.Nombre
            lblNumero.FontSize = 18
            lblNumero.FontWeight = FontWeights.Bold
            lblNumero.Foreground = Brushes.White
            lblNumero.Margin = New Thickness(0, 0, 0, 4)
            stack.Children.Add(lblNumero)

            Dim lblEstado As New TextBlock()
            lblEstado.Text = If(ocupada, "OCUPADA", "DISPONIBLE")
            lblEstado.FontSize = 12
            lblEstado.Foreground = New SolidColorBrush(
                If(ocupada, Color.FromArgb(255, 255, 255, 255), Color.FromArgb(180, 161, 161, 170)))
            stack.Children.Add(lblEstado)

            Dim lblPrecio As New TextBlock()
            lblPrecio.Text = $"${mesa.PrecioPorHora:N0}/hora"
            lblPrecio.FontSize = 11
            lblPrecio.Foreground = New SolidColorBrush(Color.FromArgb(150, 255, 255, 255))
            lblPrecio.Margin = New Thickness(0, 4, 0, 12)
            stack.Children.Add(lblPrecio)

            If ocupada Then
                Dim lblCliente As New TextBlock()
                lblCliente.Text = partidaActiva.NombreCliente
                lblCliente.FontSize = 13
                lblCliente.Foreground = Brushes.White
                lblCliente.TextWrapping = TextWrapping.Wrap
                stack.Children.Add(lblCliente)

                Dim lblTiempo As New TextBlock()
                Dim minutos = CInt(DateTime.Now.Subtract(partidaActiva.HoraInicio).TotalMinutes)
                lblTiempo.Text = $"{minutos} min"
                lblTiempo.FontSize = 12
                lblTiempo.Foreground = New SolidColorBrush(Color.FromArgb(200, 255, 255, 255))
                stack.Children.Add(lblTiempo)
            End If

            card.Child = stack
            AddHandler card.MouseLeftButtonUp, Sub(s, ev) MesaClick(mesa.Id, ocupada)
            Return card
        End Function

        Private Sub MesaClick(mesaId As Integer, ocupada As Boolean)
            If ocupada Then
                Dim dlg As New Views.FinalizarPartidaDialog(mesaId)
                dlg.Owner = Me
                If dlg.ShowDialog() = True Then CargarMesas()
            Else
                Dim dlg As New Views.IniciarPartidaDialog(mesaId)
                dlg.Owner = Me
                If dlg.ShowDialog() = True Then CargarMesas()
            End If
        End Sub

        Private Sub BtnAgregarMesa_Click(sender As Object, e As RoutedEventArgs)
            Dim dlg As New Views.AgregarMesaDialog()
            dlg.Owner = Me
            If dlg.ShowDialog() = True Then CargarMesas()
        End Sub

    End Class

End Namespace
