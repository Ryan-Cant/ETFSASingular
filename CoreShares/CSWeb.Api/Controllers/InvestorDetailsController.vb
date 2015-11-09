Imports System.Net
Imports System.Web.Http

Public Class InvestorDetailsController
    Inherits ApiController


  <AuthorisationFilter>
  Public Function GetValues(Optional ByVal id As Integer = 0) As Api.Models.Investor
    Dim Investor As CSLib.Investors.Investor = CSLib.Investors.InvestorList.GetInvestorList(id)
    Dim Inv As New Models.Investor With {.GUID = Investor.Guid,
                                  .FirstName = Investor.FirstName,
                                  .SecondName = Investor.SecondName,
                                  .Surname = Investor.Surname,
                                  .IDNo = Investor.IDNo,
                                  .EmailAddress = Investor.EmailAddress,
                                  .CellNo = Investor.CellNo,
                                  .BirthDate = Investor.BirthDate
                                 }

    Return Inv
  End Function

  ' POST api/investordetails
  <AuthorisationFilter>
  Public Function PostValue(<FromBody()> ByVal InvestorModel As Api.Models.Investor) As APIResponse

    Dim Inv As New CSLib.Investors.Investor

    With Inv
      .Guid = InvestorModel.GUID
      .FirstName = InvestorModel.FirstName
      .SecondName = InvestorModel.SecondName
      .Surname = InvestorModel.Surname
      .IDNo = InvestorModel.IDNo
      .EmailAddress = InvestorModel.EmailAddress
      .CellNo = InvestorModel.CellNo
      .BirthDate = InvestorModel.BirthDate
      .UserID = InvestorModel.UserID
      .InvestorTypeID = InvestorModel.InvestorTypeID
    End With

    Dim Response As New APIResponse()

    With Inv.TrySave(GetType(CSLib.Investors.InvestorList))
      Response.GUID = Inv.Guid
      'Response.ObjectType = RegisterModel.GetType.Name
      Response.Success = .Success
      If Not .Success Then

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
        APIHelpers.BuildErrorLists(ApiErrorList, Inv)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With

    Return Response
  End Function

  '' PUT api/investordetails/5
  '<AuthorisationFilter>
  'Public Sub PutValue(ByVal id As Integer, <FromBody()> ByVal value As String)

  'End Sub

  '' DELETE api/investordetails/5
  '<AuthorisationFilter>
  'Public Sub DeleteValue(ByVal id As Integer)

  'End Sub
End Class
