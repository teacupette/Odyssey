using System.Text.Json.Serialization;

namespace Project.Data;

[Serializable]
public class JsonDNEException : Exception
{
    public JsonDNEException(string message) : base(message) { }
}
[Serializable]
public class JsonInvalidTypeException : Exception
{
    public JsonInvalidTypeException(string message) : base(message) { }
}
[Serializable]
public class JsonNullException : Exception
{
    public JsonNullException(string message) : base(message) { }
}