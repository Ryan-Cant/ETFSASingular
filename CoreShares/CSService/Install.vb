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

    End Sub

  End Class

End Namespace
