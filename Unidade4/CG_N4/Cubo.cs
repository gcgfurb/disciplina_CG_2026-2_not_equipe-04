using System.Collections.Generic;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace gcgcg
{
  internal sealed class Cubo : Objeto
  {
    private static readonly Vector3[] Cantos =
    [
      new(-1, -1,  1), new(1, -1,  1), new(1, 1,  1), new(-1, 1,  1),
      new(-1, -1, -1), new(1, -1, -1), new(1, 1, -1), new(-1, 1, -1)
    ];

    private static readonly int[] TriangulosDaFace = [0, 1, 2, 0, 2, 3];
    private static readonly Vector2[] CoordenadasUv =
    [
      new(0, 0), new(1, 0), new(1, 1), new(0, 1)
    ];

    private readonly List<(Vector2 uv, Vector3 normal)> atributos = new(36);

    public Cubo(Objeto pai, ref char rotulo) : base(pai, ref rotulo)
    {
      PrimitivaTipo = PrimitiveType.Triangles;

      // Cada face começa no canto inferior esquerdo visto pelo lado de fora.
      AdicionarFace([0, 1, 2, 3],  Vector3.UnitZ);
      AdicionarFace([5, 4, 7, 6], -Vector3.UnitZ);
      AdicionarFace([4, 0, 3, 7], -Vector3.UnitX);
      AdicionarFace([1, 5, 6, 2],  Vector3.UnitX);
      AdicionarFace([3, 2, 6, 7],  Vector3.UnitY);
      AdicionarFace([4, 5, 1, 0], -Vector3.UnitY);

      ObjetoAtualizar();
    }

    private void AdicionarFace(int[] indices, Vector3 normal)
    {
      foreach (int indice in TriangulosDaFace)
      {
        Vector3 canto = Cantos[indices[indice]];
        pontosLista.Add(new Ponto4D(canto.X, canto.Y, canto.Z));
        atributos.Add((CoordenadasUv[indice], normal));
      }
    }

    protected override void EnviarVertices()
    {
      const int componentes = 8;
      const int stride = componentes * sizeof(float);
      var dados = new float[pontosLista.Count * componentes];

      for (int i = 0; i < pontosLista.Count; i++)
      {
        Ponto4D ponto = pontosLista[i];
        var (uv, normal) = atributos[i];
        int inicio = i * componentes;
        dados[inicio] = (float)ponto.X;
        dados[inicio + 1] = (float)ponto.Y;
        dados[inicio + 2] = (float)ponto.Z;
        dados[inicio + 3] = uv.X;
        dados[inicio + 4] = uv.Y;
        dados[inicio + 5] = normal.X;
        dados[inicio + 6] = normal.Y;
        dados[inicio + 7] = normal.Z;
      }

      GL.BufferData(BufferTarget.ArrayBuffer, dados.Length * sizeof(float), dados, BufferUsageHint.StaticDraw);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
      GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));
      GL.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, false, stride, 5 * sizeof(float));
      GL.EnableVertexAttribArray(0);
      GL.EnableVertexAttribArray(1);
      GL.EnableVertexAttribArray(2);
    }
  }
}
