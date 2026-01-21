namespace ET.Api.Models
{
  using System.IO;
  using Newtonsoft.Json;

  public class Helpers
  {
    /// <summary>
    /// Serializes an object to formatted JSON with reference loops ignored.
    /// </summary>
    /// <typeparam name="T">The type of the object to serialize.</typeparam>
    /// <param name="Obj">The object instance to serialize.</param>
    /// <returns>A formatted JSON string.</returns>
    public static string SerializeJSON<T>(T Obj)
    {
      return JsonConvert.SerializeObject(Obj, Formatting.Indented, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
    }

    /// <summary>
    /// Serializes an object to a compact JSON string.
    /// </summary>
    /// <param name="Obj">The object instance to serialize.</param>
    /// <returns>A JSON string.</returns>
    public static string Serialize(object Obj)
    {
      return JsonConvert.SerializeObject(Obj);
    }

    /// <summary>
    /// Deserializes JSON from a stream into the specified type.
    /// </summary>
    /// <typeparam name="T">The destination type for the deserialized data.</typeparam>
    /// <param name="stream">The input stream containing JSON.</param>
    /// <returns>An instance of <typeparamref name="T"/>.</returns>
    public static T Deserialize<T>(Stream stream)
    {
      using (var streamReader = new StreamReader(stream))
      {
        return JsonConvert.DeserializeObject<T>(streamReader.ReadToEnd());
      }
    }
  }
}