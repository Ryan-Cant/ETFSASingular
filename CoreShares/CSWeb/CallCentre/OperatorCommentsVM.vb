Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class OperatorCommentsVM
  Inherits CSViewModel(Of OperatorCommentsVM)


#Region "Properties"

  Public Shared Property OperatorCommentListProperty As Csla.PropertyInfo(Of CSLib.CallCentre.UserCommentList) = _
    RegisterProperty(Of CSLib.CallCentre.UserCommentList)(Function(c) c.OperatorCommentList)

  Public Property OperatorCommentList As CSLib.CallCentre.UserCommentList
    Get
      Return GetProperty(OperatorCommentListProperty)
    End Get
    Set(value As CSLib.CallCentre.UserCommentList)
      LoadProperty(OperatorCommentListProperty, value)
    End Set
  End Property


#End Region

  Protected Overrides Sub Setup()
    MyBase.Setup()

  End Sub


End Class
