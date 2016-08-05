Public Class FAQVM
  Inherits CSViewModel(Of FAQVM)

#Region "Properties"

  Public Shared Property FAQListProperty As Csla.PropertyInfo(Of CSLib.Maintenance.FAQList) = _
   RegisterProperty(Of CSLib.Maintenance.FAQList)(Function(c) c.FAQList)

  Public Property FAQList As CSLib.Maintenance.FAQList
    Get
      Return GetProperty(FAQListProperty)
    End Get
    Set(value As CSLib.Maintenance.FAQList)
      LoadProperty(FAQListProperty, value)
    End Set
  End Property

#End Region


  Protected Overrides Sub Setup()
    MyBase.Setup()
    FAQList = CSLib.Maintenance.FAQList.GetFAQList()

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command

      Case "Save"
        ' Dim mFAQList As New CSLib.Maintenance.FAQList
        If FAQList Is Nothing Then
          FAQList = CSLib.Maintenance.FAQList.NewFAQList
        End If
        With TrySave(FAQList, True, True)
          If .Success Then
            ' mFAQList = CType(.SavedObject, CSLib.Maintenance.FAQList)
            LoadProperty(FAQListProperty, CSLib.Maintenance.FAQList.GetFAQList())
          End If

        End With
      Case "Undo"
        LoadProperty(FAQListProperty, CSLib.Maintenance.FAQList.GetFAQList())

    End Select
  End Sub


End Class
