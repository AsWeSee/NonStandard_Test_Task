using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Сервис, отвечающий за экспорт результатов (списка матриц) в JSON-файл.
/// </summary>
public class ResultExporter
{
    /// <summary>
    /// Асинхронно сериализует список матриц в JSON и сохраняет его в файл.
    /// </summary>
    /// <param name="offsets">Список найденных смещений для сохранения.</param>
    /// <param name="fileName">Имя файла, в который будут сохранены результаты.</param>
    public async UniTask ExportOffsetsAsync(List<Matrix4x4> offsets, string fileName = "found_offsets.json")
    {
        Debug.Assert(offsets != null, "[ResultExporter] Offsets are null");
        Debug.Assert(offsets.Count > 0, "[ResultExporter] Offets are empty");

        Debug.Log($"[ResultExporter] Start export offsets {offsets.Count}");

        try
        {

            var dataToSerialize = new List<MatrixData>();
            foreach (var matrix in offsets)
            {
                dataToSerialize.Add(new MatrixData(matrix));
            }

            // Formatting.Indented читаемый для человека (с отступами).
            string jsonContent = JsonConvert.SerializeObject(dataToSerialize, Formatting.Indented);

            string path = Path.Combine(Application.persistentDataPath, fileName);

            await File.WriteAllTextAsync(path, jsonContent);

            Debug.Log($"[ResultExporter] Export finished. Result in file: {path}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[ResultExporter] Error: {e.Message}");
        }
    }
}