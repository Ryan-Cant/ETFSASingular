Imports Csla
Imports Csla.Serialization
Imports System.Linq.Expressions

Namespace Security

  <Serializable()>
  Public Class CSIdentity
    Inherits Singular.Web.Security.WebIdentity(Of CSIdentity)

    Private mEmailAddress As String
    Private mFirstTimeLogin As Boolean
    Private mInvestorID As Integer

    Public ReadOnly Property EmailAddress As String
      Get
        Return mEmailAddress
      End Get
    End Property

    Public ReadOnly Property FirstTimeLogin As Boolean
      Get
        Return mFirstTimeLogin
      End Get
    End Property

    Public ReadOnly Property InvestorID As Integer
      Get
        Return mInvestorID
      End Get
    End Property

    ''' <summary>
    ''' Marks the user as not first time login. This should be called after the user has gone to any page / or whatever process needs to run for first time users.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub MarkNonFirstTimeLogin()
      mFirstTimeLogin = False

      'Call a cmd proc to update this in the database.
    End Sub

    Protected Overrides Sub SetupSqlCommand(cmd As System.Data.SqlClient.SqlCommand, Criteria As Singular.Security.IdentityCriterea)
      MyBase.SetupSqlCommand(cmd, Criteria)

      cmd.CommandText = "CmdProcs.WebLogin"
    End Sub

    Protected Overrides Sub ReadExtraProperties(sdr As Data.SafeDataReader, ByRef StartIndex As Integer)
      MyBase.ReadExtraProperties(sdr, StartIndex)

      mEmailAddress = sdr.GetString(StartIndex)
      mFirstTimeLogin = sdr.GetBoolean(StartIndex + 1)
      mInvestorID = sdr.GetInt32(StartIndex + 2)

    End Sub

  End Class

End Namespace


