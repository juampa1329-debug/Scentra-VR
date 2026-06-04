using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scentra.PanelesVR.Core
{
    public sealed class QuestBootLoader : MonoBehaviour
    {
        [SerializeField] private string trainingSceneName = "SCN_InstalacionPanelesVR_MVP";
        [SerializeField] private float minimumBootFrameDelay = 0.25f;

        private IEnumerator Start()
        {
            QuestStartupDiagnostics.Write("boot scene started");
            yield return null;
            yield return new WaitForSecondsRealtime(minimumBootFrameDelay);

            QuestStartupDiagnostics.Write($"loading training scene {trainingSceneName}");
            var operation = SceneManager.LoadSceneAsync(trainingSceneName, LoadSceneMode.Single);
            if (operation == null)
            {
                QuestStartupDiagnostics.Write($"failed to start async load for {trainingSceneName}");
                yield break;
            }

            while (!operation.isDone)
                yield return null;

            QuestStartupDiagnostics.Write($"training scene loaded {trainingSceneName}");
        }
    }
}
