Imports System.Windows
Imports MonasteryBillarVB.Views

Namespace MonasteryBillarVB

    Module Startup

        <STAThread>
        Sub Main()
            Dim app As New Application()
            app.Run(New MainWindow())
        End Sub

    End Module

End Namespace
