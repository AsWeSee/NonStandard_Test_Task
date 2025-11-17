using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.Rendering.LookDev;

/// <summary>
/// Управляет анимацией найденных решений.
/// Анимирует перемещение контейнера с объектами Model.
/// </summary>
public class AnimationController
{
    [Tooltip("Время в секундах на анимацию одного смещения")]
    public float animationDuration = 2.0f;

    [Tooltip("Пауза в секундах между демонстрацией разных смещений")]
    public float pauseBetweenAnimations = 1.0f;

    private Transform _containerToAnimate;
    private Vector3 _initialPosition;
    private Quaternion _initialRotation;

    void Init(Transform containerToAnimate)
    {
        _containerToAnimate = containerToAnimate;
        // Сохраняем исходное состояние при старте
        _initialPosition = _containerToAnimate.position;
        _initialRotation = _containerToAnimate.rotation;
    }

    /// <summary>
    /// Главный публичный метод для запуска цикла анимаций.
    /// </summary>
    /// <param name="offsets">Список найденных матриц смещения для демонстрации.</param>
    public async UniTask AnimateAllOffsetsAsync(Transform containerToAnimate, List<Matrix4x4> offsets)
    {
        Debug.Assert(containerToAnimate != null, "[AnimationController] Animation contaner is null");
        Debug.Assert(offsets != null, "[AnimationController] offsets are null");
        Debug.Assert(offsets.Count != 0, "[AnimationController] offsets.Count are 0");

        Debug.Log($"[AnimationController]. Start animation of offsets: {offsets.Count}");
        Init(containerToAnimate);

        // Последовательно проигрываем анимацию для каждого найденного смещения
        foreach (var offset in offsets)
        {
            // Анимируем перемещение к текущему смещению
            await AnimateToOffsetAsync(offset);

            // Делаем паузу перед следующей анимацией
            await UniTask.Delay((int)(pauseBetweenAnimations * 1000));

            // Возвращаем контейнер в исходное состояние
            await AnimateToInitialStateAsync();

            // Еще одна небольшая пауза перед началом следующего цикла
            await UniTask.Delay(500);
        }

        Debug.Log("[AnimationController] Animation finished");
    }

    /// <summary>
    /// Асинхронно анимирует контейнер к состоянию, заданному матрицей смещения.
    /// </summary>
    private async UniTask AnimateToOffsetAsync(Matrix4x4 offset)
    {
        // Начальное состояние для этой конкретной анимации - текущее
        var startPosition = _containerToAnimate.position;
        var startRotation = _containerToAnimate.rotation;

        // Целевое состояние извлекается из матрицы смещения
        var targetPosition = offset.GetPosition();
        var targetRotation = offset.rotation;

        float elapsedTime = 0f;
        while (elapsedTime < animationDuration)
        {
            float t = elapsedTime / animationDuration;
            // Плавно интерполируем позицию и вращение родительского контейнера
            _containerToAnimate.position = Vector3.Lerp(startPosition, targetPosition, t);
            _containerToAnimate.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            elapsedTime += Time.deltaTime;
            await UniTask.Yield(); // Ждем следующего кадра
        }

        // Гарантируем точное финальное положение
        _containerToAnimate.position = targetPosition;
        _containerToAnimate.rotation = targetRotation;
    }

    /// <summary>
    /// Асинхронно возвращает контейнер в его начальное состояние.
    /// </summary>
    private async UniTask AnimateToInitialStateAsync()
    {
        var startPosition = _containerToAnimate.position;
        var startRotation = _containerToAnimate.rotation;

        float elapsedTime = 0f;
        while (elapsedTime < animationDuration / 2) // Возвращаемся быстрее
        {
            float t = elapsedTime / (animationDuration / 2);
            _containerToAnimate.position = Vector3.Lerp(startPosition, _initialPosition, t);
            _containerToAnimate.rotation = Quaternion.Slerp(startRotation, _initialRotation, t);

            elapsedTime += Time.deltaTime;
            await UniTask.Yield();
        }

        _containerToAnimate.position = _initialPosition;
        _containerToAnimate.rotation = _initialRotation;
    }



    /// <summary>
    /// Таск для плавной анимации всех блоков Model в позиции, заданные смещением.
    /// </summary>
    /// <param name="offset">Матрица смещения, которую нужно продемонстрировать.</param>
    //private async UniTask AnimateToOffsetAsync(Matrix4x4 offset)
    //{
    //    // Сохраняем начальные трансформации
    //    var startPositions = new Vector3[_modelBlockInstances.Count];
    //    var startRotations = new Quaternion[_modelBlockInstances.Count];
    //    for (int i = 0; i < _modelBlockInstances.Count; i++)
    //    {
    //        startPositions[i] = _modelBlockInstances[i].transform.position;
    //        startRotations[i] = _modelBlockInstances[i].transform.rotation;
    //    }

    //    float elapsedTime = 0f;

    //    while (elapsedTime < animationDuration)
    //    {
    //        float t = elapsedTime / animationDuration;

    //        for (int i = 0; i < _modelBlockInstances.Count; i++)
    //        {
    //            // Вычисляем целевую трансформацию
    //            Matrix4x4 originalMatrix = _dataProvider.ModelMatrices[i];
    //            Matrix4x4 targetMatrix = offset * originalMatrix;

    //            Vector3 targetPosition = targetMatrix.GetPosition();
    //            Quaternion targetRotation = targetMatrix.rotation;

    //            // Плавно двигаем и вращаем объект
    //            Transform blockTransform = _modelBlockInstances[i].transform;
    //            blockTransform.position = Vector3.Lerp(startPositions[i], targetPosition, t);
    //            blockTransform.rotation = Quaternion.Slerp(startRotations[i], targetRotation, t);
    //        }

    //        elapsedTime += Time.deltaTime;
    //        await UniTask.Yield(PlayerLoopTiming.Update);
    //    }

    //    // В конце на всякий прописать конечный трансформ если анимация не доведёт идеально до конца
    //    for (int i = 0; i < _modelBlockInstances.Count; i++)
    //    {
    //        Matrix4x4 targetMatrix = offset * _dataProvider.ModelMatrices[i];
    //        ApplyMatrixToTransform(targetMatrix, _modelBlockInstances[i].transform);
    //    }

    //    Debug.Log("[SceneVisualizer] Animation Finished");
    //}
}