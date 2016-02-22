Imports System.Web.Http
Imports System.Net

Public Class AuthorisationFilter
  Inherits ApiAuthFilter

  Public Overrides Function RefetchPrincipal(UserName As String) As Singular.Security.IPrincipal
    Return Singular.Web.Security.WebPrinciple(Of CSLib.Security.CSIdentity).Refetch(UserName, Singular.Web.Security.AuthType.HTTPHeader)
  End Function

End Class

'TODO - Move this to Singular.WebApi
Public MustInherit Class ApiAuthFilter
  Inherits AuthorizeAttribute

  Public MustOverride Function RefetchPrincipal(UserName As String) As Singular.Security.IPrincipal

  Public Overrides Sub OnAuthorization(actionContext As Controllers.HttpActionContext)

    If actionContext.ActionDescriptor.GetCustomAttributes(Of AllowAnonymousAttribute).Count = 0 Then

      Dim AuthHeader = actionContext.Request.Headers.GetValues("Token")

      If AuthHeader Is Nothing Then
        'actionContext.Response.StatusCode = Net.HttpStatusCode.Unauthorized
        HttpContext.Current.Response.StatusCode = Net.HttpStatusCode.Unauthorized
      Else

        Dim Param = AuthHeader(0)
        Dim ti As Singular.Web.Security.TokenInfo = Singular.Web.Security.GetTokenInfo(Param)
        If ti.ExpiryDate > Now Then

          Dim SUser As Singular.Security.IPrincipal
          SUser = Singular.Web.Security.GetUser(ti.UserName)
          If SUser Is Nothing Then
            SUser = RefetchPrincipal(ti.UserName)
          End If

          If Roles <> "" AndAlso Not SUser.IsInRole(Roles) Then
            'actionContext.Response.StatusCode = Net.HttpStatusCode.Unauthorized
            HttpContext.Current.Response.StatusCode = Net.HttpStatusCode.Unauthorized
          Else
            HttpContext.Current.User = SUser
            System.Threading.Thread.CurrentPrincipal = SUser
          End If

        Else
          'actionContext.Response.StatusCode = Net.HttpStatusCode.Unauthorized
          HttpContext.Current.Response.StatusCode = Net.HttpStatusCode.Unauthorized
        End If

      End If

    End If

    MyBase.OnAuthorization(actionContext)
  End Sub

End Class
