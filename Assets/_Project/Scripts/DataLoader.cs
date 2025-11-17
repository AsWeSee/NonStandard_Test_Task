using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

/// <summary>
/// Сервис, отвечающий за чтение и десериализацию файлов с матрицами из папки StreamingAssets.
/// </summary>
public class DataLoader
{
    /// <summary>
    /// Читает указанный JSON-файл и возвращает список матриц 4x4.
    /// </summary>
    /// <param name="fileName">Имя файла (например, "model.json").</param>
    /// <returns>Список матриц. Если файл не найден или пуст, возвращает пустой список.</returns>
    public List<Matrix4x4> ReadMatricesFromJson(string fileName)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        List<Matrix4x4> result = new();
        
        if (File.Exists(path))
        {
            string jsonContent = File.ReadAllText(path);

            result = JsonConvert.DeserializeObject<List<Matrix4x4>>(jsonContent);
        }
        else
        {
            Debug.LogError($"[DataLoader] Файл не найден по пути: {path}"); 
        }
        return result;
    }

    public async UniTask<List<Matrix4x4>> ReadMatricesFromJsonAsync(string fileName, CancellationToken ct = default)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        if (File.Exists(path))
        {
            string jsonContent = await File.ReadAllTextAsync(path, ct);

            return JsonConvert.DeserializeObject<List<Matrix4x4>>(jsonContent);
        }
        return new List<Matrix4x4>();
    }
}