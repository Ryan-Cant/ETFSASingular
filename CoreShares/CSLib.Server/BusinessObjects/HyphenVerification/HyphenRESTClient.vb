Imports System.ComponentModel.DataAnnotations

Namespace HyphenVerification.REST

#Region "New Request"

  Public Class AvsRequest
    Inherits AvsRequestBase
    <Display(Order:=2)>
    Public Property RequestData As AvsRequestData = New AvsRequestData

    Public Class AvsRequestData
      <Display(Order:=1)>
      Public Property [operator] As String = "CoreShares"
      <Display(Order:=2)>
      Public Property accountNumber As String
      <Display(Order:=3)>
      Public Property accountType As String = "00"
      <Display(Order:=4)>
      Public Property branchCode As String
      <Display(Order:=5)>
      Public Property idNumber As String
      <Display(Order:=6)>
      Public Property initials As String
      <Display(Order:=7)>
      Public Property lastName As String
      <Display(Order:=8)>
      Public Property phoneNumber As String = ""
      <Display(Order:=9)>
      Public Property emailAddress As String = ""
      <Display(Order:=10)>
      Public Property userReference As String
    End Class
  End Class

  Public Class AvsRequstResponse
    Inherits AvsResponseBase
    Public Property Response As AvsResponseData = New AvsResponseData
  End Class

  'Public Class AvsRequestResponseData
  '  Inherits AvsResponseDataBase
  '  Public Property messageCode As String
  '  Public Property messageDescription As String
  'End Class

#End Region

#Region "Search Existing"

  Public Class AvsSearch
    Inherits AvsRequestBase
    <Display(Order:=2)>
    Public Property RequestData As AvsSearchData = New AvsSearchData

    Public Class AvsSearchData
      Public Property transactionReference As String
    End Class
  End Class

  Public Class AvsSearchResponse
    Inherits AvsResponseBase
    Public Property item As List(Of AvsResponseData) = New List(Of AvsResponseData)
  End Class

  'Public Class AvsSearchResponseData
  '  Inherits AvsResponseDataBase
  '  Public Property captureDate As DateTime
  'End Class

#End Region

  Public Class AvsRequestBase
    <Display(Order:=1)>
    Public Property Authorisation As Authorisation = New Authorisation
  End Class

  Public Class AvsResponseBase
    Public Property success As Boolean
    Public Property errmsg As String
    Public Property count As Integer
  End Class

  Public Class AvsResponseData
    Public Property [Operator] As String
    Public Property accountNumber As String
    Public Property accountType As String
    Public Property branchCode As String
    Public Property idNumber As String
    Public Property initials As String
    Public Property lastName As String
    Public Property phoneNumber As String
    Public Property emailAddress As String
    Public Property userReference As String
    Public Property accountExists As String
    Public Property accountIdMatch As String
    Public Property initialMatch As String
    Public Property lastNameMatch As String
    Public Property accountOpen As String
    Public Property accountAcceptsCredits As String
    Public Property accountAcceptsDebits As String
    Public Property accountOpenGtThreeMonths As String
    Public Property phoneValid As String
    Public Property emailValid As String
    Public Property transactionReference As String
    Public Property messageCode As String = ""
    Public Property messageDescription As String = ""
    Public Property captureDate As DateTime
  End Class

  Public Class Authorisation
    <Display(Order:=1)>
    Public Property AccessKey As String
    <Display(Order:=2)>
    Public Property RequestToken As String
    <Display(Order:=3)>
    Public Property RequestDateTime As String
  End Class

End Namespace
