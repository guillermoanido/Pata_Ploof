using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.Core
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        const string PrefabName = "Music Player";

        [Header("Scenes")]
        [Tooltip("Scenes where the music stops; leaving one starts the song again from the top.")]
        [SerializeField] string[] silentScenes = { "Main Menu", "Cutscene" };

        static MusicPlayer instance;

        AudioSource speaker;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            if (instance != null)
                return;

            var prefab = Resources.Load<MusicPlayer>(PrefabName);

            if (prefab == null)
            {
                Debug.LogWarning($"No '{PrefabName}' prefab in a Resources folder, so there is no music.");
                return;
            }

            instance = Instantiate(prefab);
            DontDestroyOnLoad(instance.gameObject);
        }

        void Awake()
        {
            speaker = GetComponent<AudioSource>();
            speaker.ignoreListenerPause = true;
        }

        void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

        void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (IsSilent(scene.name))
                speaker.Stop();
            else if (!speaker.isPlaying && speaker.clip != null)
                speaker.Play();
        }

        bool IsSilent(string sceneName)
        {
            foreach (string silent in silentScenes)
            {
                if (silent == sceneName)
                    return true;
            }

            return false;
        }
    }
}
