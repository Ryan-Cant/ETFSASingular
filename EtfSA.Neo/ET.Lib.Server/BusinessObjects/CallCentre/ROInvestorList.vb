' Generated 23 Jul 2014 13:06 - Singular Systems Object Generator Version 2.1.661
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
  Public Class ROInvestorList
    Inherits ETBusinessListBase(Of ROInvestorList, ROInvestor)

#Region "  Business Methods  "

    Public Function GetItem(InvestorID As Integer) As ROInvestor

      For Each child As ROInvestor In Me
        If child.InvestorID = InvestorID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItemByInvestorBankDetailID(InvestorID As Integer, InvestorBankDetailID As Integer) As ROInvestor

      For Each child As ROInvestor In Me
        If child.InvestorID = InvestorID AndAlso child.InvestorBankDetailID = InvestorBankDetailID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItemByThirdParty(InvestorID As Integer, ThirdPartyInd As Boolean) As ROInvestor

      For Each child As ROInvestor In Me
        If child.InvestorID = InvestorID AndAlso child.ThirdPartyInd = ThirdPartyInd Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "s"

    End Function

    Public Function GetRODocument(InvestorDocumentID As Integer) As RODocument

      Dim obj As RODocument = Nothing
      For Each parent As ROInvestor In Me
        obj = parent.RODocumentList.GetItem(InvestorDocumentID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

#End Region

#Region "  Data Access  "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property IDNo As String
      Public Property userID As Integer
      Public Property IncludeOld As Boolean

      Public Sub New()


      End Sub

    End Class

#Region "  Common  "

    Public Shared Function NewROInvestorList() As ROInvestorList

      Return New ROInvestorList()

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

    Public Shared Function GetROInvestorList(IDNo As String, Optional userID As Integer? = Nothing, Optional IncludeOld As Boolean = False) As ROInvestorList
      If IsNothing(userID) Then
        userID = Singular.Security.CurrentIdentity.UserID
      End If
      Return DataPortal.Fetch(Of ROInvestorList)(New Criteria() With {.IDNo = IDNo, .userID = userID, .IncludeOld = IncludeOld})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(ROInvestor.GetROInvestor(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As ROInvestor = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.InvestorID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          If parent.ChildListIndentifierInd = False Then
            parent = Me.GetItemByThirdParty(sdr.GetInt32(1), sdr.GetBoolean(11))
            parent.RODocumentList.RaiseListChangedEvents = False
            parent.RODocumentList.Add(RODocument.GetRODocument(sdr))
            parent.RODocumentList.RaiseListChangedEvents = True
          Else
            parent = Me.GetItemByInvestorBankDetailID(sdr.GetInt32(1), sdr.GetInt32(2))
            parent.InvestorBankDetailDocumentList.RaiseListChangedEvents = False
            parent.InvestorBankDetailDocumentList.Add(Investors.InvestorBankDetailDocument.GetInvestorBankDetailDocument(sdr))
            parent.InvestorBankDetailDocumentList.RaiseListChangedEvents = True
          End If

        End While

      End If

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.GetROCallCentreInvestorDocumentList"
            cm.Parameters.AddWithValue("@UserID", Singular.Misc.ZeroNothingDBNull(crit.userID))
            cm.Parameters.AddWithValue("@IDNo", crit.IDNo)
            cm.Parameters.AddWithValue("@IncludeOld", crit.IncludeOld)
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