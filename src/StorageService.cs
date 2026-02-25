using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Tizen;
using Tizen.System;

namespace FamilyHubTimer
{
    /// <summary>
    /// Handles persistent storage of timers using Tizen Preferences API.
    /// </summary>
    public class StorageService
    {
        private static readonly string LogTag = "FamilyHubTimer.Storage";
        private readonly string _storagePath;

        public StorageService()
        {
            _storagePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "FamilyHubTimer");

            try
            {
                if (!Directory.Exists(_storagePath))
                {
                    Directory.CreateDirectory(_storagePath);
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to create storage directory: {ex.Message}");
            }
        }

        /// <summary>
        /// Saves timers to local storage as JSON.
        /// </summary>
        public void SaveTimers(List<TimerModel> timers)
        {
            try
            {
                var timersData = timers.Select(t => t.ToDict()).ToList();
                var json = JsonHelper.ToJson(timersData);
                
                string filePath = Path.Combine(_storagePath, "timers.json");
                File.WriteAllText(filePath, json);
                Log.Info(LogTag, $"Saved {timers.Count} timers to {filePath}");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to save timers: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads timers from local storage.
        /// </summary>
        public List<TimerModel> LoadTimers()
        {
            try
            {
                string filePath = Path.Combine(_storagePath, "timers.json");
                
                if (!File.Exists(filePath))
                {
                    Log.Warn(LogTag, "No stored timers found");
                    return new List<TimerModel>();
                }

                string json = File.ReadAllText(filePath);
                var timersData = JsonHelper.FromJson<List<Dictionary<string, object>>>(json);
                
                var timers = timersData
                    .Select(d => TimerModel.FromDict(d))
                    .Where(t => t != null)
                    .ToList();

                Log.Info(LogTag, $"Loaded {timers.Count} timers from storage");
                return timers;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to load timers: {ex.Message}");
                return new List<TimerModel>();
            }
        }

        /// <summary>
        /// Clears all stored timers.
        /// </summary>
        public void ClearAll()
        {
            try
            {
                string filePath = Path.Combine(_storagePath, "timers.json");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Log.Info(LogTag, "Cleared all stored timers");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to clear storage: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Simple JSON helper for serialization/deserialization.
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// Converts object to JSON string.
        /// </summary>
        public static string ToJson(object obj)
        {
            try
            {
                // For simple objects, we'll implement basic JSON serialization
                if (obj is List<Dictionary<string, object>> list)
                {
                    return SerializeList(list);
                }
                return "{}";
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("JsonHelper", $"Serialization error: {ex.Message}");
                return "{}";
            }
        }

        /// <summary>
        /// Converts JSON string to object.
        /// </summary>
        public static T FromJson<T>(string json) where T : class
        {
            try
            {
                if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(List<>))
                {
                    return (T)(object)DeserializeList(json);
                }
                return null;
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("JsonHelper", $"Deserialization error: {ex.Message}");
                return null;
            }
        }

        private static string SerializeList(List<Dictionary<string, object>> list)
        {
            var items = list.Select(d => SerializeDict(d)).ToList();
            return "[" + string.Join(",", items) + "]";
        }

        private static string SerializeDict(Dictionary<string, object> dict)
        {
            var pairs = dict.Select(kvp => 
            {
                var key = EscapeString(kvp.Key);
                var value = kvp.Value == null ? "null" : SerializeValue(kvp.Value);
                return $"\"{key}\":{value}";
            }).ToList();
            return "{" + string.Join(",", pairs) + "}";
        }

        private static string SerializeValue(object value)
        {
            if (value == null) return "null";
            if (value is string s) return "\"" + EscapeString(s) + "\"";
            if (value is int || value is long) return value.ToString();
            if (value is bool b) return b ? "true" : "false";
            return "\"" + value.ToString() + "\"";
        }

        private static List<Dictionary<string, object>> DeserializeList(string json)
        {
            // Simple JSON deserialization without external libraries
            json = json.Trim();
            if (!json.StartsWith("[") || !json.EndsWith("]"))
                return new List<Dictionary<string, object>>();

            var result = new List<Dictionary<string, object>>();
            json = json.Substring(1, json.Length - 2);

            // This is a simple implementation - for production, use System.Text.Json
            var items = SplitJsonObjects(json);
            foreach (var item in items)
            {
                var dict = DeserializeDict(item);
                if (dict != null)
                    result.Add(dict);
            }

            return result;
        }

        private static Dictionary<string, object> DeserializeDict(string json)
        {
            var dict = new Dictionary<string, object>();
            json = json.Trim();
            if (!json.StartsWith("{") || !json.EndsWith("}"))
                return dict;

            json = json.Substring(1, json.Length - 2);
            var pairs = SplitJsonPairs(json);

            foreach (var pair in pairs)
            {
                var parts = SplitKeyValue(pair);
                if (parts.Length == 2)
                {
                    var key = parts[0].Trim().Trim('"');
                    var value = DeserializeValue(parts[1].Trim());
                    dict[key] = value;
                }
            }

            return dict;
        }

        private static object DeserializeValue(string value)
        {
            if (value == "null") return null;
            if (value.StartsWith("\"") && value.EndsWith("\""))
                return value.Substring(1, value.Length - 2);
            if (int.TryParse(value, out var intVal))
                return intVal;
            if (long.TryParse(value, out var longVal))
                return longVal;
            if (value == "true") return true;
            if (value == "false") return false;
            return value;
        }

        private static List<string> SplitJsonObjects(string json)
        {
            var objects = new List<string>();
            int depth = 0;
            int start = 0;

            for (int i = 0; i < json.Length; i++)
            {
                if (json[i] == '{')
                {
                    if (depth == 0) start = i;
                    depth++;
                }
                else if (json[i] == '}')
                {
                    depth--;
                    if (depth == 0)
                    {
                        objects.Add(json.Substring(start, i - start + 1));
                    }
                }
            }

            return objects;
        }

        private static List<string> SplitJsonPairs(string json)
        {
            var pairs = new List<string>();
            int depth = 0;
            int start = 0;

            for (int i = 0; i < json.Length; i++)
            {
                if (json[i] == '{' || json[i] == '[')
                    depth++;
                else if (json[i] == '}' || json[i] == ']')
                    depth--;
                else if (json[i] == ',' && depth == 0)
                {
                    pairs.Add(json.Substring(start, i - start));
                    start = i + 1;
                }
            }

            if (start < json.Length)
            {
                pairs.Add(json.Substring(start));
            }

            return pairs;
        }

        private static string[] SplitKeyValue(string pair)
        {
            int colonPos = -1;
            int depth = 0;
            bool inString = false;

            for (int i = 0; i < pair.Length; i++)
            {
                if (pair[i] == '"' && (i == 0 || pair[i - 1] != '\\'))
                    inString = !inString;
                else if (!inString && (pair[i] == '{' || pair[i] == '['))
                    depth++;
                else if (!inString && (pair[i] == '}' || pair[i] == ']'))
                    depth--;
                else if (!inString && pair[i] == ':' && depth == 0 && colonPos == -1)
                {
                    colonPos = i;
                    break;
                }
            }

            if (colonPos == -1)
                return new[] { pair };

            return new[] { pair.Substring(0, colonPos), pair.Substring(colonPos + 1) };
        }

        private static string EscapeString(string str)
        {
            return str.Replace("\\", "\\\\")
                     .Replace("\"", "\\\"")
                     .Replace("\n", "\\n")
                     .Replace("\r", "\\r");
        }
    }
}
