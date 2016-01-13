Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class ThisIsMe
  Inherits CSPageBase(Of ThisIsMeVM)

End Class

Public Class ThisIsMeVM
  Inherits CSViewModel(Of ThisIsMeVM)

#Region " Properties "

  Public Shared mIdentityType As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IdentityType, "Identity Type", "")
  Public Shared mFirstName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
  Public Shared mSecondNames As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.SecondNames, "Second Name(s)", "")
  Public Shared mLastName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.LastName, "Last Name", "")
  Public Shared mIDNo As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID Number", "")
  Public Shared mCountryOfIssue As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CountryOfIssue, "Country Of Issue", "")
  Public Shared mCitizenship As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Citizenship, "Citizenship", "")
  Public Shared mGender As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Gender, "Gender", "")
  Public Shared mDeceasedStatus As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DeceasedStatus, "DeceasedStatus", "")
  Public Shared mDateOfBirth As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DateOfBirth, "DateOfBirth", "")
  Public Shared mAge As Csla.PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.Age, "Age", 0)
  Public Shared mHasTIMProfile As Csla.PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.HasTIMProfile, "HasTIMProfile", False)
  Public Shared mTimID As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TimID, "HasTIMProfile", "")
  Public Shared mTimStatus As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TimStatus, "HasTIMProfile", "")

  <DisplayName("Identity Type:")> _
  Public Property IdentityType As String

  <DisplayName("First Name:")> _
  Public Property FirstName As String = ""

  <DisplayName("Second Name(s):")> _
  Public Property SecondNames As String = ""

  <DisplayName("Last Name:")> _
  Public Property LastName As String = ""

  <DisplayName("Country Of Issue:")> _
  Public Property CountryOfIssue As String = ""

  <DisplayName("Citizenship:")> _
  Public Property Citizenship As String = ""

  <DisplayName("Gender:")> _
  Public Property Gender As String = ""

  <DisplayName("Deceased Status:")> _
  Public Property DeceasedStatus As String = ""

  <DisplayName("Date Of Birth:")> _
  Public Property DateOfBirth As String = ""

  <DisplayName("Age:")> _
  Public Property Age As Integer = 0

  <DisplayName("Has TIM Profile:")> _
  Public Property HasTIMProfile As Boolean = False

  <DisplayName("ID Number:")> _
  Public Property IDNo As String = ""

  <DisplayName("TIM ID:")> _
  Public Property TimID As String = ""

  <DisplayName("TIM Status:")> _
  Public Property TimStatus As String = ""

#Region " Address update properties "

  Public Shared mAddressUpdateStatus As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressUpdateStatus, "Status", "")
  Public Shared mAddressUpdateError As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressUpdateError, "Error", "")

  <DisplayName("Status:")> _
  Property AddressUpdateStatus As String = ""

  <DisplayName("Error:")> _
  Property AddressUpdateError As String = ""

#End Region

#End Region

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Command
      Case "Find"
        Dim x = CSLib.CommonData.Lists.ThisIsMe
        Dim obj = x.IDCheck(Me.IDNo)
        Me.IdentityType = obj.response.identity_type
        Me.FirstName = obj.response.first_name
        Me.SecondNames = obj.response.second_names
        Me.LastName = obj.response.last_name
        Me.CountryOfIssue = obj.response.country_of_issue
        Me.Citizenship = obj.response.citizenship
        Me.Gender = obj.response.gender
        Me.DeceasedStatus = obj.response.deceased_status
        Me.DateOfBirth = obj.response.date_of_birth
        Me.Age = obj.response.age
        Me.HasTIMProfile = obj.response.has_tim_profile

        If obj.response.has_tim_profile Then
          Dim obj1 = x.VerificationStatus("", obj.response.identity_number)
          Me.TimID = obj1.response.tim_id
          Me.TimStatus = obj1.response.tim_status
          Dim s As String = x.GetFICA(Me.TimID)
        End If
      Case "Update"
        If String.IsNullOrEmpty(Me.TimID) Then Exit Select
        Dim data As New CSLib.API.ThisIsMeAPI.AppendAddressData
        Dim r = CSLib.CommonData.Lists.ThisIsMe.UpdateAddress(Me.TimID, data)
        Me.AddressUpdateStatus = r.status
        Me.AddressUpdateError = r.error
    End Select

  End Sub


End Class