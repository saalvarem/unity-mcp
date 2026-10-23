using NUnit.Framework;
using MCPForUnity.Editor.Helpers;
using MCPForUnity.Editor.Constants;
using UnityEditor;

namespace MCPForUnityTests.Editor.Helpers
{
    public class AssetPathUtilityOfflineTests
    {
        private bool _originalForceRefresh;
        private bool _hadSourceOverride;
        private string _originalSourceOverride;

        [SetUp]
        public void SetUp()
        {
            _originalForceRefresh = EditorPrefs.GetBool(EditorPrefKeys.DevModeForceServerRefresh, false);
            _hadSourceOverride = EditorPrefs.HasKey(EditorPrefKeys.GitUrlOverride);
            _originalSourceOverride = EditorPrefs.GetString(EditorPrefKeys.GitUrlOverride, "");
        }

        [TearDown]
        public void TearDown()
        {
            EditorPrefs.SetBool(EditorPrefKeys.DevModeForceServerRefresh, _originalForceRefresh);
            if (_hadSourceOverride)
                EditorPrefs.SetString(EditorPrefKeys.GitUrlOverride, _originalSourceOverride);
            else
                EditorPrefs.DeleteKey(EditorPrefKeys.GitUrlOverride);
        }

        [Test]
        public void ShouldForceUvxRefresh_LocalServerPathWithDevModeOff_ReturnsFalse()
        {
            EditorPrefs.SetBool(EditorPrefKeys.DevModeForceServerRefresh, false);
            EditorPrefs.SetString(EditorPrefKeys.GitUrlOverride, System.IO.Path.GetTempPath());

            Assert.IsTrue(AssetPathUtility.IsLocalServerPath());
            Assert.IsFalse(AssetPathUtility.ShouldForceUvxRefresh());
        }

        [Test]
        public void ShouldForceUvxRefresh_WhenDevModeEnabled_ReturnsTrue()
        {
            EditorPrefs.SetBool(EditorPrefKeys.DevModeForceServerRefresh, true);
            Assert.IsTrue(AssetPathUtility.ShouldForceUvxRefresh());
        }

        [Test]
        public void ShouldUseUvxOffline_WhenForceRefreshEnabled_ReturnsFalse()
        {
            EditorPrefs.SetBool(EditorPrefKeys.DevModeForceServerRefresh, true);
            Assert.IsFalse(AssetPathUtility.ShouldUseUvxOffline());
        }

        [Test]
        public void ShouldUseUvxOffline_DoesNotThrow()
        {
            EditorPrefs.SetBool(EditorPrefKeys.DevModeForceServerRefresh, false);
            Assert.DoesNotThrow(() => AssetPathUtility.ShouldUseUvxOffline());
        }
    }
}
