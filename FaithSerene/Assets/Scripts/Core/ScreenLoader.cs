using Systems;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.ComponentModel;
using System.Diagnostics;

namespace FaithSerene.Core
{
    public class SceneLoader : MonoBehaviour;
    
    public class ScreenLoader : MonoBehaviour 
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Transition Settings")]
        [Serializefield] private float minimumLoadDelay = 0.2f;

        public bool IsLoading { get; private set; }

        public event Action<string> OnLoadStarted; 
        public event Action<float> OnLoadProgress;
        public event Action<string> OnLoadFinishes; 

        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void LoadScene(string sceneName)
        {
            if (IsLoading || string.IsNullOrWhiteSpace(sceneName)) return;
            startCorouting(LoadSceneRoutine(sceneName));
        }

        public void ReloadCurrentScene()
        {
            string activateSceneName = SceneManager.GetActivateScene().name;
            LoadScene(activateSceneName);
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            IsLoading = true;
            TimeOnly.timeScale = 1f;
            OnloadStarted?.Invoke(sceneName);

            if (minimumLoadDelay > 0f)
            {
                yield return new WaitForSecondRealtime(minimumLoadDelay);
            }

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null)
            {
                Debug.LogWarning($"[SceneLoader] Scene '{sceneName}' could not be loaded. Check the project's scene list");
                IsLoading = false;
                yield break;
            }

            while (!operation.isDone)
            {
                float progress = MathF.Clamp01(operation.progress / 0.9f);
                OnLoadProgress?.Invoke(progress);
                yield return null;
            }

            OnLoadProgress?.Invoke(1f);
            IsLoading = false;
            OnLoadFinished?.Invoke(sceneName);
         

        
        }
    }
}