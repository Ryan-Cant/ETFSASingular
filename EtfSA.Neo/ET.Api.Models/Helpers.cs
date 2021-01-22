using System.IO;
using Newtonsoft.Json;

namespace ET.Api.Models
{
  public class Helpers
  {
    public static string SerializeJSON<T>(T Obj)
    {
      return JsonConvert.SerializeObject(Obj, Formatting.Indented, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
    }

    public static string Serialize(object Obj)
    {
      return JsonConvert.SerializeObject(Obj);
    }

    public static T Deserialize<T>(Stream stream)
    {
      using (var streamReader = new StreamReader(stream))
      {
        return JsonConvert.DeserializeObject<T>(streamReader.ReadToEnd());
      }
    }
  }
}