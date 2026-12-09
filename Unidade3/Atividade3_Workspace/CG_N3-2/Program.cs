using System;
using System.IO;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace gcgcg
{
  public static class Program
  {
    private static void Main()
    {
      Directory.SetCurrentDirectory(AppContext.BaseDirectory);

      var configuracaoJanela = new NativeWindowSettings()
      {
        ClientSize = new Vector2i(800, 800),
        Title = "CG_N3",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Core,
        Flags = ContextFlags.ForwardCompatible,
      };

      using var window = new Mundo(GameWindowSettings.Default, configuracaoJanela);
      window.Run();
    }
  }
}
