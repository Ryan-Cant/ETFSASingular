<Serializable()>
Public Class CSBusinessBase(Of C As Singular.SingularBusinessBase(Of C))
  Inherits Singular.SingularBusinessBase(Of C)

End Class

<Serializable()>
Public Class CSBusinessListBase(Of T As Singular.SingularBusinessListBase(Of T, C), C As Singular.SingularBusinessBase(Of C))
  Inherits Singular.SingularBusinessListBase(Of T, C)

End Class
