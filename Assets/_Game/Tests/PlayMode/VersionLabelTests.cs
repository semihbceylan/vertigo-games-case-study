using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Vertigo.WheelOfFortune.Tests
{
    public sealed class VersionLabelTests
    {
        [UnityTest]
        public IEnumerator GameSceneShowsTheApplicationVersion()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            Type type = Type.GetType("Vertigo.WheelOfFortune.UI.VersionLabel, Assembly-CSharp", true);
            const BindingFlags FLAGS = BindingFlags.Instance | BindingFlags.NonPublic;
            int count = 0;
            foreach (UnityEngine.Object candidate in Resources.FindObjectsOfTypeAll(type))
            {
                var view = (Behaviour)candidate;
                if (view.gameObject.scene != SceneManager.GetActiveScene() || !view.isActiveAndEnabled)
                {
                    continue;
                }
                count++;
                var label = (Component)type.GetField("_label", FLAGS).GetValue(view);
                Assert.IsTrue(label);
                Assert.IsTrue(label.gameObject.activeInHierarchy);
                var text = (string)label.GetType().GetProperty("text").GetValue(label, null);
                StringAssert.Contains(Application.version, text);
            }
            Assert.AreEqual(1, count);
        }
    }
}
