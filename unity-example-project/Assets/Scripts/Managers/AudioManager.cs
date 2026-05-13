using UnityEngine;
using System.Collections.Generic;

namespace ExampleGame.Managers
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [System.Serializable]
        public class SoundEntry
        {
            public string name;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
            [Range(0.5f, 1.5f)] public float pitch = 1f;
            public bool loop;
        }

        [SerializeField] private SoundEntry[] sounds;

        private Dictionary<string, AudioSource> sources = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            foreach (var s in sounds)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.clip = s.clip;
                src.volume = s.volume;
                src.pitch = s.pitch;
                src.loop = s.loop;
                sources[s.name] = src;
            }
        }

        public void Play(string soundName)
        {
            if (sources.TryGetValue(soundName, out var src))
                src.Play();
            else
                Debug.LogWarning($"AudioManager: sound '{soundName}' not found.");
        }

        public void Stop(string soundName)
        {
            if (sources.TryGetValue(soundName, out var src))
                src.Stop();
        }
    }
}
