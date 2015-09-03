Imports Csla.Serialization

Public Class CommonData
  Inherits Singular.CommonData.CommonDataBase(Of CSCachedLists)

  <Serializable()>
  Public Class CSCachedLists
    Inherits Singular.CommonData.CommonDataBase(Of CSCachedLists).CachedLists



  End Class

  Shared Sub New()

    mLists = New CSCachedLists()

  End Sub

  Public Overloads Shared ReadOnly Property Lists() As CSCachedLists
    Get
      Return mLists
    End Get
  End Property

  Public Overloads Shared Sub Refresh()

    mLists = New CSCachedLists

  End Sub

End Class
