Public Class Registration
  Inherits APIModelBase

  ''' <summary>
  ''' GUID that will be returned after submitting a registration request. (Not Required)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Guid As Guid

  ''' <summary>
  ''' Investor's First Name (Required)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property FirstName As String

  ''' <summary>
  ''' Investor's Surname (Required)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Surname As String

  ''' <summary>
  ''' Investor's Email Address. This will be used as the Investors username and must be unique. (Required)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property EmailAddress As String

  ''' <summary>
  ''' User's Password (Required)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Password As String

End Class
