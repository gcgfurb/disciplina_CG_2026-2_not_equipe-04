using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace gcgcg
{
  public static class Program
  {
    private static void Main()
    {
      var configuracaoJanela = new NativeWindowSettings()
      {
        ClientSize = new Vector2i(800, 800),
        Title = "CG_N3",
        Flags = ContextFlags.ForwardCompatible,
      };

      using var window = new Mundo(GameWindowSettings.Default, configuracaoJanela);
      window.Run();
    }
  }
}
