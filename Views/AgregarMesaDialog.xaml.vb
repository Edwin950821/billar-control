Imports System.Windows
Imports System.Windows.Controls
Imports MonasteryBillarVB.Data
Imports MonasteryBillarVB.Models

Namespace MonasteryBillarVB.Views

    Partial Class AgregarMesaDialog
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub BtnGuardar_Click(sender As Object, e As RoutedEventArgs)
            Dim nombre = TxtNombre.Text.Trim()
            Dim precio As Decimal
            If String.IsNullOrEmpty(nombre) OrElse Not Decimal.TryParse(TxtPrecio.Text, precio) Then
                MessageBox.Show("Ingresa un nombre y precio validos.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Warning)
                Return
            End If

            Using db As New BillarDbContext()
                Dim ultimoNumero = If(db.MesasBillar.Any(),
                                      db.MesasBillar.Max(Function(m) m.Numero), 0)
                db.MesasBillar.Add(New MesaBillar() With {
                    .Numero = ultimoNumero + 1,
                    .Nombre = nombre,
                    .PrecioPorHora = precio,
                    .Activo = True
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
