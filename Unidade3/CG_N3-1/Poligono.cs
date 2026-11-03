using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Poligono : Objeto
  {
    private readonly Shader shaderCor;
    private bool fechado;

    public Poligono(Objeto pai, ref char rotulo, List<Ponto4D> pontos) : base(pai, ref rotulo)
    {
      // Durante o desenho, mantém o rastro dos segmentos sem fechar a figura.
      PrimitivaTipo = PrimitiveType.LineStrip;
      PrimitivaTamanho = 1;
      pontosLista = pontos;
      shaderCor = new Shader("Shaders/shader.vert", "Shaders/shaderCor.frag");
      ShaderObjeto = shaderCor;
      AtribuirCor(new Vector3(1.0f, 1.0f, 1.0f));
      ObjetoAtualizar();
    }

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

    public void AtribuirCor(Vector3 cor)
    {
      shaderCor.SetVector3("cor", cor);
    }
  }
}
