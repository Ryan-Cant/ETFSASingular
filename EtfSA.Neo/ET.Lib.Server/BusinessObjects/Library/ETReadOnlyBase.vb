<Serializable()>
Public Class ETReadOnlyBase(Of C As Singular.SingularReadOnlyBase(Of C))
  Inherits Singular.SingularReadOnlyBase(Of C)

End Class

<Serializable()>
Public Class ETReadOnlyListBase(Of T As Singular.SingularReadOnlyListBase(Of T, C), C As Singular.SingularReadOnlyBase(Of C))
  Inherits Singular.SingularReadOnlyListBase(Of T, C)

End Class