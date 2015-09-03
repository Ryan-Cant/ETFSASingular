Public Class Maintenance
  Inherits Singular.Web.PageBase(Of MaintenanceVM)

End Class

Public Class MaintenanceVM
  Inherits Singular.Web.MaintenanceHelpers.MaintenanceVM

  Protected Overrides Sub Setup()
    MyBase.Setup()

    'TODO: Add Maintenance pages here.
    'Please don't leave any commented out text here!

    With AddMainSection("General")

      '.AddMaintenancePage(Of CSLib.Maintenance.List)("Display Name")

    End With

  End Sub

End Class
