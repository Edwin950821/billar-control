Namespace MonasteryBillarVB.Models

    Public Enum EstadoPartida
        EN_CURSO
        FINALIZADA
    End Enum

    Public Class Partida
        Public Property Id As Integer
        Public Property MesaBillarId As Integer
        Public Property MesaBillar As MesaBillar
        Public Property NombreCliente As String
        Public Property HoraInicio As DateTime
        Public Property HoraFin As DateTime?
        Public Property PrecioPorHora As Decimal
        Public Property MinutosCobrados As Integer
        Public Property Total As Decimal
        Public Property Estado As EstadoPartida = EstadoPartida.EN_CURSO
        Public Property JornadaFecha As Date
        Public Property CreadoEn As DateTime = DateTime.Now
    End Class

End Namespace
