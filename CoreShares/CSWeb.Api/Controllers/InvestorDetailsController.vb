Imports System.Net
Imports System.Web.Http

Public Class InvestorDetailsController
    Inherits ApiController


  <AuthorisationFilter>
  Public Function GetValues(Optional ByVal id As Integer = 0) As CSLib.Investor
    Dim Investor As CSLib.Investors.Investor = CSLib.Investors.InvestorList.GetInvestorList(id)
    Dim Inv As New CSLib.Investor With {.InvestorID = Investor.InvestorID,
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

  '' POST api/investordetails
  '<AuthorisationFilter>
  'Public Sub PostValue(<FromBody()> ByVal value As String)

  'End Sub

  '' PUT api/investordetails/5
  '<AuthorisationFilter>
  'Public Sub PutValue(ByVal id As Integer, <FromBody()> ByVal value As String)

  'End Sub

  '' DELETE api/investordetails/5
  '<AuthorisationFilter>
  'Public Sub DeleteValue(ByVal id As Integer)

  'End Sub
End Class
