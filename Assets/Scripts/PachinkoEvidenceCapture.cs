using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

public class PachinkoEvidenceCapture : MonoBehaviour
{
    private IEnumerator Start()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        if (args.Contains("--demo"))
        {
            yield return new WaitForSeconds(1f);
            PachinkoLauncher demoLauncher = FindFirstObjectByType<PachinkoLauncher>();
            for (int i = 0; i < 20; i++)
            {
                if (demoLauncher != null) demoLauncher.LaunchBall();
                yield return new WaitForSeconds(0.75f);
            }
            yield return new WaitForSeconds(14f);
            Application.Quit();
            yield break;
        }

        if (!args.Contains("--capture-evidence"))
        {
            yield break;
        }

        yield return new WaitForSeconds(0.5f);
        PachinkoLauncher launcher = FindFirstObjectByType<PachinkoLauncher>();
        if (launcher != null) launcher.LaunchBall();
        yield return new WaitForSeconds(1f);

        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../.."));
        string evidence = Path.Combine(root, "Evidence", "Mission_06", "CountingPrototype_Gameplay.png");
        Directory.CreateDirectory(Path.GetDirectoryName(evidence));
        ScreenCapture.CaptureScreenshot(evidence);
        yield return new WaitForSeconds(1f);
        Application.Quit();
    }
}
