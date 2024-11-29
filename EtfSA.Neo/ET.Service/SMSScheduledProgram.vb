Public Class SMSScheduledProgram
  Inherits Singular.Service.SmsScheduleBase

  Public Sub New()
    MyBase.New(4)
  End Sub

  Protected Overrides ReadOnly Property AppID As Integer
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SenderID
    End Get
  End Property

  Protected Overrides ReadOnly Property Password As String
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).Password
    End Get
  End Property

  Protected Overrides ReadOnly Property UserName As String
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).UserName
    End Get
  End Property

  Protected Overrides ReadOnly Property SenderID As String
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SenderID
    End Get
  End Property

  Public Overrides ReadOnly Property SMSProvider As Singular.SmsSending.SMSProviderType
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SMSGateway
    End Get
  End Property

  Protected Overrides ReadOnly Property From As String
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SMSFrom
    End Get
  End Property

  Public Overrides ReadOnly Property ClientReference As String
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SMSClientReference
    End Get
  End Property

  Public Overrides ReadOnly Property CallbackURL As String
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SMSCallbackURL
    End Get
  End Property

  Public Overrides ReadOnly Property ReportMask As Integer
    Get
      Return Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SMSReportMask
    End Get
  End Property

End Class