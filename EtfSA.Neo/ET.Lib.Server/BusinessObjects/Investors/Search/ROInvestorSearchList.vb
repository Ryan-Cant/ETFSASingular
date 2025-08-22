' ROInvestorSearchList.vb
Imports System.ComponentModel.DataAnnotations
Imports System.Data.SqlClient
Imports Csla.Data

Namespace Investors

  <Singular.Web.WebFetchable>
  <Serializable()>
  Public Class ROInvestorSearchList
    Inherits ETReadOnlyListBase(Of ROInvestorSearchList, ROInvestorSearch)

#Region " Business Methods "

    Public Function GetItem(InvestorID As Integer) As ROInvestorSearch
      For Each child As ROInvestorSearch In Me
        If child.InvestorID = InvestorID Then Return child
      Next
      Return Nothing
    End Function

    Public Overrides Function ToString() As String
      Return "Investors"
    End Function

#End Region

#Region " Data Access "

    <Serializable()>
    <Singular.Web.WebFetchable>
    Public Class CriteriaBase
      Inherits CriteriaBase(Of CriteriaBase)

      <Display(Name:="First Name", Order:=1)>
      Public Property FirstName As String

      <Display(Name:="Surname", Order:=2)>
      Public Property Surname As String

      <Display(Name:="Email Address", Order:=3)>
      Public Property EmailAddress As String

      <Display(Name:="Cell No", Order:=4)>
      Public Property CellNo As String

      <Display(Name:="ID Number", Order:=5)>
      Public Property IDNo As String

      Public Sub New()

      End Sub

    End Class

    Public Shared Function NewROInvestorSearchList() As ROInvestorSearchList
      Return New ROInvestorSearchList()
    End Function

    Public Sub New()
      ' Parameterless constructor required
    End Sub

    Public Shared Function GetROInvestorSearchList() As ROInvestorSearchList
      Return DataPortal.Fetch(Of ROInvestorSearchList)(New CriteriaBase())
    End Function

    Protected Sub Fetch(sdr As SafeDataReader)
      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROInvestorSearch.GetROInvestorSearch(sdr))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True
    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)
      Dim crit As CriteriaBase = criteria

      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Using cm As SqlCommand = cn.CreateCommand
          cm.CommandType = CommandType.StoredProcedure
          cm.CommandText = "GetProcs.getROInvestorSearchList"

          cm.Parameters.AddWithValue("@FirstName", crit.FirstName)
          cm.Parameters.AddWithValue("@Surname", crit.Surname)
          cm.Parameters.AddWithValue("@EmailAddress", crit.EmailAddress)
          cm.Parameters.AddWithValue("@CellNo", crit.CellNo)
          cm.Parameters.AddWithValue("@IDNo", crit.IDNo)

          Using sdr As New SafeDataReader(cm.ExecuteReader())
            Fetch(sdr)
          End Using
        End Using
      End Using
    End Sub

#End Region

  End Class

End Namespace
