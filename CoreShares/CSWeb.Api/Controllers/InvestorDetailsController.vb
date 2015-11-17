Imports System.Net
Imports System.Web.Http
Imports Newtonsoft.Json.Linq

Public Class InvestorDetailsController
    Inherits ApiController

  ' GET api/investordetails
  '<AuthorisationFilter>
  Public Function GetInvestor(ByVal guidString As String) As Api.Models.Investor

    Try
      Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
      APIHelpers.AddCustomResponseHeaders(HttpResponse)

      Dim guid As Guid = guid.Parse(guidString)
      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
      Dim Investor As CSLib.Investors.Investor

      Investor = InvestorList(0)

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
    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "Error getting investor: guidString argument cannot be empty")
      Else
        Throw ArgNullEx
      End If
    Catch ArgOOREx As ArgumentOutOfRangeException
      Throw New HttpException(400, "No investor exists for guid: '" & guidString & "'")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.") 'ErrorID: " & Singular.Web.WebError.LogError(InnerEx.InnerException, "GET " & HttpContext.Current.Request.Url.ToString))
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try


  End Function
  ' GET api/investordetails
  '<AuthorisationFilter>
  Public Function GetInvestorList() As List(Of Models.Investor)

    Try
      Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
      APIHelpers.AddCustomResponseHeaders(HttpResponse)

      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()

      Dim InvList As New List(Of Models.Investor)
      Dim Inv As Models.Investor = Nothing

      For Each Investor As CSLib.Investors.Investor In InvestorList
        Inv = New Models.Investor With {.GUID = Investor.Guid,
                                      .FirstName = Investor.FirstName,
                                      .SecondName = Investor.SecondName,
                                      .Surname = Investor.Surname,
                                      .IDNo = Investor.IDNo,
                                      .EmailAddress = Investor.EmailAddress,
                                      .CellNo = Investor.CellNo,
                                      .BirthDate = Investor.BirthDate,
                                      .InvestorTypeID = Investor.InvestorTypeID
                                     }

        InvList.Add(Inv)
      Next

      Return InvList
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "Error getting investor list: a database error occured. ErrorID: " & Singular.Web.WebError.LogError(InnerEx.InnerException, "GET " & HttpContext.Current.Request.Url.ToString))
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try


  End Function

  ' POST api/investordetails
  '<AuthorisationFilter>
  Public Function PostInvestor(<FromBody()> ByVal InvestorModel As Api.Models.Investor) As APIResponse

    Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    APIHelpers.AddCustomResponseHeaders(HttpResponse)
    Try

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
      
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "Error updating investor: a database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Function

  ' PUT api/investordetails/5
  '<AuthorisationFilter>
  Public Function PutInvestor(ByVal guidString As String, <FromBody()> ByVal InvestorModel As Api.Models.Investor) As APIResponse

    Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Try

      Dim guid As Guid = guid.Parse(guidString)
      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
      Dim Investor As CSLib.Investors.Investor

      Investor = InvestorList(0)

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

      Dim Save As Singular.SaveHelper = Investor.TrySave(GetType(CSLib.Investors.InvestorList))
      With Save
        Response.GUID = Investor.Guid
        Response.ObjectType = Investor.GetType.Name
        Response.Success = .Success
        If Not .Success Then

          If .Error IsNot Nothing Then
            Throw .Error
          End If

          Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
          APIHelpers.BuildErrorLists(ApiErrorList, Investor)

          Response.APIValidationMessageList = ApiErrorList
        End If
      End With

      Return Response

    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "Error updating investor: guidString argument cannot be empty")
      Else
        Throw ArgNullEx
      End If
    Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      Throw New HttpException(400, "Error updating investor: no investor exists for guid: '" & guidString & "'")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "Error updating investor: a database error occured. ErrorID: " & Singular.Web.WebError.LogError(InnerEx.InnerException, "PUT " & HttpContext.Current.Request.Url.ToString))
      Else
        Throw DataPortalEx
      End If
      'Catch HttpEx As HttpException
      '  Throw HttpEx
    Catch ex As Exception
      Throw ex
    End Try

  End Function

  ' DELETE api/investordetails/5
  '<AuthorisationFilter>
  Public Sub DeleteInvestor(ByVal guidString As String)

    Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Try

      Dim guid As Guid = guid.Parse(guidString)
      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
      Dim Investor As CSLib.Investors.Investor = InvestorList.GetItem(guid)

      With Investor.CanDelete()
        If .CanDeleteResult <> Singular.CanDeleteArgs.CanDeleteResultType.CanDelete Then
          Throw New HttpException(400, "Error deleting investor. " & .CanDeleteResult.ToString & ": " & .Detail)
        Else
          InvestorList.Remove(Investor)
          With InvestorList.TrySave()
            If Not .Success Then
              Throw New HttpException(400, "Error deleting investor: " & .Error.ToString)
            End If
          End With
        End If
      End With

    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "Error deleting investor: guidString argument cannot be empty")
      Else
        Throw ArgNullEx
      End If
    Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      Throw New HttpException(400, "Error deleting investor: no investor exists for guid: '" & guidString & "'")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "Error deleting investor: a database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Sub

End Class
