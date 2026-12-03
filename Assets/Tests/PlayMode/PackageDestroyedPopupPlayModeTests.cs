using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PackageDestroyedPopupPlayModeTests
{
    private GameObject owner;

    [SetUp]
    public void SetUp()
    {
        owner = new GameObject("Popup owner");
    }

    [TearDown]
    public void TearDown()
    {
        if (owner != null)
            Object.DestroyImmediate(owner);

        GameObject canvas = GameObject.Find("Destroyed Cargo HUD Canvas");
        if (canvas != null)
            Object.DestroyImmediate(canvas);
    }

    [UnityTest]
    public IEnumerator DestroyedPackage_ShowsReadableMessage()
    {
        PackageDestroyedPopup popup = owner.AddComponent<PackageDestroyedPopup>();
        popup.Show("Light Package");

        yield return null;

        Assert.IsTrue(popup.IsShowing);
        Assert.AreEqual("Light Package destroyed", popup.CurrentMessage);
        Assert.IsNotNull(GameObject.Find("Destroyed Cargo HUD Canvas"));
    }

    [UnityTest]
    public IEnumerator MultipleDestructions_AreQueuedInsteadOfOverwriting()
    {
        PackageDestroyedPopup popup = owner.AddComponent<PackageDestroyedPopup>();
        typeof(PackageDestroyedPopup)
            .GetField("displaySeconds", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(popup, 0.05f);
        typeof(PackageDestroyedPopup)
            .GetField("fadeSeconds", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(popup, 0.02f);

        popup.Show("Light Package");
        popup.Show("Medium Package");

        yield return null;
        Assert.AreEqual("Light Package destroyed", popup.CurrentMessage);

        float deadline = Time.realtimeSinceStartup + 1.5f;
        while (popup.CurrentMessage != "Medium Package destroyed" &&
               Time.realtimeSinceStartup < deadline)
            yield return null;

        Assert.AreEqual("Medium Package destroyed", popup.CurrentMessage);
    }
}
