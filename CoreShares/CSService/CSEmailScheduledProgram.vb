Imports CSLib

Public Class CSEmailScheduledProgram
  Inherits Singular.Service.EmailScheduleBase

  Public Sub New()
    MyBase.New("Email Sender", 2)
  End Sub

  Protected Overrides Function DefaultMailCredential() As Singular.Emails.SingularMailSettings.MailCredential
    Return New Singular.Emails.SingularMailSettings.MailCredential() With {.FromServer = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailServer,
                                                                           .FromAddress = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailAddress,
                                                                           .FromPassword = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword,
                                                                           .FromAccount = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername}
  End Function

  Protected Overrides Function ProgressReportFrequency() As Singular.Service.EmailScheduleBase.ProgressReportFrequencyType
    Return ProgressReportFrequencyType.Only_When_Emails_Are_Sent
  End Function

End Class
