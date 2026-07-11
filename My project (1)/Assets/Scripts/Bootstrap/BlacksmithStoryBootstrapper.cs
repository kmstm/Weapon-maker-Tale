using BlacksmithStory.Managers;
using BlacksmithStory.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlacksmithStory.Bootstrap
{
    public class BlacksmithStoryBootstrapper : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (SceneManager.GetActiveScene().name == "Maker_Test")
            {
                return;
            }

            if (FindFirstObjectByType<BlacksmithCycleUI>() != null)
            {
                return;
            }

            GameObject root = new GameObject("Blacksmith Story Runtime");
            root.AddComponent<CommissionManager>();
            root.AddComponent<CraftingCycleManager>();
            root.AddComponent<SwordRecordManager>();
            root.AddComponent<BlacksmithCycleUI>();
            DontDestroyOnLoad(root);
        }
    }
}
