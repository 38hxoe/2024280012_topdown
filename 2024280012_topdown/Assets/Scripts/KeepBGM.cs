using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SceneBGM
{
    public string sceneName;          // 씬 이름 (예: Stage1, Stage2, Ending)
    public AudioClip clip;            // 재생할 노래 파일 (비워두면 소리 서서히 끄기)
    [Range(0f, 1f)]
    public float volume = 0.5f;       // 이 씬의 노래 볼륨
}

public class KeepBGM : MonoBehaviour
{
    public static KeepBGM instance;

    [Header("전환 부드러움 설정")]
    public float fadeDuration = 1.0f; // 곡이 바뀔 때 페이드 아웃/인 시간(초)

    [Header("씬별 노래 목록 (같은 노래면 끊김 없이 계속 재생)")]
    public SceneBGM[] sceneBGMs;

    [Header("목록에 없는 씬은 이전 노래 계속 재생?")]
    public bool keepIfNotFound = true;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene.name);
    }

    void PlayForScene(string sceneName)
    {
        SceneBGM found = null;
        if (sceneBGMs != null)
        {
            foreach (SceneBGM item in sceneBGMs)
            {
                if (item.sceneName == sceneName)
                {
                    found = item;
                    break;
                }
            }
        }

        // 목록에 없는 씬일 때
        if (found == null)
        {
            if (!keepIfNotFound)
            {
                ChangeBGM(null, 0f);
            }
            return;
        }

        // 이미 같은 노래가 재생 중이면 끊지 않고 볼륨만 맞춤
        if (audioSource.clip == found.clip && audioSource.isPlaying)
        {
            return;
        }

        ChangeBGM(found.clip, found.volume);
    }

    public void ChangeBGM(AudioClip newClip, float targetVolume)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(FadeRoutine(newClip, targetVolume));
    }

    IEnumerator FadeRoutine(AudioClip newClip, float targetVolume)
    {
        float startVolume = audioSource.volume;

        // 1. 기존 노래가 재생 중이면 서서히 줄이기
        if (audioSource.isPlaying && fadeDuration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
                yield return null;
            }
        }

        audioSource.Stop();
        audioSource.clip = newClip;

        // 2. 새 노래가 있으면 서서히 키우기
        if (newClip != null)
        {
            audioSource.volume = 0f;
            audioSource.Play();

            if (fadeDuration > 0f)
            {
                float elapsed = 0f;
                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    audioSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeDuration);
                    yield return null;
                }
            }

            audioSource.volume = targetVolume;
        }
        else
        {
            audioSource.volume = 0f;
        }

        fadeCoroutine = null;
    }
}