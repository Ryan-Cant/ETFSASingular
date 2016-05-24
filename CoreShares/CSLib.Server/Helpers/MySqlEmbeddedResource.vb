Imports System.IO

Public Class MySqlEmbeddedResource

  Private Shared theDefaultSqlEmbeddedResource As MySqlEmbeddedResource

  Public Shared ReadOnly Property DefaultMySqlEmbeddedResource As MySqlEmbeddedResource
    Get
      If theDefaultSqlEmbeddedResource Is Nothing Then
        theDefaultSqlEmbeddedResource = New MySqlEmbeddedResource
      End If
      Return theDefaultSqlEmbeddedResource
    End Get
  End Property

  Public Function GetStream(ByVal assembly As System.Reflection.Assembly, ByVal name As String) As StreamReader
    For Each resName As String In assembly.GetManifestResourceNames()
      If resName = String.Format("CSLib.{0}", name) Then
        Return New System.IO.StreamReader(assembly.GetManifestResourceStream(resName))
      End If
    Next
    Return Nothing
  End Function

  Public Function GetString(ByVal assembly As System.Reflection.Assembly, ByVal name As String) As String
    Using sr As System.IO.StreamReader = GetStream(assembly, name)
      If sr Is Nothing Then
        Throw New Exception("Resource with name " & name & " not found")
      End If
      Dim val As String = sr.ReadToEnd()
      val = val.Replace("{database_name}", Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).MySQLReplicationDatabase)
      Return val
    End Using
  End Function

  Public Class ResourceString

    Public Property Name As String
    Public Property ResourceString As String

  End Class

  Public Function GetStringsStartingWith(ByVal StartsWith As String) As List(Of ResourceString)

    Dim ReturnList As New List(Of ResourceString)

    Dim assembly = GetType(MySqlEmbeddedResource).Assembly

    For Each resName As String In assembly.GetManifestResourceNames()
      If resName.Replace("CSLib.", "").StartsWith("CheckQuery.") Then
        ReturnList.Add(New ResourceString With {
                       .Name = resName.Replace("CSLib.", ""),
                       .ResourceString = (New System.IO.StreamReader(assembly.GetManifestResourceStream(resName))).ReadToEnd()
                     })
      End If
    Next
    Return ReturnList

  End Function

  Public Function GetString(ByVal name As String) As String
    Return GetString(GetType(MySqlEmbeddedResource).Assembly, name)
  End Function

  'Public Function GetString(ByVal Type As Type, ByVal CrudOperation As Injection.CrudOperation) As String Implements Injection.IResourceRetriever.GetString

  '  Dim Name As String = String.Format("{0}_{1}.sql", Type.Name, Singular.CommonData.Enums.Description(CrudOperation))
  '  Return GetString(Name)

  'End Function

End Class
