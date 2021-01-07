// NB: This is an API controller base class for normal (non-read-only) singular business objects (inherit Singular.SingularBusinessBase)
// that require full or partial CRUD functionality (not just Read functionality)

// Inherits ROAPIControllerBase(Of O, L, M)
namespace ET.Api
{
  using ET.Api.Models;
  using Microsoft.AspNetCore.Http;
  using Microsoft.AspNetCore.Mvc;
  using System;
  using System.Collections.Generic;

  public abstract partial class APIControllerBase<O, L, M> : Controller
    where O : Singular.SingularBusinessBase<O>, new()
    where L : Singular.SingularBusinessListBase<L, O>, new()
    where M : APIModelBase, new()
  {
    // GET api/Object
    protected M GetItem(O Obj)
    {
      try
      {
        var Model = new M();
        if (Obj is null)
        {
          throw new BadHttpRequestException($"{Name} not found.", 410);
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
        
        if (InnerEx.InnerException is object && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new BadHttpRequestException("A database error occurred.", 500);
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
        // If Obj.Guid = Guid.Empty Then
        // Dim GUID As Guid
        // GUID = GUID.NewGuid()
        // Obj.Guid = GUID
        // End If

        var Response = new APIResponse
        {
          GUID = Obj.Guid,
          ObjectType = Obj.GetType().Name
        };
        {
          var withBlock = Obj.TrySave(typeof(L));
          Response.Success = withBlock.Success;
          if (!withBlock.Success)
          {
            if (withBlock.Error is object)
            {
              throw withBlock.Error;
            }

            var ApiErrorList = new List<APIValidationMessage>();
            APIHelpers.BuildErrorLists(ref ApiErrorList, Obj);
            Response.APIValidationMessageList = ApiErrorList;
            }
          }

            return Response;
          }
          catch (Csla.DataPortalException DataPortalEx)
          {
            var InnerEx = DataPortalEx.InnerException;

            if (InnerEx.InnerException is object && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
            {
              throw new BadHttpRequestException("Status Code: 500. A database error occurred.");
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

      // ' PUT api/Object
      // Protected Function Put(ByVal guidString As String, ByVal Model As M) As APIResponse
      // Try

      // Dim guid As Guid = guid.Parse(guidString)
      // 'Dim ObjectList As L = GetItemFromBusinessObject(guid)
      // Dim Obj As O = GetItemFromBusinessObject(guid)

      // 'Obj = ObjectList(0)
      // If Obj Is Nothing Then
      // Throw New HttpException(410, Name & " not found.")
      // End If

      // Return Put(Obj, Model)

      // Catch ArgNullEx As ArgumentNullException
      // If guidString = "" Then
      // Throw New HttpException(400, "guidString argument cannot be empty.")
      // Else
      // Throw ArgNullEx
      // End If
      // Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      // Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
      // Catch FormatEx As System.FormatException
      // Throw Singular.Debug.GetBaseException(FormatEx)
      // End Try


    // End Function

    // PUT api/Object

    protected APIResponse Put(ref O Obj, M Model)
    {
      try
      {

        // Dim guid As Guid = guid.Parse(guidString)
        // Dim ObjectList As L = GetItemFromBusinessObject(guid)
        // Dim Obj As O

        // Obj = ObjectList(0)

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
          if (InnerEx.InnerException is object && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
          {
            throw new BadHttpRequestException($"Status Code: 500. A database error occurred: ({Singular.Debug.RecurseExceptionMessage(InnerEx)}");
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
        var ObjectList = new L(); // = GetListFromBusinessObject()
        ObjectList.Add(Obj);

        // This Might not work!!!
        Obj.MarkOld();

        // Dim Obj As O = GetItemFromObjectList(ObjectList, Guid)

        {
          var withBlock = Obj.CanDelete();
          if (withBlock.CanDeleteResult != Singular.CanDeleteArgs.CanDeleteResultType.CanDelete)
          {
              throw new BadHttpRequestException($"Status Code: 400. Cannot delete {Name}:{withBlock.CanDeleteResult}: {withBlock.Detail}");
          }
          else
          {
            ObjectList.Remove(Obj);
            {
              var withBlock1 = ObjectList.TrySave();
        
              if (!withBlock1.Success)
              {
                throw new BadHttpRequestException($"Status Code :400. Cannot delete {Name}:{withBlock1.Error}");
              }
            }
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
    
        if (InnerEx.InnerException is object && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new BadHttpRequestException("Status Code: 500. A database error occured.");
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

    protected internal virtual string Name { get; set; } = typeof(O).Name;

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
          throw new BadHttpRequestException("Status Code: 500. A database error occurred.");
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

    // !!!!! NB: Any changes made to this Function should possibly be made in APIReadOnlyControllerBase as well. Please bare this in mind !!!!!
    protected internal void BuildModel(ref M Model, O BusinessObject)
    {
      APIHelpers.BuildModelFromObject(ref Model, BusinessObject);
      SetModelCustomMappedProperties(ref Model, BusinessObject);
    }

    protected virtual void SetModelCustomMappedProperties(ref M Model, O BusinessObject)
    {
    }

    private void BuildObject(ref O BusinessObject, M Model)
    {
      APIHelpers.BuildObjectFromModel(ref BusinessObject, Model);
      SetObjectCustomMappedProperties(ref BusinessObject, Model);
    }

    protected virtual void SetObjectCustomMappedProperties(ref O BusinessObject, M Model)
    {
    }
  }
}