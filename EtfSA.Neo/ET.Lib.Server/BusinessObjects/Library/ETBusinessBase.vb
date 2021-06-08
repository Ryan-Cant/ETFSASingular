<Serializable()>
Public Class ETBusinessBase(Of C As Singular.SingularBusinessBase(Of C))
  Inherits Singular.SingularBusinessBase(Of C)

End Class

<Serializable()>
Public Class ETBusinessListBase(Of T As Singular.SingularBusinessListBase(Of T, C), C As Singular.SingularBusinessBase(Of C))
  Inherits Singular.SingularBusinessListBase(Of T, C)

End Class
