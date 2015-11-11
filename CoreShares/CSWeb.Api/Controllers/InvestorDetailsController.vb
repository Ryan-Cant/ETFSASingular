Imports System.Net
Imports System.Web.Http
Imports Newtonsoft.Json.Linq

Public Class InvestorDetailsController
    Inherits ApiController


  <AuthorisationFilter>
  Public Function GetInvestor(ByVal guidString As String) As Api.Models.Investor

    Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    APIHelpers.AddCustomResponseHeaders(HttpResponse)

    'Dim x = Me.Request.Headers.GetValues("Token")

    'Dim root As JToken = JObject.Parse(JsonToken)
    'Dim Token As JToken = root("AuthToken")
    'Dim ExpireDate As JToken = root("ExpiryDate")
    'Dim User As JToken = root("ExpiryDate")

    If guidString = "" Then
      Throw New Exception("No investor exists for guid: '" & guidString & "'")
    End If

    Dim guid As Guid = guid.Parse(guidString)
    Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
    Dim Investor As CSLib.Investors.Investor

    If InvestorList.Count > 0 Then
      Investor = InvestorList(0)
    Else
      Throw New Exception("No investor exists for guid: '" & guidString & "'")
    End If

    Dim Inv As New Models.Investor With {.GUID = Investor.Guid,
                                  .FirstName = Investor.FirstName,
                                  .SecondName = Investor.SecondName,
                                  .Surname = Investor.Surname,
                                  .IDNo = Investor.IDNo,
                                  .EmailAddress = Investor.EmailAddress,
                                  .CellNo = Investor.CellNo,
                                  .BirthDate = Investor.BirthDate,
                                  .InvestorTypeID = Investor.InvestorTypeID
                                 }

    Return Inv

  End Function

  ' POST api/investordetails
  <AuthorisationFilter>
  Public Function PostInvestor(<FromBody()> ByVal InvestorModel As Api.Models.Investor) As APIResponse

    Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    APIHelpers.AddCustomResponseHeaders(HttpResponse)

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
      .InvestorTypeID = InvestorModel.InvestorTypeID
    End With

    Dim Response As New APIResponse()

    With Inv.TrySave(GetType(CSLib.Investors.InvestorList))
      Response.GUID = Inv.Guid
      Response.ObjectType = Inv.GetType.Name
      Response.Success = .Success
      If Not .Success Then

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
        APIHelpers.BuildErrorLists(ApiErrorList, Inv)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With

    Return Response

  End Function

  ' PUT api/investordetails/5
  <AuthorisationFilter>
  Public Function PutInvestor(ByVal guidString As String, <FromBody()> ByVal InvestorModel As Api.Models.Investor) As APIResponse

    Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    APIHelpers.AddCustomResponseHeaders(HttpResponse)

    If guidString = "" Then
      Throw New Exception("No investor exists for guid: '" & guidString & "'")
    End If

    Dim guid As Guid = guid.Parse(guidString)
    Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
    Dim Investor As CSLib.Investors.Investor

    If InvestorList.Count > 0 Then
      Investor = InvestorList(0)
    Else
      Throw New Exception("No investor exists for guid: '" & guidString & "'")
    End If

    With Investor
      '.Guid = InvestorModel.GUID
      .FirstName = InvestorModel.FirstName
      .SecondName = InvestorModel.SecondName
      .Surname = InvestorModel.Surname
      .IDNo = InvestorModel.IDNo
      .EmailAddress = InvestorModel.EmailAddress
      .CellNo = InvestorModel.CellNo
      .BirthDate = InvestorModel.BirthDate
      .InvestorTypeID = InvestorModel.InvestorTypeID
    End With

    Dim Response As New APIResponse()

    With Investor.TrySave(GetType(CSLib.Investors.InvestorList))
      Response.GUID = Investor.Guid
      Response.ObjectType = Investor.GetType.Name
      Response.Success = .Success
      If Not .Success Then

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
        APIHelpers.BuildErrorLists(ApiErrorList, Investor)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With

    Return Response

  End Function

  '' DELETE api/investordetails/5
  '<AuthorisationFilter>
  'Public Sub DeleteInvestor(ByVal guidString As String)

  '  Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
  '  APIHelpers.AddCustomResponseHeaders(HttpResponse)

  '  If guidString = "" Then
  '    Throw New Exception("No investor exists for guid: '" & guidString & "'")
  '  End If

  '  Dim guid As Guid = guid.Parse(guidString)
  '  Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
  '  Dim Investor As CSLib.Investors.Investor = InvestorList.GetItem(guid)

  '  If Investor Is Nothing Then
  '    Throw New Exception("No investor exists for guid: '" & guidString & "'")
  '  End If

  '  With Investor.CanDelete()
  '    If .CanDeleteResult = Singular.CanDeleteArgs.CanDeleteResultType.CantDelete Then
  '      Throw New Exception(.Detail)
  '    Else
  '      InvestorList.Remove(Investor)
  '      With InvestorList.TrySave()
  '        If Not .Success Then
  '          Throw New Exception(.ErrorText)
  '        Else
  '          Throw New HttpResponseException(HttpStatusCode.OK)
  '        End If
  '      End With
  '    End If
  '  End With

  'End Sub

End Class
