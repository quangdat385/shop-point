using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShopDev.Application.Utils
{
    /// <summary>
    /// Helper để loại bỏ null, empty collections, và default values từ object
    /// </summary>
    public static class JsonCleanupHelper
    {
        /// <summary>
        /// Loại bỏ tất cả properties có giá trị null, empty, hoặc default
        /// </summary>
        public static Dictionary<string, object>? CleanObject<T>(T obj)
        {
            if (obj == null)
                return null;

            var result = new Dictionary<string, object>();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                var value = prop.GetValue(obj);

                if (ShouldInclude(value, prop.PropertyType))
                {
                    // Recursively clean nested objects
                    if (IsComplexType(prop.PropertyType) && !IsCollection(prop.PropertyType))
                    {
                        var cleanedNested = CleanObjectDynamic(value);
                        if (cleanedNested != null && cleanedNested.Count > 0)
                        {
                            result[GetPropertyName(prop)] = cleanedNested;
                        }
                    }
                    else if (IsCollection(prop.PropertyType) && value is IEnumerable enumerable)
                    {
                        var cleanedList = CleanCollection(enumerable);
                        if (cleanedList.Count > 0)
                        {
                            result[GetPropertyName(prop)] = cleanedList;
                        }
                    }
                    else
                    {
                        result[GetPropertyName(prop)] = value!;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Clean object động (không cần generic type)
        /// </summary>
        public static Dictionary<string, object>? CleanObjectDynamic(object? obj)
        {
            if (obj == null)
                return null;

            var result = new Dictionary<string, object>();
            var type = obj.GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                try
                {
                    var value = prop.GetValue(obj);

                    if (ShouldInclude(value, prop.PropertyType))
                    {
                        if (IsComplexType(prop.PropertyType) && !IsCollection(prop.PropertyType))
                        {
                            var cleanedNested = CleanObjectDynamic(value);
                            if (cleanedNested != null && cleanedNested.Count > 0)
                            {
                                result[GetPropertyName(prop)] = cleanedNested;
                            }
                        }
                        else if (IsCollection(prop.PropertyType) && value is IEnumerable enumerable)
                        {
                            var cleanedList = CleanCollection(enumerable);
                            if (cleanedList.Count > 0)
                            {
                                result[GetPropertyName(prop)] = cleanedList;
                            }
                        }
                        else
                        {
                            result[GetPropertyName(prop)] = value!;
                        }
                    }
                }
                catch
                {
                    // Skip properties that can't be read
                }
            }

            return result;
        }

        /// <summary>
        /// Clean collection và các items bên trong
        /// </summary>
        private static List<object> CleanCollection(IEnumerable enumerable)
        {
            var result = new List<object>();

            foreach (var item in enumerable)
            {
                if (item == null)
                    continue;

                if (IsComplexType(item.GetType()))
                {
                    var cleanedItem = CleanObjectDynamic(item);
                    if (cleanedItem != null && cleanedItem.Count > 0)
                    {
                        result.Add(cleanedItem);
                    }
                }
                else if (!IsDefaultValue(item, item.GetType()))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        /// <summary>
        /// Kiểm tra xem value có nên include trong kết quả không
        /// </summary>
        private static bool ShouldInclude(object? value, Type type)
        {
            // Null check
            if (value == null)
                return false;

            // Empty string check
            if (value is string str && string.IsNullOrEmpty(str))
                return false;

            // Empty collection check
            if (value is ICollection collection && collection.Count == 0)
                return false;

            if (value is IEnumerable enumerable && !enumerable.Cast<object>().Any() && type != typeof(string))
                return false;

            // Default value check
            if (IsDefaultValue(value, type))
                return false;

            return true;
        }

        /// <summary>
        /// Kiểm tra giá trị có phải default không
        /// </summary>
        private static bool IsDefaultValue(object value, Type type)
        {
            // Numeric defaults
            if (type == typeof(int) && (int)value == 0) return true;
            if (type == typeof(long) && (long)value == 0) return true;
            if (type == typeof(decimal) && (decimal)value == 0) return true;
            if (type == typeof(double) && (double)value == 0) return true;
            if (type == typeof(float) && (float)value == 0) return true;
            if (type == typeof(short) && (short)value == 0) return true;
            if (type == typeof(byte) && (byte)value == 0) return true;

            // Boolean default
            if (type == typeof(bool) && (bool)value == false) return true;

            // DateTime default
            if (type == typeof(DateTime) && (DateTime)value == DateTime.MinValue) return true;

            // Guid default
            if (type == typeof(Guid) && (Guid)value == Guid.Empty) return true;

            return false;
        }

        /// <summary>
        /// Kiểm tra có phải complex type không (class, không phải primitive)
        /// </summary>
        private static bool IsComplexType(Type type)
        {
            return type.IsClass
                && type != typeof(string)
                && !type.IsPrimitive
                && !type.IsEnum
                && !IsCollection(type);
        }

        /// <summary>
        /// Kiểm tra có phải collection không
        /// </summary>
        private static bool IsCollection(Type type)
        {
            return type != typeof(string)
                && (typeof(IEnumerable).IsAssignableFrom(type)
                    || type.IsArray
                    || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)));
        }

        /// <summary>
        /// Lấy tên property (ưu tiên JsonPropertyName attribute)
        /// </summary>
        private static string GetPropertyName(PropertyInfo prop)
        {
            var jsonAttr = prop.GetCustomAttribute<JsonPropertyNameAttribute>();
            return jsonAttr?.Name ?? ToSnakeCase(prop.Name);
        }

        /// <summary>
        /// Convert PascalCase sang snake_case
        /// </summary>
        private static string ToSnakeCase(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            var result = new System.Text.StringBuilder();
            for (int i = 0; i < str.Length; i++)
            {
                var c = str[i];
                if (char.IsUpper(c))
                {
                    if (i > 0)
                        result.Append('_');
                    result.Append(char.ToLower(c));
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }

        /// <summary>
        /// Serialize object thành JSON string đã được clean
        /// </summary>
        public static string ToCleanJson<T>(T obj)
        {
            var cleaned = CleanObject(obj);
            return JsonSerializer.Serialize(cleaned, new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            });
        }
    }
}
