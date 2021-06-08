Imports ETLib

Public Class EmailScheduledProgram
  Inherits Singular.Service.EmailScheduleBase

  Public Sub New(ByVal mc As Singular.Emails.SingularMailSettings.MailCredential)
    MyBase.New(2, mc, Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).EnableSSL)
  End Sub

  Protected Overrides Function ProgressReportFrequency() As Singular.Service.EmailScheduleBase.ProgressReportFrequencyType
    Return ProgressReportFrequencyType.Always
  End Function

End Class
