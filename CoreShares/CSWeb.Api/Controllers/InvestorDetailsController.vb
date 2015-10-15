Imports System.Net
Imports System.Web.Http

Public Class InvestorDetailsController
    Inherits ApiController

  ' GET api/Register
  <AllowAnonymous>
  Public Function Register(FirstName As String, EmailAddress As String, Password As String) As IEnumerable(Of String)
    Return New Register With {.FirstName = FirstName, .EmailAddress = EmailAddress, .Password = ""}
  End Function

  '' GET api/investordetails
  '<AllowAnonymous>
  'Public Function GetValues() As IEnumerable(Of String)
  '  Return New String() {"TestValue1", "TestValue2"}

  'End Function

  ' GET api/investordetails/5
  '<AuthorisationFilter>
  <AllowAnonymous>
  Public Function GetValues(ByVal id As Integer) As Investor
    Dim Investor As CSLib.Investors.Investor = CSLib.Investors.InvestorList.GetInvestorList(0)
    Dim Inv As New Investor With {.FirstName = Investor.FirstName,
                                  .EmailAddress = Investor.EmailAddress,
                                  .CellNo = Investor.CellNo}

    Return Inv
  End Function

  ' POST api/investordetails
  <AuthorisationFilter>
  Public Sub PostValue(<FromBody()> ByVal value As String)

  End Sub

  ' PUT api/investordetails/5
  <AuthorisationFilter>
  Public Sub PutValue(ByVal id As Integer, <FromBody()> ByVal value As String)

  End Sub

  ' DELETE api/investordetails/5
  <AuthorisationFilter>
  Public Sub DeleteValue(ByVal id As Integer)

  End Sub
End Class
