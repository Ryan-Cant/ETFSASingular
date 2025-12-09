namespace ET.Api
{
  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Linq;
  using System.Net;
  using System.Web;
  using Singular;

  public class APIHelpers
  {
    public static void BuildErrorLists(List<APIValidationMessage> APIErrorList, Singular.ISingularBusinessBase BusinessObject)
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
        {
          BuildErrorLists(APIErrorList, Child);
        }
      }
    }

    /// <summary>
    /// Ensures the result is successfull. 
    /// A bad request http exception is thrown if the object being saved was not valid. A normal exception is thrown otherwise which will result in a 500 http response.
    /// </summary>
    public static void AssertSaveResult(SaveHelper saveHelper)
    {
      if (!saveHelper.Success)
      {
        if (saveHelper.Result == SaveHelper.ResultType.ObjectNotValid)
        {
          throw new HttpException((int)HttpStatusCode.BadRequest, saveHelper.ErrorText);
        }
        else if (saveHelper.Error != null)
        {
          throw saveHelper.Error;
        }
        else
        {
          throw new Exception(saveHelper.ErrorText);
        }
      }
    }

    public static void BuildObjectFromModel(Singular.ISingularBusinessBase BusinessObject, Models.APIModelBase Model)
    {
      foreach (System.Reflection.PropertyInfo ModelProperty in Model.GetType().GetProperties())
      {
        var GuidProperty = Model.GetType().GetProperty("Guid");
        var ObjectProperty = BusinessObject.GetType().GetProperty(ModelProperty.Name);

        // Comment:  We do not want need to get the guid from the model if we are not creating a new object.
        //           If we are craeting a new object, we only want to use the model's guid if one has been supplied, otherwise the SingularBusinessBase will generate a guid for us. 
        //           This allows the users of the API to decide whether they want to generate the guid themselves or they want us to generate the guid for them (they must simply not supply a guid).
        // If Model.
        if (ObjectProperty != null && ObjectProperty.CanWrite && (!(ObjectProperty.PropertyType == typeof(Guid)) || (BusinessObject.IsNew && GuidProperty != null && !((Guid)GuidProperty.GetValue(Model) == Guid.Empty))))
        {
          ObjectProperty.SetValue(BusinessObject, ModelProperty.GetValue(Model));
        }
      }
    }

    public static void BuildModelFromObject(Api.Models.APIModelBase Model, object BusinessObject)
    {
      foreach (System.Reflection.PropertyInfo ModelProperty in Model.GetType().GetProperties())
      {
        var ObjectProperty = BusinessObject.GetType().GetProperty(ModelProperty.Name);

        if (ObjectProperty != null && !IsCollection(ObjectProperty.PropertyType))
        {
          ModelProperty.SetValue(Model, ObjectProperty.GetValue(BusinessObject));
        }
      }
    }

    public static IEnumerable<TModel> BuildList<TModel>(IEnumerable<object> cslaList)
      where TModel : Models.APIModelBase, new()
    {
      return cslaList.Select(c =>
      {
        var model = new TModel();
        BuildModelFromObject(model, c);
        return model;
      });
    }

    public static void BuildReadOnlyModelFromObject(Models.APIModelBase Model, Singular.ISingularReadOnlyBase BusinessObject)
    {
      foreach (System.Reflection.PropertyInfo ModelProperty in Model.GetType().GetProperties())
      {
        var ObjectProperty = BusinessObject.GetType().GetProperty(ModelProperty.Name);

        if (ObjectProperty != null)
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
      var tColl = typeof(ICollection<>);
      return (t.IsGenericType && tColl.IsAssignableFrom(t.GetGenericTypeDefinition())) || t.GetInterfaces().Any(c => c.IsGenericType && c.GetGenericTypeDefinition() == tColl);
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
        if (pi != null)
        {
          ChildProperty.SetValue(newItem, pi.GetValue(collectionItem));
        }
      }
    }

    public static APIResponse VerifyOTP(string OTP, int investorId)
    {
      OTP = OTP.Trim();
      var Investor = ET.Lib.Investors.Investor.GetInvestor(investorId, FetchChildren: false);
      string result = ET.Lib.Integration.InvestorIntegration.VerifyOTP(Investor, Uri.EscapeDataString(OTP));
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