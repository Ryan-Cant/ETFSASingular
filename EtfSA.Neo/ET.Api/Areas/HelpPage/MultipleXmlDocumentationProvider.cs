namespace ET.Api
{
  using global::System;
  using System.Collections.Generic;
  using System.Data;
  using global::System.Globalization;
  using global::System.IO;
  using global::System.Linq;
  using global::System.Reflection;
  using global::System.Web.Http.Controllers;
  using global::System.Web.Http.Description;
  using global::System.Xml.XPath;

  /// <summary>
  /// A custom <see cref="IDocumentationProvider"/> that reads the API documentation from an XML documentation file.
  /// </summary>
  public class MultipleXmlDocumentationProvider : IDocumentationProvider, Api.Areas.HelpPage.ModelDescriptions.IModelDocumentationProvider
  {
    private readonly IList<XPathNavigator> _documentNavigators;
    private const string TypeExpression = "/doc/members/member[@name='T:{0}']";
    private const string MethodExpression = "/doc/members/member[@name='M:{0}']";
    private const string PropertyExpression = "/doc/members/member[@name='P:{0}']";
    private const string FieldExpression = "/doc/members/member[@name='F:{0}']";
    private const string ParameterExpression = "param[@name='{0}']";

    /// <summary>
    /// Initializes a new instance of the <see cref="XmlDocumentationProvider"/> class.
    /// </summary>
    /// <param name="documentPaths">List of physical paths to XML documents.</param>
    public MultipleXmlDocumentationProvider(string[] documentPaths)
    {
      if (!documentPaths.Any())
      {
        throw new ArgumentNullException("documentPaths");
      }

      var documents = documentPaths.Where(p => File.Exists(p)).ToList();
      this._documentNavigators = documents.Select(p => new XPathDocument(p).CreateNavigator()).ToList();
    }

    public string GetDocumentation(HttpControllerDescriptor controllerDescriptor)
    {
      var typeNode = this.GetTypeNode(controllerDescriptor.ControllerType);
      return GetTagValue(typeNode, "summary");
    }

    public string GetDocumentation(HttpActionDescriptor actionDescriptor)
    {
      var methodNode = this.GetMethodNode(actionDescriptor);
      return GetTagValue(methodNode, "summary");
    }

    public string GetDocumentation(HttpParameterDescriptor parameterDescriptor)
    {
      ReflectedHttpParameterDescriptor reflectedParameterDescriptor = parameterDescriptor as ReflectedHttpParameterDescriptor;
      if (reflectedParameterDescriptor is object)
      {
        var methodNode = this.GetMethodNode(reflectedParameterDescriptor.ActionDescriptor);
        if (methodNode is object)
        {
          string parameterName = reflectedParameterDescriptor.ParameterInfo.Name;
          var parameterNode = methodNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, ParameterExpression, parameterName));
          if (parameterNode is object)
          {
            return parameterNode.Value.Trim();
          }
        }
      }

      return null;
    }

    public string GetResponseDocumentation(HttpActionDescriptor actionDescriptor)
    {
      var methodNode = this.GetMethodNode(actionDescriptor);
      return GetTagValue(methodNode, "returns");
    }

    public string GetDocumentation(MemberInfo member)
    {
      string memberName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", GetTypeName(member.DeclaringType), member.Name);
      string expression = member.MemberType == MemberTypes.Field ? FieldExpression : PropertyExpression;
      string selectExpression = this.GetModelProperty(string.Format(CultureInfo.InvariantCulture, expression, memberName));
      var propertyNode = this.SelectSingleNodeX(selectExpression);
      return GetTagValue(propertyNode, "summary");
    }

    private string GetModelProperty(string expression)
    {
      string str = expression;
      string str2 = expression;
      int FirstStart = 0;
      int FirstLength = str.IndexOf("{");
      if (FirstLength > 0)
      {
        str = str.Remove(FirstStart, FirstLength + 1);
      }

      var SecondStart = str.IndexOf("}");
      var SecondLength = str.Length;
      if (SecondStart > 0 && SecondLength > 0 && FirstLength > 0)
      {
        str = str.Remove(SecondStart, SecondLength - SecondStart);
        string arrCount = str.Split(',').ToList().Count.ToString();
        str2 = str2.Replace("{" + str + "}", "`" + arrCount);
      }

      return str2;
    }

    private XPathNavigator SelectSingleNodeX(string selectExpression)
    {
      foreach (var navigator in this._documentNavigators)
      {
        var propertyNode = navigator.SelectSingleNode(selectExpression);
        if (propertyNode is object)
        {
          return propertyNode;
        }
      }

      return null;
    }

    public string GetDocumentation(Type type)
    {
      var typeNode = this.GetTypeNode(type);
      return GetTagValue(typeNode, "summary");
    }

    private XPathNavigator GetMethodNode(HttpActionDescriptor actionDescriptor)
    {
      ReflectedHttpActionDescriptor reflectedActionDescriptor = actionDescriptor as ReflectedHttpActionDescriptor;
      if (reflectedActionDescriptor is object)
      {
        string selectExpression = string.Format(CultureInfo.InvariantCulture, MethodExpression, GetMemberName(reflectedActionDescriptor.MethodInfo));
        return this._documentNavigators.Select(n => n.SelectSingleNode(selectExpression)).FirstOrDefault();
      }

      return null;
    }

    private static string GetMemberName(MethodInfo method)
    {
      string name = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", method.DeclaringType.FullName, method.Name);
      var parameters = method.GetParameters();
      if (parameters.Length != 0)
      {
        var parameterTypeNames = parameters.Select(param => GetTypeName(param.ParameterType)).ToArray();
        name += string.Format(CultureInfo.InvariantCulture, "({0})", string.Join(",", parameterTypeNames));
      }

      return name;
    }

    private static string GetTagValue(XPathNavigator parentNode, string tagName)
    {
      if (parentNode is object)
      {
        var node = parentNode.SelectSingleNode(tagName);
        if (node is object)
        {
          return node.Value.Trim();
        }
      }

      return null;
    }

    private XPathNavigator GetTypeNode(Type type)
    {
      string controllerTypeName = GetTypeName(type);
      string selectExpression = string.Format(CultureInfo.InvariantCulture, TypeExpression, controllerTypeName);
      return this._documentNavigators.Select(n => n.SelectSingleNode(selectExpression)).FirstOrDefault();
    }

    private static string GetTypeName(Type type)
    {
      string name = type.FullName;
      if (type.IsGenericType)
      {
        // Format the generic type name to something like: Generic{System.Int32,System.String}
        var genericType = type.GetGenericTypeDefinition();
        var genericArguments = type.GetGenericArguments();
        string genericTypeName = genericType.FullName;

        // Trim the generic parameter counts from the name
        genericTypeName = genericTypeName.Substring(0, genericTypeName.IndexOf('`'));
        var argumentTypeNames = genericArguments.Select(t => GetTypeName(t)).ToArray();
        name = string.Format(CultureInfo.InvariantCulture, "{0}{{{1}}}", genericTypeName, string.Join(",", argumentTypeNames));
      }

      if (type.IsNested)
      {
        // Changing the nested type name from OuterType+InnerType to OuterType.InnerType to match the XML documentation syntax.
        name = name.Replace("+", ".");
      }

      return name;
    }
  }
}