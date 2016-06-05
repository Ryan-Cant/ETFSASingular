
Public Class Document_OLD
  Inherits APIModelBase

  ''' <summary>
  ''' Unique Document Identifier.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Guid As Guid

  ''' <summary>
  ''' Unique ID used to identify the Document in the Coreshares DB.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property DocumentID As Integer

  ''' <summary>
  ''' Actual Document as a Byte array.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Document As Byte()

End Class