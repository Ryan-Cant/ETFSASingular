Imports ET.Lib.Investors

Namespace Security

  <Serializable()>
  Public Class ETIdentity
    Inherits Singular.Web.Security.WebIdentity(Of ETIdentity)

    Private mEmailAddress As String
    Private mFirstTimeLogin As Boolean
    Private mInvestorID As Integer?
    Private mInvestorIDNo As String
    Private mInvestorCellNo As String
    Private mOTPType As Integer?
    Private ReadOnly mSelectedInvestorID As Integer?

    Public ReadOnly Property EmailAddress As String
      Get
        Return Me.mEmailAddress
      End Get
    End Property

    Public ReadOnly Property FirstTimeLogin As Boolean
      Get
        Return Me.mFirstTimeLogin
      End Get
    End Property

    Public ReadOnly Property PrincipalInvestorID As Integer?
      Get
        Return Me.mInvestorID
      End Get
    End Property

    Public ReadOnly Property InvestorCellNo As String
      Get
        Return Me.mInvestorCellNo
      End Get
    End Property

    Public ReadOnly Property OTPType As Integer?
      Get
        Return Me.mOTPType
      End Get
    End Property

    ''' <summary>
    ''' Ensures that the logged-in investor is authorised to trade on behalf of the specified investor.
    ''' </summary>
    ''' <param name="InvestorID">The ID of the investor to check.</param>
    ''' <exception cref="UnauthorizedAccessException">Thrown if the logged-in investor is not authorised.</exception>
    Public Function AssertLoggedInUserIsAuthorisedPerson(InvestorID As Integer) As InvestorInfo
      Dim investorInfo = New InvestorInfo()

      If Me.mInvestorID <> InvestorID AndAlso (Me.mSelectedInvestorID Is Nothing OrElse Me.mSelectedInvestorID <> InvestorID) Then

        Dim InvestorLink = Investors.InvestorLinkList.GetInvestorLinkList(InvestorID:=InvestorID, IsAuthorisedPerson:=True) _
          .FirstOrDefault(Function(c) c.LinkedInvestorID = Me.mInvestorID)

        If InvestorLink Is Nothing Then
          Throw New UnauthorizedAccessException("The logged-in investor is not authorised to transact on behalf of this investor")
        End If

        investorInfo.InvestorID = InvestorLink.InvestorID
        investorInfo.IDNo = InvestorLink.IDNo
      Else
        investorInfo.InvestorID = Me.mInvestorID
        investorInfo.IDNo = Me.mInvestorIDNo
      End If

      Return investorInfo
    End Function

    ''' <summary>
    ''' Marks the user as not first time login. This should be called after the user has gone to any page / or whatever process needs to run for first time users.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub MarkNonFirstTimeLogin()
      Me.mFirstTimeLogin = False

      'Call a cmd proc to update this in the database.
    End Sub

    Protected Overrides Sub SetupSqlCommand(cmd As System.Data.SqlClient.SqlCommand, Criteria As Singular.Security.IdentityCriterea)
      MyBase.SetupSqlCommand(cmd, Criteria)

      cmd.CommandText = "CmdProcs.WebLogin"
    End Sub

    Protected Overrides Sub ReadExtraProperties(sdr As Data.SafeDataReader, ByRef StartIndex As Integer)
      MyBase.ReadExtraProperties(sdr, StartIndex)

      Me.mEmailAddress = sdr.GetString(StartIndex)
      Me.mFirstTimeLogin = sdr.GetBoolean(StartIndex + 1)
      Me.mInvestorID = sdr.GetValue(StartIndex + 2)
      Me.mInvestorIDNo = sdr.GetValue(StartIndex + 3)
      Me.mInvestorCellNo = sdr.GetValue(StartIndex + 4)
      Me.mOTPType = sdr.GetValue(StartIndex + 5)

    End Sub

  End Class

  Public Class InvestorInfo

    Public Property InvestorID As Integer
    Public Property IDNo As String

  End Class

End Namespace

