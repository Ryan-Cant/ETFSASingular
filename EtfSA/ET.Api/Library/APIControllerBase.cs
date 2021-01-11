// NB: This is an API controller base class for normal (non-read-only) singular business objects (inherit Singular.SingularBusinessBase)
// that require full or partial CRUD functionality (not just Read functionality)

// Inherits ROAPIControllerBase(Of O, L, M)
namespace ET.Api
{
  using ET.Api.Models;
  using System;
  using System.Collections.Generic;

  public abstract partial class APIControllerBase<O, L, M> : System.Web.Http.ApiController
    where O : Singular.SingularBusinessBase<O>, new()
    where L : Singular.SingularBusinessListBase<L, O>, new()
    where M : APIModelBase, new()
  {
    protected internal virtual string Name { get; set; } = typeof(O).Name;

    // GET api/Object
    protected M GetItem(O Obj)
    {
      try
      {
        var Model = new M();

        if (Obj is null)
        {
          throw new System.Web.HttpException(410, $"{Name} not found.");
        }

        BuildModel(ref Model, Obj);
        return Model;
      }
      catch (ArgumentNullException)
      {
        throw;
      }
      catch (FormatException FormatEx)
      {
        throw Singular.Debug.GetBaseException(FormatEx);
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;

        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, "A database error occurred.");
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

    // POST api/Object
    protected APIResponse Post(M Model)
    {
      try
      {
        var Obj = new O();
        BuildObject(ref Obj, Model);

        var Response = new APIResponse
        {
          GUID = Obj.Guid,
          ObjectType = Obj.GetType().Name
        };

        var save = Obj.TrySave(typeof(L));
        Response.Success = save.Success;
        if (!save.Success)
        {
          if (save.Error is object)
          {
            throw save.Error;
          }

          var ApiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(ref ApiErrorList, Obj);
          Response.APIValidationMessageList = ApiErrorList;
        }

        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;

        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, "A database error occurred.");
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

    protected APIResponse Put(ref O Obj, M Model)
    {
      try
      {
        BuildObject(ref Obj, Model);

        var Response = new APIResponse();
        Singular.SaveHelper Save = Obj.TrySave(typeof(L));

        Response.GUID = Obj.Guid;
        Response.ObjectType = Obj.GetType().Name;
        Response.Success = Save.Success;

        if (!Save.Success)
        {
          if (Save.Error is object)
          {
            throw Save.Error;
          }

          var ApiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(ref ApiErrorList, Obj);
          Response.APIValidationMessageList = ApiErrorList;
        }

        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, $"A database error occurred: ({Singular.Debug.RecurseExceptionMessage(InnerEx)}");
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

    // DELETE api/Object
    protected void Delete(O Obj)
    {
      try
      {
        var ObjectList = new L();
        ObjectList.Add(Obj);

        // This Might not work!!!
        Obj.MarkOld();

        var canDel = Obj.CanDelete();
        if (canDel.CanDeleteResult != Singular.CanDeleteArgs.CanDeleteResultType.CanDelete)
        {
          throw new System.Web.HttpException(400, $"Cannot delete {Name}:{canDel.CanDeleteResult}: {canDel.Detail}");
        }
        else
        {
          ObjectList.Remove(Obj);
          var save = ObjectList.TrySave();
          if (!save.Success)
          {
            throw new System.Web.HttpException(400, $"Cannot delete {Name}:{save.Error}");
          }
        }
      }
      catch (ArgumentNullException)
      {
        throw;
      }
      catch (FormatException FormatEx)
      {
        throw Singular.Debug.GetBaseException(FormatEx);
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;

        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, "A database error occurred.");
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

        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, "A database error occurred.");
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

    protected internal void BuildModel(ref M Model, O BusinessObject)
    {
      APIHelpers.BuildModelFromObject(Model, BusinessObject);
      SetModelCustomMappedProperties(ref Model, BusinessObject);
    }

    protected virtual void SetModelCustomMappedProperties(ref M Model, O BusinessObject)
    {
    }

    private void BuildObject(ref O BusinessObject, M Model)
    {
      APIHelpers.BuildObjectFromModel(BusinessObject, Model);
      SetObjectCustomMappedProperties(ref BusinessObject, Model);
    }

    protected virtual void SetObjectCustomMappedProperties(ref O BusinessObject, M Model)
    {
    }
  }
}