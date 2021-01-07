namespace ET.Api
{
  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Linq;
  using Microsoft.VisualBasic;
  using Microsoft.VisualBasic.CompilerServices;

  public class APIHelpers
  {
    public static void BuildErrorLists(ref List<APIValidationMessage> APIErrorList, Singular.ISingularBusinessBase BusinessObject)
    {
      foreach (Singular.ObjectErrors.BusinessObjectRuleNode br in new Singular.ObjectErrors.BusinessObjectRuleList((Csla.Core.BusinessBase)BusinessObject))
      {
        var ae = new APIValidationMessage();
        ae.Detail = br.Description;
        ae.PrimaryProperty = br.BusinessRule.Property;
        APIErrorList.Add(ae);
      }

      foreach (System.Reflection.PropertyInfo ChildList in BusinessObject.GetType().GetProperties().Where(p => Singular.CSLALib.CSLALib.InheritsFromBusinessListBase(p.PropertyType)))
      {
        foreach (Singular.ISingularBusinessBase Child in (Singular.ISingularBusinessListBase)ChildList.GetValue(BusinessObject))
          BuildErrorLists(ref APIErrorList, Child);
      }
    }

    public static void BuildObjectFromModel<O, M>(ref O BusinessObject, M Model)
      where O : Singular.ISingularBusinessBase
      where M : Models.APIModelBase, new()
    {
      foreach (System.Reflection.PropertyInfo ModelProperty in Model.GetType().GetProperties())
      {
        var GuidProperty = Model.GetType().GetProperty("Guid");
        var ObjectProperty = BusinessObject.GetType().GetProperty(ModelProperty.Name);

        // Comment:  We do not want need to get the guid from the model if we are not creating a new object.
        // If we are craeting a new object, we only want to use the model's guid if one has been supplied, otherwise the SingularBusinessBase will generate a guid for us. 
        // This allows the users of the API to decide whether they want to generate the guid themselves or they want us to generate the guid for them (they must simply not supply a guid).
        // If Model.
        if (ObjectProperty is object && ObjectProperty.CanWrite && (!(ObjectProperty.PropertyType == typeof(Guid)) || BusinessObject.IsNew && GuidProperty is object && !Operators.ConditionalCompareObjectEqual(GuidProperty.GetValue(Model), Guid.Empty, false)))
        {
          ObjectProperty.SetValue(BusinessObject, ModelProperty.GetValue(Model));
        }
      }
    }

    public static void BuildModelFromObject<M, O>(ref M Model, O BusinessObject)
          
    {
      foreach (System.Reflection.PropertyInfo ModelProperty in Model.GetType().GetProperties())
      {
        var ObjectProperty = BusinessObject.GetType().GetProperty(ModelProperty.Name);

        if (ObjectProperty is object && !IsCollection(ObjectProperty.PropertyType))
        {
          ModelProperty.SetValue(Model, ObjectProperty.GetValue(BusinessObject));
        }
      }
    }

    public static void BuildReadOnlyModelFromObject(ref Models.APIModelBase Model, Singular.ISingularReadOnlyBase BusinessObject)
    {
      foreach (System.Reflection.PropertyInfo ModelProperty in Model.GetType().GetProperties())
      {
        var ObjectProperty = BusinessObject.GetType().GetProperty(ModelProperty.Name);
        if (ObjectProperty is object)
        {
          ModelProperty.SetValue(Model, ObjectProperty.GetValue(BusinessObject));
        }
      }
    }

    private static string GetRuleCategoryFromRuleName(string RuleName)
    {
      return RuleName.Substring(RuleName.LastIndexOf(".") + 1);
    }

    private static bool IsCollection(Type t)
    {
      var tColl = typeof(ICollection<>);  // System.Collections.Generic.ICollection
      if (t.IsGenericType && tColl.IsAssignableFrom(t.GetGenericTypeDefinition()) || t.GetInterfaces().Any(c => c.IsGenericType && c.GetGenericTypeDefinition() == tColl))
      {
        return true;
      }
      else
      {
        return false;
      }
    }

    /// <summary>
  /// Takes newly instantiated newItem - and sets the properties of this newItem from the collectionItem
  /// The collectionItem will come from either a ObjectProperty or a ModelProperty, depending on the flow (whether it is a GET or a POST/PUT)
  /// Common code between ModelToBusinessObject and BusinessObjectToModel
  /// </summary>
  /// <remarks></remarks>
    private static void SetNewItemProperties(object newItem, object collectionItem)
    {
      foreach (System.Reflection.PropertyInfo ChildProperty in newItem.GetType().GetProperties())
      {
        var pi = Singular.Reflection.GetProperty(collectionItem.GetType(), ChildProperty.Name);
        if (pi is object)
        {
          ChildProperty.SetValue(newItem, pi.GetValue(collectionItem));
        }
      }
    }

    public static APIResponse VerifyOTP(string OTP)
    {
      OTP = Strings.Trim(OTP);
      var Investor = ETLib.Investors.Investor.GetInvestorFromIdentity();
      string result = ETLib.Integration.InvestorIntegration.VerifyOTP(Investor, Uri.EscapeDataString(OTP));
      var Response = new APIResponse();
      Response.ObjectType = "VerifyOTP";
      if (result == "Success")
      {
        Response.Success = true;
      }
      else
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = result;
        ae.PrimaryProperty = "OTP";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }
  }
}