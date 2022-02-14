Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class OperatorCommentsVM
  Inherits ETViewModel(Of OperatorCommentsVM)


#Region "Properties"

  Public Shared Property UserCommentListProperty As Csla.PropertyInfo(Of ET.Lib.CallCentre.UserCommentList) =
    RegisterProperty(Of ET.Lib.CallCentre.UserCommentList)(Function(c) c.UserCommentList)

  Public Property UserCommentList As ET.Lib.CallCentre.UserCommentList
    Get
      Return GetProperty(UserCommentListProperty)
    End Get
    Set(value As ET.Lib.CallCentre.UserCommentList)
      LoadProperty(UserCommentListProperty, value)
    End Set
  End Property

  Public Property InvestorID As Integer


#End Region

  Protected Overrides Sub Setup()
    MyBase.Setup()
    UserCommentList = ET.Lib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command

      Case "Save"

        Dim mUserCommentList As New ET.Lib.CallCentre.UserCommentList
        With TrySave(UserCommentList, True, True)
          If .Success Then
            mUserCommentList = CType(.SavedObject, ET.Lib.CallCentre.UserCommentList)
            LoadProperty(UserCommentListProperty, ET.Lib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today))
          End If

        End With

      Case "Undo"
        LoadProperty(UserCommentListProperty, ET.Lib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today))

      Case "CallAPI"
        Dim Investor As ET.Lib.Investors.Investor = ET.Lib.Investors.Investor.GetInvestor(InvestorID)
        ET.Lib.Integration.InvestorIntegration.CreateInvestorPortfolios(Investor)

    End Select
  End Sub


End Class
