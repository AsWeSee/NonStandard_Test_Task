using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        RegisterModels(builder);
        RegisterServices(builder);
        RegisterViews(builder);
    }

    private void RegisterModels(IContainerBuilder builder)
    {
        builder.Register<SpaceDataProvider>(Lifetime.Singleton);
    }

    private void RegisterServices(IContainerBuilder builder)
    {
        builder.Register<DataLoader>(Lifetime.Singleton);
        builder.Register<OffsetFinder>(Lifetime.Singleton);
        builder.Register<ResultExporter>(Lifetime.Singleton);
    }

    private void RegisterViews(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<SceneVisualizer>();
    }
}
