' Generated 28 Jul 2014 13:49 - Singular Systems Object Generator Version 2.1.661
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre.Documents


  <Serializable()> _
  Public Class ROBankDetailList
    Inherits SingularBusinessListBase(Of ROBankDetailList, ROBankDetail)


#Region "  Business Methods  "

    Public Function GetItem(EmployeeID As Integer) As ROBankDetail

      For Each child As ROBankDetail In Me
        If child.EmployeeID = EmployeeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "s"

    End Function

#End Region

#Region "  Data Access  "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)


      Public Sub New()


      End Sub

    End Class

#Region "  Common  "

    Public Shared Function NewROBankDetailList() As ROBankDetailList

      Return New ROBankDetailList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

#Region "  Silverlight  "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region "  .Net Data Access  "

    Public Shared Function GetROBankDetailList() As ROBankDetailList

      Return DataPortal.Fetch(Of ROBankDetailList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      'Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROBankDetail.GetROBankDetail(sdr))
      End While
      ' Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.GetROBEEBankDetailList"
            cm.Parameters.AddWithValue("@UserID", Singular.Security.CurrentIdentity.UserID)
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace