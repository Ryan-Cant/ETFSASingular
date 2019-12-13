Public Class FAQVM
  Inherits ETViewModel(Of FAQVM)

#Region "Properties"

  Public Shared Property FAQListProperty As Csla.PropertyInfo(Of ETLib.Maintenance.FAQList) =
   RegisterProperty(Of ETLib.Maintenance.FAQList)(Function(c) c.FAQList)

  Public Property FAQList As ETLib.Maintenance.FAQList
    Get
      Return GetProperty(FAQListProperty)
    End Get
    Set(value As ETLib.Maintenance.FAQList)
      LoadProperty(FAQListProperty, value)
    End Set
  End Property

#End Region


  Protected Overrides Sub Setup()
    MyBase.Setup()
    FAQList = ETLib.Maintenance.FAQList.GetFAQList()

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command

      Case "Save"
        ' Dim mFAQList As New ETLib.Maintenance.FAQList
        If FAQList Is Nothing Then
          FAQList = ETLib.Maintenance.FAQList.NewFAQList
        End If
        With TrySave(FAQList, True, True)
          If .Success Then
            ' mFAQList = CType(.SavedObject, ETLib.Maintenance.FAQList)
            LoadProperty(FAQListProperty, ETLib.Maintenance.FAQList.GetFAQList())
          End If

        End With
      Case "Undo"
        LoadProperty(FAQListProperty, ETLib.Maintenance.FAQList.GetFAQList())

    End Select
  End Sub


End Class
