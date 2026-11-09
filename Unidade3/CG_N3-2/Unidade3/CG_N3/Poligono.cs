using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Poligono : Objeto
  {
    public Poligono(Objeto pai, ref char rotulo, List<Ponto4D> pontos) : base(pai, ref rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineLoop;
      PrimitivaTamanho = 1;
      pontosLista = pontos;
      ObjetoAtualizar();
    }
  }
}
