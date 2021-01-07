namespace ET.Api
{
  public class FilterConfig
  {
    public static void RegisterGlobalFilters(System.Web.Http.Filters.HttpFilterCollection filters)
    {
      //filters.Add(new HandleErrorAttribute());
      filters.Add(new AuthorisationFilter());
      filters.Add(new ExceptionFilter());
      filters.Add(new ActionFilter());
    }
  }
}
