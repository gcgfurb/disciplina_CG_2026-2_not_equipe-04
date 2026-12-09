using System.Collections.Generic;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace gcgcg
{
  internal partial class Poligono : Objeto
  {
    public Poligono(Objeto pai, ref char rotulo, List<Ponto4D> pontos) : base(pai, ref rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineStrip;
      PrimitivaTamanho = 1;
      pontosLista = pontos;
      shaderCor = new Shader("Shaders/shader.vert", "Shaders/shaderCor.frag");
      ShaderObjeto = shaderCor;
      AtribuirCor(Vector3.One);
      ObjetoAtualizar();
    }
  }
}
