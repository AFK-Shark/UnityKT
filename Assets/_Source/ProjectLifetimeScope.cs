using UnityEngine;
using VContainer;
using VContainer.Unity;

public class ProjectLifetimeScope : LifetimeScope
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private ObstacleSpawner obstacleSpawner;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(gameManager);
        builder.RegisterComponent(uiManager);
        builder.RegisterComponent(obstacleSpawner);
    }
}