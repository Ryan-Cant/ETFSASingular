Imports System.Web
Imports System.Web.Services
Imports ETLib.API.ThisIsMe.CallBacks

Public Class IdentityCheckHandler
  Implements System.Web.IHttpHandler

  Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

    Dim cmd As Singular.CommandProc
    Try

      context.Response.ContentType = "text/plain"

      Using resp As IO.Stream = context.Request.InputStream
        Using sr As New IO.StreamReader(resp)
          Dim str As String = context.Request.Form("results")
          If String.IsNullOrEmpty(str) Then
            cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", {"@Response", "@Address"}, {"Response empty", context.Request.UserAgent})
            cmd.Execute()
          Else
            cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", {"@Response", "@Address"}, {str, context.Request.UserAgent})
            cmd.Execute()

            Dim obj As ETLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Nothing
            Try
              obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of ETLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)
            Catch ex As Exception

            End Try

            Dim InvestorFICAStatusIDIdentity As Integer? = Nothing
            Dim InvestorFICAStatusIDAddress As Integer? = Nothing
            Dim InvestorFICAStatusTaxNumber As Integer? = Nothing

            If obj IsNot Nothing AndAlso obj.Count > 0 AndAlso obj(0).triggered_alert = ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE AndAlso
              obj(0).info IsNot Nothing AndAlso obj(0).info.update_type.StartsWith(ETLib.API.ThisIsMeAPI.AlertType.USER_MODULE_STATUS_CHANGE) Then
              If obj(0).info.update_to = ETLib.API.ThisIsMeAPI.VERIFIVATION_STATUS.VS1 Then
                If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.identity Then InvestorFICAStatusIDIdentity = ETLib.CommonData.Enums.InvestorFICAStatus.Approved
                If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.address Then InvestorFICAStatusIDAddress = ETLib.CommonData.Enums.InvestorFICAStatus.Approved
                If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.taxNumber Then InvestorFICAStatusIDAddress = ETLib.CommonData.Enums.InvestorFICAStatus.Approved

              Else
                If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.identity Then InvestorFICAStatusIDIdentity = ETLib.CommonData.Enums.InvestorFICAStatus.Rejected
                If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.address Then InvestorFICAStatusIDAddress = ETLib.CommonData.Enums.InvestorFICAStatus.Rejected
                If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.taxNumber Then InvestorFICAStatusIDAddress = ETLib.CommonData.Enums.InvestorFICAStatus.Rejected

              End If
              Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
              cProc.Parameters.AddWithValue("@InvestorID", DBNull.Value)
              cProc.Parameters.AddWithValue("@InvestorFICAStatusIDIdentity", Singular.Misc.NothingDBNull(InvestorFICAStatusIDIdentity))
              cProc.Parameters.AddWithValue("@InvestorFICAStatusIDAddress", Singular.Misc.NothingDBNull(InvestorFICAStatusIDAddress))
              cProc.Parameters.AddWithValue("@InvestorFICAStatusIDTaxNumber", Singular.Misc.NothingDBNull(InvestorFICAStatusTaxNumber))
              cProc.Parameters.AddWithValue("@ErrorMessage", "")
              cProc.Parameters.AddWithValue("@tim_id", obj(0).tim_id)
              cProc = cProc.Execute()
            End If
          End If
        End Using
      End Using
    Catch ex As Exception
      cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", {"@Response", "@Address"}, {ex.ToString & vbCrLf & ex.Message & vbCrLf & ex.StackTrace, "Exception"})
      cmd.Execute()
    End Try

  End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class