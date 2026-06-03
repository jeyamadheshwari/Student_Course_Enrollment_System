using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace CourseManagementSystem.Storage;

public static class FileStorage
{
    private static readonly string StorageDir = AppDomain.CurrentDomain.BaseDirectory;

    public static string GetFilePath(string fileName)
    {
        // Save files at base execution path or workspace path
        return Path.Combine(StorageDir, fileName);
    }

    public static T Load<T>(string fileName) where T : new()
    {
        string path = GetFilePath(fileName);
        if (!File.Exists(path))
        {
            return new T();
        }

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json) ?? new T();
        }
        catch
        {
            return new T();
        }
    }

    public static void Save<T>(string fileName, T data)
    {
        string path = GetFilePath(fileName);
        try
        {
            var opts = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, opts);
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing to file storage {fileName}: {ex.Message}");
        }
    }
}
