# Atividade 3 · Editor Vetorial 2D

A pasta da entrega contém o projeto integrado `CG_N3.csproj`, o workspace, a solução e o [roteiro das 14 questões](explicacao-atividades-1-4-e-11-14.html). As etapas anteriores ficam em subpastas.

## Executar no Mac

Com o [SDK .NET 10 para macOS](https://dotnet.microsoft.com/download/dotnet/10.0) instalado, abra `Executar-macOS.command` pelo Finder. Se preferir usar o Terminal, execute `sh ./Executar-macOS.command` na pasta do workspace. Escolha o SDK Arm64 para Apple Silicon ou x64 para Mac com Intel.

No VS Code, abra `Atividade3.code-workspace`, instale a extensão C# sugerida e use **Executar e Depurar → Executar Atividade 3**. O workspace compila e abre a versão integrada.

## Executar no Windows

Com o SDK .NET 10 instalado, abra `Executar-Windows.cmd`. O VS Code também pode abrir o editor pela opção **Executar Atividade 3**.

## Usar o editor

Dê três ou mais cliques direitos para criar os vértices. Pressione **Enter** para fechar o contorno.
O editor usa OpenGL 3.3. **Esc** fecha a janela.

| Controle | Ação |
| --- | --- |
| Clique direito e Enter | Adiciona vértices e fecha o polígono |
| Clique esquerdo | Seleciona um polígono ou limpa a seleção numa área vazia |
| V com o mouse perto de um vértice | Move o vértice mais próximo |
| E com o mouse perto de um vértice | Remove o vértice mais próximo se houver mais de dois |
| D | Remove o polígono selecionado |
| P | Alterna entre contorno aberto e fechado |
| R, G, B | Define a cor do polígono |
| Setas, Home/End, 3/4 | Translada, redimensiona e gira o polígono |

Para criar um filho no grafo de cena, selecione o pai, desenhe com o botão direito e finalize com **Enter**. O filho acompanha as próximas transformações do pai.

## Abrir o código-fonte

Abra `Atividade3.sln` no Visual Studio ou `Atividade3.code-workspace` no VS Code. A solução aponta para a versão integrada, com todas as questões. A partir do código-fonte, use o SDK .NET 10 e execute este comando na pasta do workspace.

```sh
dotnet run --project CG_N3.csproj
```

A primeira compilação pode precisar de acesso ao NuGet. As etapas anteriores também podem ser compiladas pelos seus respectivos projetos.

- [CG_N3 · questões 1 a 4](CG_N3/README.md)
- [CG_N3-1 · questões 5 a 8](CG_N3-1/README.md)
- [Controles da versão integrada](Controles.md)

Esta cópia inclui o shader da BBox e converte o pivô da caixa para coordenadas locais ao aplicar escala ou rotação.
