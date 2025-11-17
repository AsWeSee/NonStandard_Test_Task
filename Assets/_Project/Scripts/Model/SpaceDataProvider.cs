using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Storage and loader for Model and Space
/// </summary>
public class SpaceDataProvider
{
    /// <summary>
    /// List of Model Matrices that will be used for offcet search
    /// </summary>
    public IReadOnlyList<Matrix4x4> ModelMatrices { get; }

    /// <summary>
    /// List of Space matrices that are context for Model search
    /// </summary>
    public IReadOnlyList<Matrix4x4> SpaceMatrices { get; }

    /// <summary>
    /// </summary>
    /// <param name="loader">Service that loads Matrix4x4 from JSON.</param>
    public SpaceDataProvider(DataLoader loader)
    {
        Debug.Log("[SpaceDataProvider] Loading Data");

        ModelMatrices = loader.ReadMatricesFromJson("model.json");
        SpaceMatrices = loader.ReadMatricesFromJson("space.json");

        Debug.Log($"[SpaceDataProvider] Loaded model 4x4 count: {ModelMatrices.Count}. Loaded space 4x4 count {SpaceMatrices.Count}");
    }
}