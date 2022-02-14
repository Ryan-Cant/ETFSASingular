Public Class FAQVM
  Inherits ETViewModel(Of FAQVM)

#Region "Properties"

  Public Shared Property FAQListProperty As Csla.PropertyInfo(Of ET.Lib.Maintenance.FAQList) =
   RegisterProperty(Of ET.Lib.Maintenance.FAQList)(Function(c) c.FAQList)

  Public Property FAQList As ET.Lib.Maintenance.FAQList
    Get
      Return GetProperty(FAQListProperty)
    End Get
    Set(value As ET.Lib.Maintenance.FAQList)
      LoadProperty(FAQListProperty, value)
    End Set
  End Property

#End Region


  Protected Overrides Sub Setup()
    MyBase.Setup()
    FAQList = ET.Lib.Maintenance.FAQList.GetFAQList()

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command

      Case "Save"
        ' Dim mFAQList As New ET.Lib.Maintenance.FAQList
        If FAQList Is Nothing Then
          FAQList = ET.Lib.Maintenance.FAQList.NewFAQList
        End If
        With TrySave(FAQList, True, True)
          If .Success Then
            ' mFAQList = CType(.SavedObject, ET.Lib.Maintenance.FAQList)
            LoadProperty(FAQListProperty, ET.Lib.Maintenance.FAQList.GetFAQList())
          End If

        End With
      Case "Undo"
        LoadProperty(FAQListProperty, ET.Lib.Maintenance.FAQList.GetFAQList())

    End Select
  End Sub


End Class
