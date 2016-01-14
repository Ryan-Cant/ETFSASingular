'Imports Csla
'Imports Csla.Serialization
'Imports Csla.Data
'Imports System.ComponentModel
'Imports System.ComponentModel.DataAnnotations
'#If SILVERLIGHT = False Then
'Imports System.Data.SqlClient
'#End If

Namespace Investors


  Public Class TempDocument





    Public Shared Function SubmitDocument(FileBytes As Byte(), FileName As String) As Integer


      ' Not working, but seems to be a connection issue because i am trying to save from client directly

      'Dim tDoc As New Singular.Documents.TemporaryDocument
      'tDoc.SetDocument(FileBytes, FileName)
      'Dim Doc = tDoc.Document.Save()
      'Return Doc.DocumentID


      Dim cDoc As CSLib.Investors.InvestorDocument = New InvestorDocument
      cDoc.SetDocument(FileBytes, FileName)
      cDoc.DocumentTypeID = 1
      cDoc.InvestorID = 90

      Dim nDoc = cDoc.Save()


      'Other attempt
      'Dim doc1 As Singular.Documents.Document = New Documents.Document
      'doc1.Document = FileBytes
      'doc1.DocumentName = FileName
      'Dim nDoc = doc1.Save()

      Return nDoc.DocumentID

    End Function



  End Class

End Namespace


