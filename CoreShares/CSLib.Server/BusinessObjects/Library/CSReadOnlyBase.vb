<Serializable()>
Public Class CSReadOnlyBase(Of C As Singular.SingularReadOnlyBase(Of C))
  Inherits Singular.SingularReadOnlyBase(Of C)

End Class

<Serializable()>
Public Class CSReadOnlyListBase(Of T As Singular.SingularReadOnlyListBase(Of T, C), C As Singular.SingularReadOnlyBase(Of C))
  Inherits Singular.SingularReadOnlyListBase(Of T, C)

End Class