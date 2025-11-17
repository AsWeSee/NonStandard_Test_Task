using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Реализует интерфейс IEqualityComparer для структуры Matrix4x4.
/// Позволяет использовать Matrix4x4 в качестве ключей в словарях (Dictionary)
/// и элементов в хэш-наборах (HashSet) с учетом погрешностей вычислений с плавающей запятой.
/// </summary>
public class Matrix4x4EqualityComparer : IEqualityComparer<Matrix4x4>
{
    /// <summary>
    /// Допустимая погрешность при сравнении двух чисел с плавающей запятой.
    /// Если разница между числами меньше этого значения, они считаются равными.
    /// </summary>
    private readonly float _epsilon;
    private readonly float _inverseEpsilon;
    
    /// <summary>
    /// Конструктор компаратора.
    /// </summary>
    /// <param name="epsilon">Положительное значение для погрешности сравнения.</param>
    public Matrix4x4EqualityComparer(float epsilon = 0.0001f)
    {
        _epsilon = epsilon;
        _inverseEpsilon = 1/epsilon;
    }

    /// <summary>
    /// Определяет, равны ли две матрицы с учетом заданной погрешности.
    /// </summary>
    /// <returns>True, если все 16 компонентов матриц попарно равны в пределах эпсилон.</returns>
    public bool Equals(Matrix4x4 a, Matrix4x4 b)
    {
        for (int i = 0; i < 16; ++i)
        {
            if (Mathf.Abs(a[i] - b[i]) > _epsilon)
            {
                // Если разница хотя бы одного элемента больше погрешности,
                // то матрицы не считаются равными.
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Вычисляет квантованный хэш-код, который устойчив к небольшим погрешностям.
    /// </summary>
    /// <remarks>
    /// 17 и 23 это нечетные простые числа. Часто используется в хэшах чтобы было меньше коллизий
    /// </remarks>
    public int GetHashCode(Matrix4x4 obj)
    {
        unchecked // чтобы при умножении не вылетала ошибка переполнения. Для хэшей это нормально
        {
            int hash = 17;

            for (int i = 0; i < 16; i++)
            {
                // Для каждого элемента вычисляем его "квантованный" хэш-код
                // и добавляем к общему хэшу, используя простое число для лучшего распределения.

                // Умножаем на обратный эпсилон и приводим к int, чтобы "привязать"
                // значение к сетке. Это гарантирует, что близкие значения дадут одинаковый результат.
                hash = hash * 23 + ((int)(obj[i] * _inverseEpsilon));
            }
            return hash;
        }
    }

    public int GetHashCodeOld(Matrix4x4 obj)
    {
        // и уменьшения количества коллизий (когда у разных объектов одинаковый хэш-код).
        unchecked // Отключаем проверку на переполнение для операций с хэш-кодами
        {
            int hash = 17; // Простое начальное число
            hash = hash * 23 + obj.m00.GetHashCode();
            hash = hash * 23 + obj.m11.GetHashCode();
            hash = hash * 23 + obj.m22.GetHashCode();
            hash = hash * 23 + obj.m33.GetHashCode();
            return hash;
        }
    }
    
}