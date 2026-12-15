using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Vertigo.WheelOfFortune.Core;

namespace Vertigo.WheelOfFortune.Tests
{
    /// <summary>
    /// Checks the zone assets that ship in the build, not test-built rules: normal zones have one
    /// bomb and no exit, every fifth zone is safe, every thirtieth is super.
    /// </summary>
    public sealed class ShippedZoneDataTests
    {
        #region Fixture

        private const string GAME_CONFIG_PATH = "Assets/_Game/Data/GameConfig_Default.asset";
        private const string FACTORY_TYPE = "Vertigo.WheelOfFortune.Data.WheelTierFactory, Assembly-CSharp";
        private const string NORMAL_ID = "normal";
        private const string SAFE_ID = "safe";
        private const string SUPER_ID = "super";
        private const int SAFE_INTERVAL = 5;
        private const int SUPER_INTERVAL = 30;
        private const int EXPECTED_FINAL_ZONE = 60;
        private const int RANDOM_SEED = 1;

        private ZoneRules _rules;
        private IZoneWheelFactory _factory;
        private int _startingZone;
        private int _finalZone;

        [SetUp]
        public void SetUp()
        {
            var config = AssetDatabase.LoadAssetAtPath<ScriptableObject>(GAME_CONFIG_PATH);
            Assert.IsTrue(config, GAME_CONFIG_PATH);
            object zones = GetProperty(config, "Zones");
            Assert.IsNotNull(zones, "Game configuration has no zone configuration.");
            _rules = (ZoneRules)zones.GetType().GetMethod("ToRules").Invoke(zones, null);
            _factory = (IZoneWheelFactory)Activator.CreateInstance(Type.GetType(FACTORY_TYPE, true), zones);
            _startingZone = (int)GetProperty(zones, "StartingZone");
            _finalZone = (int)GetProperty(zones, "FinalZone");

            // The loops below must reach both super zones of the shipped run.
            Assert.AreEqual(ZoneRules.FIRST_ZONE, _startingZone);
            Assert.AreEqual(EXPECTED_FINAL_ZONE, _finalZone);
        }

        private static object GetProperty(object target, string name)
        {
            PropertyInfo property = target.GetType().GetProperty(name);
            Assert.IsNotNull(property, name);
            return property.GetValue(target);
        }

        private static string ExpectedKindId(int zone)
        {
            if (zone % SUPER_INTERVAL == 0)
            {
                return SUPER_ID;
            }
            return zone % SAFE_INTERVAL == 0 ? SAFE_ID : NORMAL_ID;
        }

        #endregion

        #region Tests

        [Test]
        public void EveryFifthZoneIsSafeAndEveryThirtiethIsSuper()
        {
            for (int zone = _startingZone; zone <= _finalZone; zone++)
            {
                Assert.AreEqual(ExpectedKindId(zone), _rules.Resolve(zone).Id, "zone " + zone);
            }
        }

        [Test]
        public void ExitIsAllowedOnlyInSafeAndSuperZones()
        {
            for (int zone = _startingZone; zone <= _finalZone; zone++)
            {
                bool isNormal = ExpectedKindId(zone) == NORMAL_ID;
                Assert.AreEqual(!isNormal, _rules.Resolve(zone).IsLeaveAllowed, "zone " + zone);
            }
        }

        [Test]
        public void NormalWheelsHaveOneBombAndSafeAndSuperWheelsHaveNone()
        {
            var random = new SystemRandomSource(RANDOM_SEED);
            for (int zone = _startingZone; zone <= _finalZone; zone++)
            {
                ZoneKind kind = _rules.Resolve(zone);
                ZoneWheel wheel = _factory.CreateWheel(zone, kind, random);
                int expectedBombs = ExpectedKindId(zone) == NORMAL_ID ? 1 : 0;
                Assert.AreEqual(expectedBombs, wheel.BombCount, "zone " + zone);
                Assert.AreEqual(expectedBombs == 0, kind.IsBombFree, "zone " + zone);
            }
        }

        #endregion
    }
}
