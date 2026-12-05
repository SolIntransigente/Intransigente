using Dazed.Vitals.FileHandling;
using Dazed.Vitals.Operations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Dazed.Vitals;

public static class Cereal
{
    private static readonly LoggingDomain logDom = new("Cereal", "SIN");

    public static OpsResultSimple SaveData<T>(T data, string folder, string file)
    {
        var jsonContent = JsonConvert.SerializeObject(data);
        return Secretary.SaveContent(folder, file, jsonContent);
    }

    public static OpsResultSimple SaveData<T>(T data, string path)
    {
        var jsonContent = JsonConvert.SerializeObject(data);
        return Secretary.SaveContent(path, jsonContent);
    }

    /// <summary>
    /// Finds and reads the file present in the path, then returns it casted into class (T)
    /// </summary>
    /// <param name="path">The path to the file (Relative or absolute)</param>
    /// <returns>The casted, instantiated, object</returns>
    public static OpsResult<T> LoadData<T>(string path)
    {
        try
        {
            var json = File.ReadAllText(path);
            if(DebugState.DebugFull)
                Scriptorium.Warn($"File loaded at path: {path} | Of type: {typeof(T)}", logDom);
            //! Don't worry if it is null, it should trigger an exception if so
            return OpsResult<T>.SuccessfulResult(JsonConvert.DeserializeObject<T>(json)!);
        }
        catch(Exception ex)
        {
            if (DebugState.DebugMedium)
                Scriptorium.LogException(ex, logDom);
            return OpsResult<T>.FailedResult($"The loading operation of file {path} failed and has thrown an exception");
        }
    }

    public static OpsResult<T> LoadDataOrSetDefault<T>(string path) where T : struct
    {
        ArgumentNullException.ThrowIfNullOrEmpty(path);
        try
        {
            return LoadData<T>(path);
        }
        catch (Exception ex)
        {
            Scriptorium.LogException(ex, logDom);
            var val = default(T);
            Secretary.SaveContent(path: path, data: JsonConvert.SerializeObject(val));
            return OpsResult<T>.SuccessfulResult(val);
        }
    }

    /// <summary>
    /// A method for casting a json / serialized object to a conventional type, if it is not a serialized object 
    /// then the value remains unchanged
    /// </summary>
    /// <param name="value">The object to try to cast</param>
    /// <param name="type">The type to be casted (If the object is indeed a serialized object)</param>
    /// <returns></returns>
    internal static object? TryUnSerializeObject(in object value, in Type type)
    {
        if (value.GetType() == typeof(JObject))
            return ((JObject)value).ToObject(type);
        return value;
    }
}