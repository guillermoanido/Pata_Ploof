using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.Core
{
    public class MusicPlayer : MonoBehaviour
    {
        const string PrefabName = "Music Player";

        [Tooltip("The song looped through the levels, carrying on from one level to the next.")]
        public AudioClip song;

        [Tooltip("The song's loudness, before the Volume setting.")]
        [Range(0f, 1f)] public float loudness = 0.6f;

        [Tooltip("Scenes where the music stops; leaving one starts the song again from the top.")]
        public string[] silentScenes = { "Main Menu", "Cutscene" };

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
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.clip = song;
            speaker.loop = true;
            speaker.volume = loudness;
            speaker.playOnAwake = false;
            speaker.ignoreListenerPause = true;
        }

        void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

        void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (IsSilent(scene.name))
                speaker.Stop();
            else if (!speaker.isPlaying && song != null)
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
