Imports System.Net

Public Class Main
  Inherits Singular.Service.ServiceBase

  Public Const SchedulerVersionNo = "2.0.4.0"

  Protected Overrides Sub AddServerPrograms()

    'Log file breaks things... Cannot write to log file cause its being used by another process.
    'WriteProgress("LoggingEnabled = False")
    Singular.Service.LogFile.LoggingEnabled = False

    Dim mc = New Singular.Emails.SingularMailSettings.MailCredential()
    mc.FriendlyFrom = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername
    mc.FromAccount = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername
    mc.FromPassword = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword
    mc.FromAddress = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername
    mc.FromServer = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailServer

    Me.AddProgram(New SystemProgram)
    Me.AddProgram(New EmailScheduledProgram(mc))
    Me.AddProgram(New GlobalScheduleProgram)
    Me.AddProgram(New SMSScheduledProgram)
    Me.AddProgram(New HyphenScheduleProgram)
    Me.AddProgram(New StatementScheduleProgram)
    Me.AddProgram(New TAUSynchronisationScheduleProgram)
    Me.AddProgram(New TradeRequestScheduleProgram)
    Me.AddProgram(New CheckQueryScheduleProgram)
    Me.AddProgram(New InvestorDocumentImporter)
    Me.AddProgram(New RecurringTradeRequestDiscrepancyChecker)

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

    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11

    Singular.Settings.OverridingPath = IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)

  End Sub

  Protected Overrides ReadOnly Property ServiceDescription As String
    Get
      Return "EtfSA"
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
  <MTAThread()>
  <System.Diagnostics.DebuggerNonUserCode()>
  Shared Sub Main()
    Dim ServicesToRun() As System.ServiceProcess.ServiceBase

    ServicesToRun = New System.ServiceProcess.ServiceBase() {New Main}

    System.ServiceProcess.ServiceBase.Run(ServicesToRun)
  End Sub

End Class
