using System;
using Core;
using UnityEngine;
using Views;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private HiddenObjectsController hiddenObjectsController;
    [SerializeField] private HiddenObjectViewSettings hiddenObjectViewSettings;
    
    public override void InstallBindings()
    {
        Container.Bind<HiddenObjectsController>().FromInstance(hiddenObjectsController).AsSingle();
        Container.Bind<HiddenObjectViewSettings>().FromInstance(hiddenObjectViewSettings).AsCached();
    }
}

[Serializable]
public class HiddenObjectViewSettings
{
    public HiddenObjectView prefab;
    public Transform container;
}