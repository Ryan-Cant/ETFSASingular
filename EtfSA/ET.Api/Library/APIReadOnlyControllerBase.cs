namespace ET.Api
{
  using System;
  using System.Collections.Generic;
  using System.Net;

  // NB: This is an API controller base class for read-only singular business objects (inherit Singular.SingularReadOnlyBase)

  public abstract class APIReadOnlyControllerBase<O, L, M> : System.Web.Http.ApiController
      where O : Singular.SingularReadOnlyBase<O>, new()
      where L : Singular.SingularReadOnlyListBase<L, O>
      where M : Models.APIModelBase, new()
  {
    // !!!!! NB: Any changes made to this Function should possibly be made in APIControllerBaseBase as well. Please bare this in mind !!!!!
    // GET api/ObjectList
    protected List<M> GetList(L ObjectList)
    {
      try
      {
        var ModelList = new List<M>();
        var Model = new M();

        foreach (O Obj in ObjectList)
        {
          Model = new M();
          BuildModel(ref Model, Obj);
          ModelList.Add(Model);
        }

        return ModelList;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException is object && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "A database error occurred.");
        }
        else
        {
          throw;
        }
      }
      catch (Exception)
      {
        throw;
      }
    }

    // !!!!! NB: Any changes made to this Function should possibly be made in APIControllerBaseBase as well. Please bare this in mind !!!!!
    protected internal void BuildModel(ref M Model, O BusinessObject)
    {
      SetModelCustomMappedProperties(ref Model, BusinessObject);
      Models.APIModelBase argModel = Model;
      Api.APIHelpers.BuildReadOnlyModelFromObject(ref argModel, BusinessObject);
    }

    protected virtual void SetModelCustomMappedProperties(ref M Model, O BusinessObject)
    {
    }
  }
}