using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;     

/// <summary>
/// Сервис отвечающий за поиск всех возможных смещений.
/// </summary>
public class OffsetFinder
{
    private readonly SpaceDataProvider _dataProvider;

    public OffsetFinder(SpaceDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    /// <summary>
    /// Асинхронно находит все матрицы смещения 'offset', удовлетворяющие условию.
    /// </summary>
    /// <param name="ct">Токен отмены для прерывания операции (опционально).</param>
    /// <returns>UniTask, который завершится со списком найденных матриц смещения.</returns>
    public async UniTask<List<Matrix4x4>> FindAllOffsetsAsync(CancellationToken ct = default)
    {
        Debug.Log("[OffsetFinder] Start Search");

        var result = await UniTask.RunOnThreadPool(() =>
        {
            var model = _dataProvider.ModelMatrices;
            var space = _dataProvider.SpaceMatrices;
            var foundOffsets = new List<Matrix4x4>();

            if (model == null || model.Count == 0 || space == null || space.Count == 0)
            {
                Debug.LogWarning("[OffsetFinder] Model or Space are empty. Stop Find.");
                return foundOffsets;
            }

            // Подготовка: Создаем HashSet для O(1) поиска в среднем
            // Найдено оффсетов для разных точностей:
            // 0.000001f -> 0 
            // 0.00001f -> 16
            // 0.0001f -> 20
            // 0.001f -> 20
            // 0.01f -> 20
            Matrix4x4EqualityComparer comparer = new(0.1f);
            var spaceHashSet = new HashSet<Matrix4x4>(space, comparer);

            Matrix4x4 anchorModel = model[0];
            if (anchorModel.determinant == 0)
            {
                Debug.LogError("[OffsetFinder] детерминант равен нулю. ");
                return foundOffsets;
            }
            Matrix4x4 anchorModelInverse = anchorModel.inverse;
            

            // Проход по всем элементам space
            foreach (Matrix4x4 s in space)
            {
                ct.ThrowIfCancellationRequested();

                Matrix4x4 candidateOffset = s * anchorModelInverse;
                bool isCandidateValid = true;

                // Проверяем кандидата на всех остальных матрицах модели
                for (int i = 1; i < model.Count; i++)
                {
                    Matrix4x4 transformedModel = candidateOffset * model[i];

                    //if (!ContainsMatrix(space, transformedModel, comparer)) // для дебага
                    if (!spaceHashSet.Contains(transformedModel))
                    {
                        isCandidateValid = false;
                        break; // Кандидат не подходит, прерываем проверку
                    }
                }

                if (isCandidateValid)
                {
                    foundOffsets.Add(candidateOffset);
                }
            }

            Debug.Log($"[OffsetFinder] Поиск в фоновом потоке завершен. Найдено смещений: {foundOffsets.Count}");
            return foundOffsets;

        }, cancellationToken: ct);

        Debug.Log("[OffsetFinder] Результат поиска получен в основном потоке.");
        return result;
    }

    /// Вспомогательный метод, который ищет матрицу в списке путем прямого перебора,
    /// используя кастомный компаратор для сравнения.
    /// </summary>
    /// <param name="matrixList">Список, в котором ищем.</param>
    /// <param name="matrixToFind">Матрица, которую нужно найти.</param>
    /// <param name="comparer">Компаратор для сравнения с погрешностью.</param>
    /// <returns>True, если матрица найдена в списке.</returns>
    private bool ContainsMatrix(IReadOnlyList<Matrix4x4> matrixList, Matrix4x4 matrixToFind, Matrix4x4EqualityComparer comparer)
    {
        foreach (var matrixInList in matrixList)
        {
            // Используем надежный метод Equals из нашего компаратора
            if (comparer.Equals(matrixInList, matrixToFind))
            {
                return true; // Нашли!
            }
        }
        return false; // Не нашли после полного перебора
    }
}