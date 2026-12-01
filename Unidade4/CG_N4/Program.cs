using System;
using System.IO;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace gcgcg
{
  internal static class Program
  {
    private static void Main()
    {
      Directory.SetCurrentDirectory(AppContext.BaseDirectory);

      var janela = new NativeWindowSettings
      {
        ClientSize = new Vector2i(900, 700),
        Title = "Computação Gráfica - Unidade 4",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Core,
        Flags = ContextFlags.ForwardCompatible
      };

      using var mundo = new Mundo(GameWindowSettings.Default, janela);
      mundo.Run();
    }
  }
}
