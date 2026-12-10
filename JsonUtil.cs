using System.Web.Script.Serialization;

namespace Expensoo
{
    public static class JsonUtil
    {
        public static string Serialize(object value)
        {
            var serializer = new JavaScriptSerializer();
            return serializer.Serialize(value).Replace("<", "\\u003c");
        }
    }
}
