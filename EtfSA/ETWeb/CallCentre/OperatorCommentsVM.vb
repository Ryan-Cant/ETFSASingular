Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class OperatorCommentsVM
  Inherits ETViewModel(Of OperatorCommentsVM)


#Region "Properties"

  Public Shared Property UserCommentListProperty As Csla.PropertyInfo(Of ETLib.CallCentre.UserCommentList) =
    RegisterProperty(Of ETLib.CallCentre.UserCommentList)(Function(c) c.UserCommentList)

  Public Property UserCommentList As ETLib.CallCentre.UserCommentList
    Get
      Return GetProperty(UserCommentListProperty)
    End Get
    Set(value As ETLib.CallCentre.UserCommentList)
      LoadProperty(UserCommentListProperty, value)
    End Set
  End Property

  Public Property InvestorID As Integer


#End Region

  Protected Overrides Sub Setup()
    MyBase.Setup()
    UserCommentList = ETLib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command

      Case "Save"

        Dim mUserCommentList As New ETLib.CallCentre.UserCommentList
        With TrySave(UserCommentList, True, True)
          If .Success Then
            mUserCommentList = CType(.SavedObject, ETLib.CallCentre.UserCommentList)
            LoadProperty(UserCommentListProperty, ETLib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today))
          End If

        End With

      Case "Undo"
        LoadProperty(UserCommentListProperty, ETLib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today))

      Case "CallAPI"
        Dim Investor As ETLib.Investors.Investor = ETLib.Investors.Investor.GetInvestor(InvestorID)
        Dim Success As Boolean = False
        Dim result = ETLib.Integration.InvestorAPICall.CreateInvestor(Investor, Success)

    End Select
  End Sub


End Class
