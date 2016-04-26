'Imports System
'Imports System.Globalization
'Imports System.Linq
'Imports System.Reflection
'Imports System.Web.Http.Controllers
'Imports System.Web.Http.Description
'Imports System.Xml.XPath
'Imports CSWeb.Api.Areas.HelpPage.ModelDescription
'Imports System.IO

' ''' <summary>
' ''' A custom <see cref="IDocumentationProvider"/> that reads the API documentation from an XML documentation file.
' ''' </summary>
'Public Class MultipleXmlDocumentationProvider
'  Implements IDocumentationProvider
'  Implements IModelDocumentationProvider

'  Private _documentNavigators As IList(Of XPathNavigator)
'  Private Const TypeExpression As String = "/doc/members/member[@name='T:{0}']"
'  Private Const MethodExpression As String = "/doc/members/member[@name='M:{0}']"
'  Private Const PropertyExpression As String = "/doc/members/member[@name='P:{0}']"
'  Private Const FieldExpression As String = "/doc/members/member[@name='F:{0}']"
'  Private Const ParameterExpression As String = "param[@name='{0}']"

'  ''' <summary>
'  ''' Initializes a new instance of the <see cref="XmlDocumentationProvider"/> class.
'  ''' </summary>
'  ''' <param name="documentPaths">List of physical paths to XML documents.</param>
'  Public Sub New(ByVal documentPaths As String())
'    If Not documentPaths.Any() Then
'      Throw New ArgumentNullException("documentPaths")
'    End If

'    Dim documents = documentPaths.Where(Function(p) File.Exists(p)).ToList()

'    _documentNavigators = documents.Select(Function(p) New XPathDocument(p).CreateNavigator()).ToList()
'  End Sub

'  Public Function GetDocumentation(controllerDescriptor As HttpControllerDescriptor) As String Implements IDocumentationProvider.GetDocumentation
'    Dim typeNode As XPathNavigator = GetTypeNode(controllerDescriptor.ControllerType)
'    Return GetTagValue(typeNode, "summary")
'  End Function

'  Public Function GetDocumentation(actionDescriptor As HttpActionDescriptor) As String Implements IDocumentationProvider.GetDocumentation
'    Dim methodNode As XPathNavigator = GetMethodNode(actionDescriptor)
'    Return GetTagValue(methodNode, "summary")
'  End Function

'  Public Function GetDocumentation(parameterDescriptor As HttpParameterDescriptor) As String Implements IDocumentationProvider.GetDocumentation
'    Dim reflectedParameterDescriptor As ReflectedHttpParameterDescriptor = TryCast(parameterDescriptor, ReflectedHttpParameterDescriptor)
'    If (Not reflectedParameterDescriptor Is Nothing) Then
'      Dim methodNode As XPathNavigator = GetMethodNode(reflectedParameterDescriptor.ActionDescriptor)
'      If (Not methodNode Is Nothing) Then
'        Dim parameterName As String = reflectedParameterDescriptor.ParameterInfo.Name
'        Dim parameterNode As XPathNavigator = methodNode.SelectSingleNode(String.Format(CultureInfo.InvariantCulture, ParameterExpression, parameterName))
'        If (Not parameterNode Is Nothing) Then
'          Return parameterNode.Value.Trim()
'        End If
'      End If
'    End If

'    Return Nothing
'  End Function

'  Public Function GetResponseDocumentation(actionDescriptor As HttpActionDescriptor) As String Implements IDocumentationProvider.GetResponseDocumentation
'    Dim methodNode As XPathNavigator = GetMethodNode(actionDescriptor)
'    Return GetTagValue(methodNode, "returns")
'  End Function

'  Public Function GetDocumentation(member As MemberInfo) As String Implements IModelDocumentationProvider.GetDocumentation
'    Dim memberName As String = [String].Format(CultureInfo.InvariantCulture, "{0}.{1}", GetTypeName(member.DeclaringType), member.Name)
'    Dim expression As String = If(member.MemberType = MemberTypes.Field, FieldExpression, PropertyExpression)
'    Dim selectExpression As String = GetModelProperty([String].Format(CultureInfo.InvariantCulture, expression, memberName))
'    Dim propertyNode As XPathNavigator = SelectSingleNodeX(selectExpression)
'    Return GetTagValue(propertyNode, "summary")
'  End Function

'  Private Function GetModelProperty(ByVal expression As String) As String
'    Dim str = expression, str2 = expression
'    Dim FirstStart = 0, FirstLength = 0, SecondStart = 0, SecondLength = 0
'    FirstLength = str.IndexOf("{")
'    If FirstLength > 0 Then
'      str = str.Remove(FirstStart, FirstLength + 1)
'    End If
'    SecondStart = str.IndexOf("}")
'    SecondLength = str.Length()
'    If SecondStart > 0 AndAlso SecondLength > 0 AndAlso FirstLength > 0 Then
'      str = str.Remove(SecondStart, SecondLength - SecondStart)
'      Dim arrCount = str.Split(",").ToList().Count().ToString()
'      str2 = str2.Replace("{" + str + "}", "`" + arrCount)
'    End If
'    Return str2
'  End Function

'  Private Function SelectSingleNodeX(ByVal selectExpression As String) As XPathNavigator

'    For Each navigator In _documentNavigators
'      Dim propertyNode = navigator.SelectSingleNode(selectExpression)
'      If propertyNode IsNot Nothing Then
'        Return propertyNode
'      End If
'    Next
'    Return Nothing

'  End Function

'  Public Function GetDocumentation(type As Type) As String Implements IModelDocumentationProvider.GetDocumentation
'    Dim typeNode As XPathNavigator = GetTypeNode(type)
'    Return GetTagValue(typeNode, "summary")
'  End Function

'  Private Function GetMethodNode(actionDescriptor As HttpActionDescriptor) As XPathNavigator
'    Dim reflectedActionDescriptor As ReflectedHttpActionDescriptor = TryCast(actionDescriptor, ReflectedHttpActionDescriptor)
'    If (Not reflectedActionDescriptor Is Nothing) Then
'      Dim selectExpression As String = String.Format(CultureInfo.InvariantCulture, MethodExpression, GetMemberName(reflectedActionDescriptor.MethodInfo))
'      Return _documentNavigators.Select(Function(n) n.SelectSingleNode(selectExpression)).FirstOrDefault()
'    End If

'    Return Nothing
'  End Function

'  Private Shared Function GetMemberName(method As MethodInfo) As String
'    Dim name As String = String.Format(CultureInfo.InvariantCulture, "{0}.{1}", method.DeclaringType.FullName, method.Name)
'    Dim parameters() As ParameterInfo = method.GetParameters()
'    If (parameters.Length <> 0) Then
'      Dim parameterTypeNames() As String = parameters.Select(Function(param) GetTypeName(param.ParameterType)).ToArray()
'      name += String.Format(CultureInfo.InvariantCulture, "({0})", String.Join(",", parameterTypeNames))
'    End If

'    Return name
'  End Function

'  Private Shared Function GetTagValue(parentNode As XPathNavigator, tagName As String) As String
'    If (Not parentNode Is Nothing) Then
'      Dim node As XPathNavigator = parentNode.SelectSingleNode(tagName)
'      If (Not node Is Nothing) Then
'        Return node.Value.Trim()
'      End If
'    End If

'    Return Nothing
'  End Function

'  Private Function GetTypeNode(type As Type) As XPathNavigator
'    Dim controllerTypeName As String = GetTypeName(type)
'    Dim selectExpression As String = [String].Format(CultureInfo.InvariantCulture, TypeExpression, controllerTypeName)
'    Return _documentNavigators.Select(Function(n) n.SelectSingleNode(selectExpression)).FirstOrDefault()
'  End Function

'  Private Shared Function GetTypeName(type As Type) As String
'    Dim name As String = type.FullName
'    If type.IsGenericType Then
'      ' Format the generic type name to something like: Generic{System.Int32,System.String}
'      Dim genericType As Type = type.GetGenericTypeDefinition()
'      Dim genericArguments As Type() = type.GetGenericArguments()
'      Dim genericTypeName As String = genericType.FullName

'      ' Trim the generic parameter counts from the name
'      genericTypeName = genericTypeName.Substring(0, genericTypeName.IndexOf("`"c))
'      Dim argumentTypeNames As String() = genericArguments.[Select](Function(t) GetTypeName(t)).ToArray()
'      name = [String].Format(CultureInfo.InvariantCulture, "{0}{{{1}}}", genericTypeName, [String].Join(",", argumentTypeNames))
'    End If
'    If type.IsNested Then
'      ' Changing the nested type name from OuterType+InnerType to OuterType.InnerType to match the XML documentation syntax.
'      name = name.Replace("+", ".")
'    End If

'    Return name
'  End Function

'End Class




