using UnityEngine;
using VContainer;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

/// <summary>
/// Отвечает за всю визуализацию на сцене.
/// Создает визуальные представления данных и хранит на них ссылки
/// для последующих манипуляций и анимаций.
/// </summary>
public class SceneVisualizer : MonoBehaviour
{
    [Header("Настройки визуализации")]
    public GameObject modelBlockPrefab;
    public GameObject spaceBlockPrefab;

    public Transform modelContainer;
    public Transform spaceContainer;

    [Header("Настройки анимации")]
    [Tooltip("Время в секундах для анимации перемещения")]
    public float animationDuration = 2.0f;


    // --- Списки для хранения ссылок на созданные игровые объекты ---
    private readonly List<GameObject> _modelBlockInstances = new List<GameObject>();
    private readonly List<GameObject> _spaceBlockInstances = new List<GameObject>();

    private SpaceDataProvider _dataProvider;
    private OffsetFinder _offsetFinder;
    private AnimationController _animationController;
    private ResultExporter _resultExporter;

    [Inject]
    public void Construct(SpaceDataProvider dataProvider, OffsetFinder offsetFinder, ResultExporter resultExporter)
    {
        _dataProvider = dataProvider;
        _offsetFinder = offsetFinder;
        _resultExporter = resultExporter;

        _animationController = new AnimationController();
    }

    private async void Start()
    {
        Debug.Log($"[SceneVisualizer] Start");

        InstantiateBlocks(_dataProvider.ModelMatrices, modelBlockPrefab, modelContainer, _modelBlockInstances);
        InstantiateBlocks(_dataProvider.SpaceMatrices, spaceBlockPrefab, spaceContainer, _spaceBlockInstances);

        Debug.Log($"[SceneVisualizer] Blocks placed. Offcet search started");

        List<Matrix4x4> foundOffsets = await _offsetFinder.FindAllOffsetsAsync();

   
        if (foundOffsets.Count > 0)
        {
            await _resultExporter.ExportOffsetsAsync(foundOffsets);
            await _animationController.AnimateAllOffsetsAsync(modelContainer, foundOffsets);
        } 
        else
        {
            Debug.LogWarning($"[SceneVisualizer] No offcet found");
        }
    }

    /// <summary>
    /// Создает визуальные блоки на сцене
    /// </summary>
    /// <param name="matrices">Список матриц для позиционирования.</param>
    /// <param name="prefab">Префаб для создания.</param>
    /// <param name="container">Родительский Transform.</param>
    /// <param name="createdBlocksList">Список, в который будут добавлены созданные объекты.</param>
    private void InstantiateBlocks(IReadOnlyList<Matrix4x4> matrices, GameObject prefab, Transform container, List<GameObject> createdBlocksList)
    {
        if (matrices == null) return;

        createdBlocksList.Clear();

        foreach (Matrix4x4 matrix in matrices)
        {
            GameObject block = Instantiate(prefab, container);
            ApplyMatrixToTransform(matrix, block.transform);

            createdBlocksList.Add(block);
        }
    }

    /// <summary>
    /// Разбирает матрицу на позицию, вращение и масштаб и применяет их к Transform.
    /// </summary>
    private void ApplyMatrixToTransform(Matrix4x4 matrix, Transform targetTransform)
    {
        targetTransform.position = matrix.GetPosition();
        targetTransform.rotation = matrix.rotation;
        targetTransform.localScale = matrix.lossyScale;
    }

}