Public Class Main
  Inherits Singular.Service.ServiceBase

  Public Const SchedulerVersionNo = "1.0.1"

  Protected Overrides Sub AddServerPrograms()

    'Singular.Service.LogFile.WriteLogEntry("Adding Programs")

    'Log file breaks things... Cannot write to log file cause its being used by another process.
    Singular.Service.LogFile.LoggingEnabled = False

    Me.AddProgram(New SystemProgram)
    Me.AddProgram(New CSEmailScheduledProgram)

  End Sub

  Protected Overrides ReadOnly Property ServiceDescription As String
    Get
      Return "CoreShares"
    End Get
  End Property

  Protected Overrides ReadOnly Property VersionNo As String
    Get
      Return SchedulerVersionNo
    End Get
  End Property

  ' The main entry point for the process
  <MTAThread()> _
  <System.Diagnostics.DebuggerNonUserCode()> _
  Shared Sub Main()
    Dim ServicesToRun() As System.ServiceProcess.ServiceBase

    ServicesToRun = New System.ServiceProcess.ServiceBase() {New Main}

    System.ServiceProcess.ServiceBase.Run(ServicesToRun)
  End Sub

End Class
