' Generated 06 Apr 2016 09:28 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace HyphenVerification

  <Serializable()> _
  Public Class HyphenVerificationList
    Inherits SingularBusinessListBase(Of HyphenVerificationList, HyphenVerification)

    Dim HyphenUserProfile As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).HyphenUserProfile
    Dim HyphenKey As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).HyphenKey

#Region " Business Methods "

    Public Function GetItem(HyphenVerificationID As Integer) As HyphenVerification

      For Each child As HyphenVerification In Me
        If child.HyphenVerificationID = HyphenVerificationID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Hyphen Verifications"

    End Function

#Region " Hyphen "

    Public Sub Verify()

      Dim ProfileCheckSum As String = HyphenUserProfile.Trim & HyphenKey.Trim
      'ProfileCheckSum = Singular.Encryption.GetStringHash(ProfileCheckSum, Singular.Encryption.HashType.Sha256, False, True)
      ProfileCheckSum = Singular.Encryption.GetStringHash(ProfileCheckSum, Singular.Encryption.HashType.Sha256, False, Singular.Encryption.ASCIIEncoding.ASCII, True)

      Dim hws As New Hyphen.WebService_AccountvalidationPortTypeClient

      For Each HV As HyphenVerification In Me

        HV.RequestVerification(hws, ProfileCheckSum, HyphenUserProfile, HyphenKey)

      Next

      'Me.Save()

    End Sub

    Public Sub Query()

      Dim ProfileCheckSum As String = HyphenUserProfile.Trim & HyphenKey.Trim
      'ProfileCheckSum = Singular.Encryption.GetStringHash(ProfileCheckSum, Singular.Encryption.HashType.Sha256, False, True)
      ProfileCheckSum = Singular.Encryption.GetStringHash(ProfileCheckSum, Singular.Encryption.HashType.Sha256, False, Singular.Encryption.ASCIIEncoding.ASCII, True)

      Dim hws As New Hyphen.WebService_AccountvalidationPortTypeClient

      For Each HV As HyphenVerification In Me

        HV.QueryVerification(hws, ProfileCheckSum, HyphenUserProfile, HyphenKey)

      Next

      'Me.Save()

    End Sub

#End Region

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public RequestSent As Boolean?
      Public ResponseReceived As Boolean?

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewHyphenVerificationList() As HyphenVerificationList

      Return New HyphenVerificationList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetHyphenVerificationList() As HyphenVerificationList

      Return DataPortal.Fetch(Of HyphenVerificationList)(New Criteria())

    End Function

    Public Shared Function GetHyphenVerificationList(RequestSent As Boolean?, ResponseReceived As Boolean?) As HyphenVerificationList

      Return DataPortal.Fetch(Of HyphenVerificationList)(New Criteria() With {.RequestSent = RequestSent, .ResponseReceived = ResponseReceived})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(HyphenVerification.GetHyphenVerification(sdr))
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
            cm.CommandText = "GetProcs.getHyphenVerificationList"
            cm.Parameters.AddWithValue("@RequestSent", Singular.Misc.NothingDBNull(crit.RequestSent))
            cm.Parameters.AddWithValue("@ResponseReceived", Singular.Misc.NothingDBNull(crit.ResponseReceived))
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