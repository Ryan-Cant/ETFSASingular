Public Class Main
  Inherits Singular.Service.ServiceBase

  Public Const SchedulerVersionNo = "1.1.6"

  Protected Overrides Sub AddServerPrograms()

    'Log file breaks things... Cannot write to log file cause its being used by another process.
    'WriteProgress("LoggingEnabled = False")
    Singular.Service.LogFile.LoggingEnabled = False


    Me.AddProgram(New SystemProgram)
    Me.AddProgram(New EmailScheduledProgram)
    Me.AddProgram(New GlobalScheduleProgram)
    Me.AddProgram(New SMSScheduledProgram)
    Me.AddProgram(New HyphenScheduleProgram)
    Me.AddProgram(New StatementScheduleProgram)
    Me.AddProgram(New GlobalInstrumentScheduleProgram)
    Me.AddProgram(New TradeRequestScheduleProgram)
    Me.AddProgram(New CheckQueryScheduleProgram)

    Dim newCI As System.Globalization.CultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture.Clone()
    newCI.NumberFormat.CurrencyDecimalSeparator = "."
    newCI.NumberFormat.NumberDecimalSeparator = "."
    newCI.NumberFormat.PercentDecimalSeparator = "."
    newCI.NumberFormat.NumberGroupSeparator = " "

    System.Threading.Thread.CurrentThread.CurrentCulture = newCI

    newCI = System.Threading.Thread.CurrentThread.CurrentUICulture.Clone()
    newCI.NumberFormat.CurrencyDecimalSeparator = "."
    newCI.NumberFormat.NumberDecimalSeparator = "."
    newCI.NumberFormat.PercentDecimalSeparator = "."
    newCI.NumberFormat.NumberGroupSeparator = " "

    System.Threading.Thread.CurrentThread.CurrentUICulture = newCI


  End Sub

  Protected Overrides Sub PreSetup()
    MyBase.PreSetup()

    Singular.Settings.OverridingPath = IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)
    'Singular.Settings.OverridingPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) & "\CoreSharesService"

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

  Protected Overrides Function HideConnectionPassword() As Boolean
    Return True
  End Function

  ' The main entry point for the process
  <MTAThread()> _
  <System.Diagnostics.DebuggerNonUserCode()> _
  Shared Sub Main()
    Dim ServicesToRun() As System.ServiceProcess.ServiceBase

    ServicesToRun = New System.ServiceProcess.ServiceBase() {New Main}

    System.ServiceProcess.ServiceBase.Run(ServicesToRun)
  End Sub

End Class
