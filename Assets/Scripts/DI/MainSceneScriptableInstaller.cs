using Logging;
using Settings;
using UnityEngine;
using Zenject;

namespace DI
{
    [CreateAssetMenu(fileName = "MainSceneScriptableInstaller", menuName = "Installers/MainSceneScriptableInstaller")]
    public class MainSceneScriptableInstaller: ScriptableObjectInstaller<MainSceneScriptableInstaller>
    {
        [SerializeField] private LogSettings _logSettings;
        [SerializeField] private AgentSettings _agentSettings;

        public override void InstallBindings()
        {
            Container.BindInstance(_logSettings).AsSingle();
            Container.BindInstance(_agentSettings).AsSingle();
        }
    }
}