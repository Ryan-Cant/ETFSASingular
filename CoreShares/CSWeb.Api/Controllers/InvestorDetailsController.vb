Imports System.Net
Imports System.Web.Http

Public Class InvestorDetailsController
    Inherits ApiController

  ' GET api/investordetails
  <AllowAnonymous>
  Public Function GetValues() As IEnumerable(Of String)
    Return New String() {"value1", "value2"}
  End Function

  ' GET api/investordetails/5
  <AuthorisationFilter>
  Public Function GetValue(ByVal id As Integer) As String
    Return "value"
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
