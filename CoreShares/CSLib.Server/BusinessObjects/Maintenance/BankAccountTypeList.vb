' Generated 05 Oct 2015 09:59 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class BankAccountTypeList
    Inherits CSBusinessListBase(Of BankAccountTypeList, BankAccountType)

#Region " Business Methods "

    Public Function GetItem(BankAccountTypeID As Integer) As BankAccountType

      For Each child As BankAccountType In Me
        If child.BankAccountTypeID = BankAccountTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Bank Account Types"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Property BankAccountTypeID As Integer = 0

      Public Sub New()


      End Sub

      Public Sub New(ByVal BankAccountTypeID As Integer)

        Me.BankAccountTypeID = BankAccountTypeID

      End Sub

    End Class

#Region " Common "

    Public Shared Function NewBankAccountTypeList() As BankAccountTypeList

      Return New BankAccountTypeList()

    End Function

    Public Shared Sub BeginGetBankAccountTypeList(CallBack As EventHandler(Of DataPortalResult(Of BankAccountTypeList)))

      Dim dp As New DataPortal(Of BankAccountTypeList)()
      AddHandler dp.FetchCompleted, CallBack
      dp.BeginFetch(New Criteria())

    End Sub

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Public Shared Function GetBankAccountTypeList() As BankAccountTypeList

      Return DataPortal.Fetch(Of BankAccountTypeList)(New Criteria())

    End Function

    Public Shared Function GetBankAccountTypeList(ByVal BankAccountTypeID As Integer) As BankAccountTypeList

      Return DataPortal.Fetch(Of BankAccountTypeList)(New Criteria(BankAccountTypeID))

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(BankAccountType.GetBankAccountType(sdr))
      End While
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getBankAccountTypeList"
            If crit.BankAccountTypeID > 0 Then
              cm.Parameters.AddWithValue("@BankAccountTypeID", Singular.Misc.NothingDBNull(crit.BankAccountTypeID))
            End If
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

    Friend Sub Update()

      Me.RaiseListChangedEvents = False
      Try
        ' Loop through each deleted child object and call its Update() method
        For Each Child As BankAccountType In DeletedList
          Child.DeleteSelf()
        Next

        ' Then clear the list of deleted objects because they are truly gone now.
        DeletedList.Clear()

        ' Loop through each non-deleted child object and call its Update() method
        For Each Child As BankAccountType In Me
          If Child.IsNew Then
            Child.Insert()
          Else
            Child.Update()
          End If
        Next
      Finally
        Me.RaiseListChangedEvents = True
      End Try

    End Sub

    Protected Overrides Sub DataPortal_Update()

      UpdateTransactional(AddressOf Update)

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace