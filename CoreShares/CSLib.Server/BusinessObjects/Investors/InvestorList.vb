' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class InvestorList
    Inherits CSBusinessListBase(Of InvestorList, Investor)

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

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      'Public GUID As Guid
      Public InvestorID As Integer = 0
      Public UserID As Integer = 0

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

    Public Shared Function GetInvestorList(UserID As Integer) As InvestorList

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


      For Each child As Investor In Me
        child.CheckRules()
        For Each InvestorBankDetail As InvestorBankDetail In child.InvestorBankDetailList
          InvestorBankDetail.CheckRules()
        Next
      Next

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getInvestorList"
            If crit.UserID = 0 Then
              cm.Parameters.AddWithValue("@UserID", CSLib.Security.CSWebSecurity.CurrentIdentity.UserID)
            Else
              cm.Parameters.AddWithValue("@UserID", crit.UserID)
            End If

            'If crit.InvestorID <> 0 Then cm.Parameters.AddWithValue("@InvestorID", crit.InvestorID)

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