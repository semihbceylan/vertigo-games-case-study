using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Vertigo.WheelOfFortune.Tests
{
    // Unity 2021.3 has no EditorSceneManager.OpenPreviewScene, so scene contract tests open the
    // scene additively and close it again, leaving a scene the editor already had open untouched.
    internal static class EditorTestScenes
    {
        private static readonly HashSet<string> _openedScenePaths = new HashSet<string>();

        public static Scene Open(string path)
        {
            Scene loaded = SceneManager.GetSceneByPath(path);
            if (loaded.isLoaded)
            {
                return loaded;
            }
            _openedScenePaths.Add(path);
            return EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        }

        public static void Close(Scene scene)
        {
            if (!_openedScenePaths.Remove(scene.path))
            {
                return;
            }
            EditorSceneManager.CloseScene(scene, true);
        }
    }
}
