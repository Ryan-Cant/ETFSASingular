Imports System.ServiceProcess
Imports System.ComponentModel

Namespace Installer
  <RunInstaller(True)> Public Class ProjectInstaller
    Inherits System.Configuration.Install.Installer

    Private serviceInstaller As ServiceInstaller
    Private processInstaller As ServiceProcessInstaller
    Private Const SchedulerServiceName As String = "CoreShares.Service"

    Public Sub New()
      ' Setup Base Class
      MyBase.New()

      'Instantiate Installers
      processInstaller = New ServiceProcessInstaller()
      serviceInstaller = New ServiceInstaller()

      'Configure Installers
      processInstaller.Account = ServiceAccount.User
      'processInstaller.Username = "Singular\CGunther"
      'processInstaller.Password = ""
      'Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword.ToString

      serviceInstaller.StartType = ServiceStartMode.Automatic
      serviceInstaller.ServiceName = SchedulerServiceName
      'serviceInstaller.ServicesDependedOn = New String() {"MSSQL$SQL2012"}

      'Add them to the list of installers to install
      Installers.Add(serviceInstaller)
      Installers.Add(processInstaller)
    End Sub

  End Class

End Namespace
