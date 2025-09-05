' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports ET.Lib.Investors.ReadOnly

#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class InvestorList
    Inherits ETBusinessListBase(Of InvestorList, Investor)

#Region " Business Methods "

    Public Function GetItem(InvestorID As Integer) As Investor

      For Each child As Investor In Me
        If child.InvestorID = InvestorID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    'Public Function GetItemByGuid(guid As Guid) As Investor

    '  For Each child As Investor In Me
    '    If child.Guid = guid Then
    '      Return child
    '    End If
    '  Next
    '  Return Nothing

    'End Function

    Public Overrides Function ToString() As String

      Return "Investors"

    End Function

    Public Function GetInvestorBankDetail(InvestorBankDetailID As Integer) As InvestorBankDetail

      Dim obj As InvestorBankDetail = Nothing
      For Each parent As Investor In Me
        obj = parent.InvestorBankDetailList.GetItem(InvestorBankDetailID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

#End Region

#Region " Data Access "

    <Serializable()>
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property InvestorID As Integer
      Public FetchAll As Boolean = False
      Public LatestAuthInd As Boolean = False
      Public UserID As Integer
      Public Property IDNo As String = String.Empty
      Public Property FirstName As String = String.Empty
      Public Property Surname As String = String.Empty
      Public Property CellNo As String = String.Empty
      Public Property EmailAddress As String = String.Empty
      Public Property ExternalRegistrationID As Guid? = Nothing
      Public Property FetchChildren As Boolean = True

      Public Sub New()


      End Sub

      'Public Sub New(ByVal GUID As Guid)

      '  Me.GUID = GUID

      'End Sub

      Public Sub New(ByVal InvestorID As Integer)

        Me.InvestorID = InvestorID

      End Sub

    End Class

    Public Shared Function NewInvestorList() As InvestorList

      Return New InvestorList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetInvestorList() As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria())

    End Function

    Public Shared Function GetInvestorList(InvestorID As Integer?, Optional FetchChildren As Boolean = True) As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.InvestorID = InvestorID, .FetchChildren = FetchChildren})

    End Function

    Public Shared Function GetInvestorList(LatestAuthInd As Boolean) As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.LatestAuthInd = LatestAuthInd})

    End Function

    Public Shared Function GetInvestorList(IDNo As String, FirstName As String, Surname As String, CellNo As String, Email As String) As InvestorList
      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.IDNo = IDNo, .FirstName = FirstName, .Surname = Surname, .CellNo = CellNo, .EmailAddress = Email, .FetchChildren = False})
    End Function

    Public Shared Function GetInvestorList(ExternalRegistrationID As Guid, FetchChildren As Boolean) As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.ExternalRegistrationID = ExternalRegistrationID, .FetchChildren = FetchChildren})

    End Function

    Public Shared Function GetInvestorList(IDNo As String) As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.IDNo = IDNo, .FetchChildren = False})

    End Function

    ''' <summary>
    ''' Ensure that this method in not called directly by an investor, as it bypasses the logged in check.
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetInvestorListAll(Optional FetchChildren As Boolean = True) As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.FetchAll = True, .FetchChildren = FetchChildren})

    End Function

    Public Shared Function GetInvestorListFromUserID(UserID As Integer?) As InvestorList

      Return DataPortal.Fetch(Of InvestorList)(New Criteria() With {.UserID = UserID})

    End Function

    'Public Shared Function GetInvestorList(InvestorID) As InvestorList

    '  Return DataPortal.Fetch(Of InvestorList)(New Criteria(InvestorID))

    'End Function

    'Public Shared Function GetInvestorList(ByVal guid As Guid) As InvestorList

    '  Return DataPortal.Fetch(Of InvestorList)(New Criteria(guid))

    'End Function

    'Public Shared Function GetInvestorList(ByVal InvestorID As Integer) As InvestorList

    '  Return DataPortal.Fetch(Of InvestorList)(New Criteria(InvestorID))

    'End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(Investor.GetInvestor(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As Investor = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          parent.InvestorBankDetailList.RaiseListChangedEvents = False
          parent.InvestorBankDetailList.Add(InvestorBankDetail.GetInvestorBankDetail(sdr))
          parent.InvestorBankDetailList.RaiseListChangedEvents = True
        End While
      End If

      parent = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          parent.InvestorCommunicationPreferenceList.RaiseListChangedEvents = False
          parent.InvestorCommunicationPreferenceList.Add(InvestorCommunicationPreference.GetInvestorCommunicationPreference(sdr))
          parent.InvestorCommunicationPreferenceList.RaiseListChangedEvents = True
        End While
      End If

      For Each child As Investor In Me
        child.CheckRules()
        For Each InvestorCommunicationPreference As InvestorCommunicationPreference In child.InvestorCommunicationPreferenceList
          InvestorCommunicationPreference.CheckRules()
        Next
      Next

      parent = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          parent.InvestorForeignTaxList.RaiseListChangedEvents = False
          parent.InvestorForeignTaxList.Add(InvestorForeignTax.GetInvestorForeignTax(sdr))
          parent.InvestorForeignTaxList.RaiseListChangedEvents = True
        End While
      End If

      For Each child As Investor In Me
        child.CheckRules()
        For Each InvestorForeignTax As InvestorForeignTax In child.InvestorForeignTaxList
          InvestorForeignTax.CheckRules()
        Next
      Next

      parent = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          If parent IsNot Nothing Then
            parent.PoliticalSensitivityList.RaiseListChangedEvents = False
            parent.PoliticalSensitivityList.Add(PoliticalSensitivity.GetPoliticalSensitivity(sdr))
            parent.PoliticalSensitivityList.RaiseListChangedEvents = True
          End If
        End While
      End If

      parent = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(2) Then
            parent = Me.GetItem(sdr.GetInt32(2))
          End If
          If parent IsNot Nothing Then
            parent.ROPortfolioList.RaiseListChangedEvents = False
            parent.ROPortfolioList.Add(ROPortfolio.GetROPortfolio(sdr))
            parent.ROPortfolioList.RaiseListChangedEvents = True
          End If
        End While
      End If

      parent = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          If parent IsNot Nothing Then
            parent.InvestorLinkList.RaiseListChangedEvents = False
            parent.InvestorLinkList.Add(InvestorLink.GetInvestorLink(sdr))
            parent.InvestorLinkList.RaiseListChangedEvents = True
          End If
        End While
      End If

      parent = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(2) Then
            parent = Me.GetItem(sdr.GetInt32(2))
          End If
          If parent IsNot Nothing Then
            parent.ROInvestorLinkedToList.RaiseListChangedEvents = False
            parent.ROInvestorLinkedToList.Add(ROInvestorLinkedTo.GetROInvestorLinkedTo(sdr))
            parent.ROInvestorLinkedToList.RaiseListChangedEvents = True
          End If
        End While
      End If

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getInvestorList"

            cm.Parameters.AddWithValue("@InvestorID", Singular.Misc.ZeroDBNull(crit.InvestorID))
            cm.Parameters.AddWithValue("@UserID", Singular.Misc.ZeroDBNull(crit.UserID))
            cm.Parameters.AddWithValue("@FetchAll", crit.FetchAll)
            cm.Parameters.AddWithValue("@IDNo", crit.IDNo)
            cm.Parameters.AddWithValue("@FirstName", crit.FirstName)
            cm.Parameters.AddWithValue("@Surname", crit.Surname)
            cm.Parameters.AddWithValue("@CellNo", crit.CellNo)
            cm.Parameters.AddWithValue("@Email", crit.EmailAddress)
            cm.Parameters.AddWithValue("@ExternalRegistrationID", crit.ExternalRegistrationID)
            cm.Parameters.AddWithValue("@LatestAuthInd", crit.LatestAuthInd)
            cm.Parameters.AddWithValue("@FetchChildren", crit.FetchChildren)
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using

          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End Region

  End Class

End Namespace