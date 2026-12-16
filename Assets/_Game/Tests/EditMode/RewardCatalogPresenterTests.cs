using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using Vertigo.WheelOfFortune.Core;

namespace Vertigo.WheelOfFortune.Tests
{
    public sealed class RewardCatalogPresenterTests
    {
        private const string CATALOG = "Vertigo.WheelOfFortune.Game.RewardCatalogPresenter";
        private const string SCREEN = "Vertigo.WheelOfFortune.UI.GameScreenView";

        [Test]
        public void PresentersAndInputDependOnRoleInterfaces()
        {
            Type hud = Game("SessionHudPresenter");
            Type presentation = Game("SessionPresenter");
            Type input = Game("SessionInputController");
            MethodBase hudConstructor = hud.GetConstructors()[0];
            MethodBase presentationConstructor = presentation.GetConstructors()[0];
            MethodBase presentationBind = presentation.GetMethod("Bind");
            MethodBase inputConstructor = input.GetConstructors()[0];
            MethodBase visualsConstructor = Game("WheelVisualPresenter").GetConstructors()[0];

            AssertRole(hudConstructor, "session", typeof(GameSession));
            AssertRole(hudConstructor, "events", typeof(EventBus));
            AssertRole(hudConstructor, "zoneView", View(SCREEN));
            AssertRole(hudConstructor, "rewardsView", View(SCREEN));
            AssertRole(hudConstructor, "leaveButton", View(SCREEN));
            AssertRole(hudConstructor, "spinButton", View("Vertigo.WheelOfFortune.UI.SpinButton"));
            AssertRole(hudConstructor, "rows", View(CATALOG));
            AssertRole(presentationConstructor, "spinner", View("Vertigo.WheelOfFortune.Wheel.WheelSpinner"));
            AssertRole(presentationConstructor, "zoneTransition", View(SCREEN));
            AssertRole(presentationConstructor, "lossPanel", View("Vertigo.WheelOfFortune.UI.FeedbackView"));
            AssertRole(presentationConstructor, "results", View("Vertigo.WheelOfFortune.UI.ResultsView"));
            AssertRole(presentationConstructor, "catalog", View(CATALOG));
            AssertRole(presentationConstructor, "rows", View(CATALOG));
            AssertRole(presentationBind, "session", typeof(GameSession));
            AssertRole(presentationBind, "reviveOffer", typeof(GameSession));
            AssertRole(inputConstructor, "session", typeof(GameSession));
            AssertRole(visualsConstructor, "catalog", View(CATALOG));
        }

        private static Type Game(string name)
        {
            return View("Vertigo.WheelOfFortune.Game." + name);
        }

        private static Type View(string fullName)
        {
            return Type.GetType(fullName + ", Assembly-CSharp", true);
        }

        private static void AssertRole(MethodBase member, string parameterName, Type implementation)
        {
            foreach (ParameterInfo parameter in member.GetParameters())
            {
                if (parameter.Name == parameterName)
                {
                    Assert.IsTrue(parameter.ParameterType.IsInterface, member.DeclaringType.Name + "." + parameterName);
                    Assert.IsTrue(parameter.ParameterType.IsAssignableFrom(implementation), member.DeclaringType.Name + "." + parameterName);
                    return;
                }
            }
            Assert.Fail(member.DeclaringType.Name + " has no parameter " + parameterName);
        }

        [Test]
        public void RowsAggregateConfiguredContentAndReuseTheirBuffer()
        {
            Type type = Type.GetType("Vertigo.WheelOfFortune.Game.RewardCatalogPresenter, Assembly-CSharp", true);
            object presenter = Activator.CreateInstance(type);
            type.GetMethod("Configure").Invoke(presenter, new object[] { AssetDatabase.LoadMainAssetAtPath("Assets/_Game/Data/Zones_Default.asset") });
            var wallet = new RewardWallet();
            wallet.Add(new RewardGrant("cash", 10));
            wallet.Add(new RewardGrant("gold", 20));
            wallet.Add(new RewardGrant("cash", 5));
            var build = type.GetMethod("BuildRows");
            var rows = (IList)build.Invoke(presenter, new object[] { wallet.Totals });
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual(15L, rows[IndexOf(rows, "cash")].GetType().GetField("Amount").GetValue(rows[IndexOf(rows, "cash")]));
            wallet.Clear();
            Assert.AreSame(rows, build.Invoke(presenter, new object[] { wallet.Totals }));
            Assert.AreEqual(0, rows.Count);
        }

        [Test]
        public void UnknownRewardContentIsRejectedRatherThanDisplayedRaw()
        {
            Type type = Type.GetType("Vertigo.WheelOfFortune.Game.RewardCatalogPresenter, Assembly-CSharp", true);
            object presenter = Activator.CreateInstance(type);
            type.GetMethod("Configure").Invoke(presenter, new object[] { AssetDatabase.LoadMainAssetAtPath("Assets/_Game/Data/Zones_Default.asset") });
            var wallet = new RewardWallet();
            wallet.Add(new RewardGrant("unconfigured", 10));
            var exception = Assert.Throws<System.Reflection.TargetInvocationException>(
                () => type.GetMethod("BuildRows").Invoke(presenter, new object[] { wallet.Totals }));
            Assert.IsInstanceOf<InvalidOperationException>(exception.InnerException);
        }

        private static int IndexOf(IList rows, string id)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if ((string)rows[i].GetType().GetField("Id").GetValue(rows[i]) == id)
                {
                    return i;
                }
            }
            Assert.Fail("Missing row " + id);
            return -1;
        }

        [Test]
        public void ConfiguredCatalogResolvesAuthoredRewardContent()
        {
            Type type = Type.GetType("Vertigo.WheelOfFortune.Game.RewardCatalogPresenter, Assembly-CSharp", true);
            object presenter = Activator.CreateInstance(type);
            var configuration = AssetDatabase.LoadMainAssetAtPath("Assets/_Game/Data/Zones_Default.asset");
            Assert.IsTrue(configuration);
            type.GetMethod("Configure").Invoke(presenter, new object[] { configuration });
            string[] assets = AssetDatabase.FindAssets("t:RewardDefinition", new[] { "Assets/_Game/Data" });
            int resolved = 0;
            foreach (string guid in assets)
            {
                var reward = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                string id = (string)reward.GetType().GetProperty("RewardId").GetValue(reward);
                if (type.GetMethod("Resolve").Invoke(presenter, new object[] { id }) != null)
                {
                    resolved++;
                }
            }
            Assert.Greater(resolved, 0);
        }
    }
}
