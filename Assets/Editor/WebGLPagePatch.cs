using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;

// After every WebGL build, patches the page Unity generates:
// - A failed mouse-capture request (pointer lock) no longer stops the game with an error alert.
//   Browsers refuse pointer lock in some cases (a hidden tab, an iframe that doesn't allow it,
//   or a request outside a click), and the game still plays fine without it.
// - The page background matches the game's night-sky colour instead of white.
public static class WebGLPagePatch
{
    const string Marker = "<!-- LanternIsle page patch -->";

    [PostProcessBuild]
    public static void OnPostprocessBuild(BuildTarget target, string path)
    {
        if (target == BuildTarget.WebGL) Patch(path);
    }

    public static string Patch(string buildDir)
    {
        string file = Path.Combine(buildDir, "index.html");
        string html = File.ReadAllText(file);
        if (html.Contains(Marker)) return "already patched";

        const string guard = Marker + @"
    <style>
      body { background: #0f0d1a; }
      #unity-build-title { color: #ffc85a; }
    </style>
    <script>
      // Never let a refused pointer lock crash the game.
      (function () {
        var request = Element.prototype.requestPointerLock;
        if (!request) return;
        Element.prototype.requestPointerLock = function () {
          try {
            var result = request.apply(this, arguments);
            if (result && typeof result.catch === 'function') result.catch(function () {});
            return result;
          } catch (e) {
            console.warn('Pointer lock unavailable: ' + e.message);
          }
        };
      })();
    </script>
";
        html = html.Replace("  </head>", guard + "  </head>");
        html = html.Replace("        showBanner: unityShowBanner,",
            "        showBanner: unityShowBanner,\n" +
            "        errorHandler: function (err) { return String(err).toLowerCase().indexOf('pointer lock') >= 0; },");
        File.WriteAllText(file, html);
        return "patched " + file;
    }
}

