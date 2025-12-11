using System;
using Core;
using UnityEngine;
using Views;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private HiddenObjectsController hiddenObjectsController;
    [SerializeField] private HiddenObjectViewSettings hiddenObjectViewSettings;
    
    [Space]
    [SerializeField] private UiSearchObjectsController uiSearchObjectsController;
    [SerializeField] private UiSearchObjectViewSettings uiSearchObjectViewSettings;
    
    [Space]
    [SerializeField] private TimerController timerController;
    [SerializeField] private LevelsController levelsController;
    
    [Space]
    [SerializeField] private WindowsController windowsController;
    
    public override void InstallBindings()
    {
        Container.Bind<HiddenObjectsController>().FromInstance(hiddenObjectsController).AsSingle();
        Container.Bind<HiddenObjectViewSettings>().FromInstance(hiddenObjectViewSettings).AsCached();
        Container.BindMemoryPool<HiddenObjectView, HiddenObjectView.Factory>()
            .WithInitialSize(5)
            .FromComponentInNewPrefab(hiddenObjectViewSettings.prefab)
            .UnderTransform(hiddenObjectViewSettings.container);
        
        Container.Bind<UiSearchObjectsController>().FromInstance(uiSearchObjectsController).AsSingle();
        Container.Bind<UiSearchObjectViewSettings>().FromInstance(uiSearchObjectViewSettings).AsCached();
        Container.BindMemoryPool<UiSearchObjectView, UiSearchObjectView.Factory>()
            .WithInitialSize(5)
            .FromComponentInNewPrefab(uiSearchObjectViewSettings.prefab)
            .UnderTransform(uiSearchObjectViewSettings.container);

        Container.Bind<TimerController>().FromInstance(timerController).AsSingle();
        Container.Bind<LevelsController>().FromInstance(levelsController).AsSingle();
        
        Container.Bind<WindowsController>().FromInstance(windowsController).AsSingle();
    }
}

[Serializable]
public class HiddenObjectViewSettings
{
    public HiddenObjectView prefab;
    public Transform container;
}

[Serializable]
public class UiSearchObjectViewSettings
{
    public UiSearchObjectView prefab;
    public Transform container;
}