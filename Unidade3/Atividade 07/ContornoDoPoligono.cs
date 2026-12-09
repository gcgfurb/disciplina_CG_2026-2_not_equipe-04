using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal partial class Poligono
  {
    private bool fechado;

    public void Fechar()
    {
      fechado = true;
      PrimitivaTipo = PrimitiveType.LineLoop;
    }

    public void AlternarAbertoFechado()
    {
      fechado = !fechado;
      PrimitivaTipo = fechado ? PrimitiveType.LineLoop : PrimitiveType.LineStrip;
    }
  }

  public partial class Mundo
  {
    private void AlternarPoligonoAbertoFechado()
    {
      if (objetoSelecionado is Poligono poligono)
        poligono.AlternarAbertoFechado();
    }
  }
}
