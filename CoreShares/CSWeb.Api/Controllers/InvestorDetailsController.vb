Imports System.Net
Imports System.Web.Http

Public Class InvestorDetailsController
    Inherits ApiController

  ' GET api/investordetails
  '<AuthorisationFilter>
  Public Function GetInvestor(ByVal guidString As String) As Api.Models.Investor

    Try
      'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
      'APIHelpers.AddCustomResponseHeaders(HttpResponse)

      Dim guid As Guid = guid.Parse(guidString)
      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
      Dim Investor As CSLib.Investors.Investor
      Dim InvestorModel As New Models.Investor

      Investor = InvestorList(0)

      APIHelpers.BuildModelFromObject(InvestorModel, Investor)

      Return InvestorModel
    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "guidString argument cannot be empty.")
      Else
        Throw ArgNullEx
      End If
    Catch ArgOOREx As ArgumentOutOfRangeException
      Throw New HttpException(410, "No investor exists for GUID " & guidString & ".")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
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
      'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
      'APIHelpers.AddCustomResponseHeaders(HttpResponse)

      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()

      Dim InvestorModelList As New List(Of Models.Investor)
      Dim InvestorModel As New Models.Investor

      For Each Investor As CSLib.Investors.Investor In InvestorList

        APIHelpers.BuildModelFromObject(InvestorModel, Investor)
        InvestorModelList.Add(InvestorModel)

      Next

      Return InvestorModelList
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.") '& Singular.Web.WebError.LogError(InnerEx.InnerException, "GET " & HttpContext.Current.Request.Url.ToString))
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

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)
    Try

      Dim Investor As New CSLib.Investors.Investor

      APIHelpers.BuildObjectFromModel(Investor, InvestorModel)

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
      
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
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

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Try

      Dim guid As Guid = guid.Parse(guidString)
      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
      Dim Investor As CSLib.Investors.Investor

      Investor = InvestorList(0)

      APIHelpers.BuildObjectFromModel(Investor, InvestorModel)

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
        Throw New HttpException(400, "guidString argument cannot be empty.")
      Else
        Throw ArgNullEx
      End If
    Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      Throw New HttpException(410, "No investor exists for GUID " & guidString & ".")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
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

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Try

      Dim guid As Guid = guid.Parse(guidString)
      Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
      Dim Investor As CSLib.Investors.Investor = InvestorList.GetItem(guid)

      With Investor.CanDelete()
        If .CanDeleteResult <> Singular.CanDeleteArgs.CanDeleteResultType.CanDelete Then
          Throw New HttpException(400, "Cannot delete investor: " & .CanDeleteResult.ToString & ": " & .Detail & ".")
        Else
          InvestorList.Remove(Investor)
          With InvestorList.TrySave()
            If Not .Success Then
              Throw New HttpException(400, "Cannot delete investor: " & .Error.ToString & ".")
            End If
          End With
        End If
      End With

    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "guidString argument cannot be empty.")
      Else
        Throw ArgNullEx
      End If
    Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      Throw New HttpException(410, "No investor exists for GUID " & guidString & ".")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Sub

End Class
