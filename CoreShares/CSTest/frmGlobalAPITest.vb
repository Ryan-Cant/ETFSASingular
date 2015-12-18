Public Class frmGlobalAPITest

  Public Sub New()

    ' This call is required by the designer.
    InitializeComponent()

    ' Add any initialization after the InitializeComponent() call.
    Singular.Settings.SetConnectionString("server=singularjhbdev2\sql2012;Integrated Security=true;database=CoreShares")

  End Sub

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    'CSLib.API.GlobalAPI.GetCountries()
    CSLib.API.ThisIsMeAPI.GetPerson()
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.ON_USER_LOGIN, "TIM_8279B571-EA7A3C35-4B5789F0")
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.ON_USER_INFORMATION_UPDATE, "TIM_8279B571-EA7A3C35-4B5789F0")
    CSLib.API.ThisIsMeAPI.GetAvailableModulesMethods()
    CSLib.API.ThisIsMeAPI.IDCheck("5512120169080")
    CSLib.API.ThisIsMeAPI.IDCheck("8303195068085")
    CSLib.API.ThisIsMeAPI.Invite()
    CSLib.API.ThisIsMeAPI.Append()
    'CSLib.API.GlobalAPI.PostPerson()
    ' CSLib.API.GlobalAPI.GetContractOptions()
    'CSLib.API.GlobalAPI.GetPeopleOptions()
    'CSLib.API.GlobalAPI.GetStatement()
    'CSLib.API.Banks.PostBankAccount("8303195068085")
    'CSLib.API.Banks.GetBankAccountOptions()

    'CSLib.API.Instructions.SubmitTrade.

    MsgBox("Done")
  End Sub

End Class