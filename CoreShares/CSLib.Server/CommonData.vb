Imports Csla.Serialization

Public Class CommonData
  Inherits Singular.CommonData.CommonDataBase(Of CSCachedLists)

  <Serializable()>
  Public Class CSCachedLists
    Inherits Singular.CommonData.CommonDataBase(Of CSCachedLists).CachedLists

    Public ReadOnly Property InvestorTypeList As CSLib.Maintenance.InvestorTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InvestorTypeList,
                            Function()
                              Return CSLib.Maintenance.InvestorTypeList.GetInvestorTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ThisIsMe As CSLib.ThisIsMe
      Get
        Return RegisterList(Singular.CommonData.ContextType.Session, Function(c) c.ThisIsMe,
                            Function()
                              Return New CSLib.ThisIsMe
                            End Function)
      End Get
    End Property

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
