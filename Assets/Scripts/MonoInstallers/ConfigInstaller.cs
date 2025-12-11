using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "ConfigInstaller", menuName = "Configs/ConfigInstaller")]
public class ConfigInstaller : ScriptableObjectInstaller<ConfigInstaller>
{
    public LevelsConfig levelsConfig;
    public List<HiddenObject> hiddenObjectsConfig;
    public override void InstallBindings()
    {
        Container.BindInstance(levelsConfig).AsCached();
        Container.BindInstance(hiddenObjectsConfig).AsCached();
    }
}

[Serializable]
public class LevelsConfig
{
    public int maxSearchObjects = 3;
    public List<LevelSettings> levelSettings;
}

[Serializable]
public class LevelSettings
{
    public TimerSettings timerSettings;
    public HiddenObjectsListType hiddenObjectsListType;
    public List<HiddenObjectPosition> hiddenObjectsPositionsList;
}

[Serializable]
public class TimerSettings
{
    public bool enabled;
    public int timeInSeconds;
}

[Serializable]
public class HiddenObject
{
    public HiddenObjectType type;
    public string name;
    public Sprite sceneSprite;
    public Sprite uiSprite;
}

[Serializable]
public class HiddenObjectPosition
{
    public HiddenObjectType type;
    public Vector2 position;
}