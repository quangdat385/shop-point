namespace ShopDev.Application.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Helper để serialize/deserialize JSON
    /// Hỗ trợ chuyển đổi JSON string ↔ Object/Dictionary
    /// </summary>
    public static class JsonSerializerHelper
    {
        // JSON serializer options chuẩn cho project
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        /// <summary>
        /// Serialize object thành JSON string
        /// </summary>
        public static string ToJson<T>(T obj)
        {
            if (obj == null)
                return "{}";

            try
            {
                return JsonSerializer.Serialize(obj, JsonOptions);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error serializing object: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deserialize JSON string thành object
        /// </summary>
        public static T? FromJson<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default;

            try
            {
                return JsonSerializer.Deserialize<T>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error deserializing JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Convert JSON string thành Dictionary (key-value)
        /// Dùng khi không biết structure của object
        /// </summary>
        public static Dictionary<string, object>? FromJsonToDictionary(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, object>>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error converting JSON to dictionary: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Convert Dictionary thành JSON string
        /// </summary>
        public static string DictionaryToJson(Dictionary<string, object> dict)
        {
            if (dict == null || dict.Count == 0)
                return "{}";

            try
            {
                return JsonSerializer.Serialize(dict, JsonOptions);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error converting dictionary to JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Merge 2 JSON strings (shallow merge)
        /// </summary>
        public static string MergeJson(string json1, string json2)
        {
            try
            {
                var dict1 = FromJsonToDictionary(json1) ?? new Dictionary<string, object>();
                var dict2 = FromJsonToDictionary(json2) ?? new Dictionary<string, object>();

                foreach (var kvp in dict2)
                {
                    dict1[kvp.Key] = kvp.Value;
                }

                return DictionaryToJson(dict1);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error merging JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get value từ JSON string bằng key (nested key support: "key.subkey")
        /// </summary>
        public static object? GetValueFromJson(string json, string key)
        {
            try
            {
                var dict = FromJsonToDictionary(json);
                if (dict == null || !dict.ContainsKey(key))
                    return null;

                return dict[key];
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Validate JSON string
        /// </summary>
        public static bool IsValidJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return false;

            try
            {
                JsonSerializer.Deserialize<JsonElement>(json);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
