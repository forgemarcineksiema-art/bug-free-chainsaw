using PabloMedellin.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PabloMedellin.Editor
{
    public static class CreateDevSceneMenu
    {
        [MenuItem("Pablo Medellin/Create Dev Greybox Scene")]
        public static void CreateDevGreyboxScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("Mini-Medellin Greybox Bootstrap");
            root.AddComponent<MiniMedellinGreyboxBuilder>().Build();
            EditorSceneManager.SaveScene(scene, "Assets/PabloMedellin/Scenes/FirstRouteDev.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("Created Assets/PabloMedellin/Scenes/FirstRouteDev.unity");
        }
    }
}
