Imports ET.Lib.API.GlobalAPI.Contract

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
    Private SelectedInvestorID As Integer?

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

    Public ReadOnly Property InvestorID As Integer?
      Get
        Return mInvestorID
      End Get
    End Property

    Public ReadOnly Property InvestorIDNo As String
      Get
        Return mInvestorIDNo
      End Get
    End Property

    Public ReadOnly Property InvestorCellNo As String
      Get
        Return mInvestorCellNo
      End Get
    End Property

    Public ReadOnly Property OTPType As Integer?
      Get
        Return mOTPType
      End Get
    End Property

    ''' <summary>
    ''' Mapping from PortfolioTypeId to Global Api ContractId
    ''' </summary>
    Public Property ContractIdMapping As Dictionary(Of Integer, ContractSummary)

    Public Function AssertInvestorID() As Integer
      If Me.InvestorID Is Nothing Then
        Throw New UnauthorizedAccessException("Investor is required for this operation.")
      End If

      Return Me.InvestorID
    End Function

    ''' <summary>
    ''' Ensures that the logged-in investor is authorised to trade on behalf of the specified investor.
    ''' </summary>
    ''' <param name="InvestorID">The ID of the investor to check.</param>
    ''' <exception cref="UnauthorizedAccessException">Thrown if the logged-in investor is not authorised.</exception>
    Public Sub AssertLoggedInUserIsAuthorisedPerson(InvestorID As Integer)
      If Me.InvestorID Is Nothing Then
        Throw New UnauthorizedAccessException("Investor is required for this operation.")
      End If

      If Me.SelectedInvestorID Is Nothing OrElse Me.InvestorID <> InvestorID AndAlso Me.SelectedInvestorID <> InvestorID Then
        Me.SelectedInvestorID = InvestorID

        Dim InvestorLink = Investors.InvestorLinkList.GetInvestorLinkList(InvestorID:=InvestorID, IsAuthorisedPerson:=True) _
          .Where(Function(c) c.LinkedInvestorID = Me.InvestorID).FirstOrDefault()

        If InvestorLink Is Nothing Then
          Throw New UnauthorizedAccessException("The logged-in investor is not authorised to transact on behalf of this investor")
        End If
      End If
    End Sub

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
      mInvestorID = sdr.GetValue(StartIndex + 2)
      mInvestorIDNo = sdr.GetValue(StartIndex + 3)
      mInvestorCellNo = sdr.GetValue(StartIndex + 4)
      mOTPType = sdr.GetValue(StartIndex + 5)

    End Sub

  End Class

End Namespace


