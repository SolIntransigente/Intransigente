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
    public static T LoadData<T>(string path)
    {
        var json = File.ReadAllText(path);
        if(DebugState.DebugFull)
            Scriptorium.Warn($"File loaded at path: {path} | Of type: {typeof(T)}", logDom);
        //! Don't worry if it is null, it should trigger an exception if so
        return JsonConvert.DeserializeObject<T>(json)!;
    }

    public static T LoadDataOrSetDefault<T>(string path) where T : struct
    {
        ArgumentNullException.ThrowIfNullOrEmpty(path);
        try
        {
            return LoadData<T>(path);
        }
        catch (Exception ex)
        {
            Scriptorium.LogException(ex, logDom);
            Secretary.SaveContent(path: path, data: JsonConvert.SerializeObject(default(T)));
            return default;
        }
    }

    /// <summary>
    /// Safely* loads the file present in the path set, then tries to return the object casted into (T)
    /// <br>*Safely, as it catches exceptions logs them in the console and then returns successful as true
    /// </summary>
    /// <param name="path">The path to the file</param>
    /// <param name="successful">Whether it succeeded in the process or not</param>
    /// <returns></returns>
    public static T? SafeLoadData<T>(string path, out bool successful)
    {
        successful = false;
        try
        {
            T val = LoadData<T>(path);
            successful = true;
            return val;
        }
        catch(Exception ex)
        {
            Scriptorium.Error($"The file at path <{path}> failed to be loaded and casted", logDom);
            Scriptorium.LogException(ex, logDom);
            return default;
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