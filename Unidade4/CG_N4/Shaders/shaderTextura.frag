#version 330 core

in vec2 texCoord;
in vec3 posicaoMundo;
in vec3 normalMundo;

uniform sampler2D texturaEquipe;
uniform sampler2D mapaEspecular;
uniform int modoIluminacao;

uniform vec3 posicaoCamera;
uniform vec3 direcaoLuz;
uniform vec3 posicaoLuz;
uniform vec3 corLuz;

uniform vec3 direcaoSpot;
uniform float corteInterno;
uniform float corteExterno;

out vec4 fragColor;

const float brilhoEspecular = 32.0;

// Componente difusa + especular de uma fonte de luz.
vec3 calcularLuzDireta(
    vec3 normal,
    vec3 direcaoParaLuz,
    vec3 cor,
    vec3 corBase,
    vec3 especular,
    float atenuacao)
{
    vec3 luzDir = normalize(direcaoParaLuz);
    vec3 visaoDir = normalize(posicaoCamera - posicaoMundo);

    float difuso = max(dot(normal, luzDir), 0.0);

    vec3 refletida = reflect(-luzDir, normal);
    float especularIntensidade =
        pow(max(dot(visaoDir, refletida), 0.0), brilhoEspecular);

    vec3 parcelaDifusa = difuso * corBase;
    vec3 parcelaEspecular = especularIntensidade * especular;

    return (parcelaDifusa + parcelaEspecular) * cor * atenuacao;
}

void main()
{
    vec4 amostraTextura = texture(texturaEquipe, texCoord);
    vec3 corBase = amostraTextura.rgb;

    // Tecla 0: textura sem cálculo de iluminação.
    if (modoIluminacao == 0)
    {
        fragColor = amostraTextura;
        return;
    }

    vec3 normal = normalize(normalMundo);
    vec3 especularPadrao = vec3(0.35);
    vec3 resultado = vec3(0.0);

    // Tecla 1: Basic Lighting (luz pontual com Phong).
    if (modoIluminacao == 1)
    {
        vec3 deslocamento = posicaoLuz - posicaoMundo;
        vec3 ambiente = 0.12 * corBase;
        resultado = ambiente + calcularLuzDireta(
            normal, deslocamento, corLuz, corBase,
            especularPadrao, 1.0);
    }

    // Tecla 2: Lighting Maps (mapa difuso + mapa especular).
    else if (modoIluminacao == 2)
    {
        vec3 mapaSpecular = texture(mapaEspecular, texCoord).rrr;
        vec3 ambiente = 0.10 * corBase;

        resultado = ambiente + calcularLuzDireta(
            normal, -direcaoLuz, corLuz, corBase,
            mapaSpecular, 1.0);
    }

    // Tecla 3: Directional Light (luz direcional).
    else if (modoIluminacao == 3)
    {
        vec3 ambiente = 0.12 * corBase;

        resultado = ambiente + calcularLuzDireta(
            normal, -direcaoLuz, corLuz, corBase,
            especularPadrao, 1.0);
    }

    // Tecla 4: Point Light (luz pontual com atenuação).
    else if (modoIluminacao == 4)
    {
        vec3 deslocamento = posicaoLuz - posicaoMundo;
        float distancia = length(deslocamento);
        float atenuacao = 1.0 / (1.0 + 0.09 * distancia +
                                      0.032 * distancia * distancia);

        vec3 ambiente = 0.08 * corBase;
        resultado = ambiente + calcularLuzDireta(
            normal, deslocamento, corLuz, corBase,
            especularPadrao, atenuacao);
    }

    // Tecla 5: Spotlight (holofote posicionado na câmera).
    else if (modoIluminacao == 5)
    {
        vec3 deslocamento = posicaoCamera - posicaoMundo;
        float distancia = length(deslocamento);
        vec3 direcaoFragmento = normalize(-deslocamento);
        float theta = dot(direcaoFragmento, normalize(direcaoSpot));

        float intensidade = clamp(
            (theta - corteExterno) / (corteInterno - corteExterno),
            0.0, 1.0);

        float atenuacao = 1.0 / (1.0 + 0.09 * distancia +
                                      0.032 * distancia * distancia);

        vec3 ambiente = 0.08 * corBase;
        resultado = ambiente + calcularLuzDireta(
            normal, deslocamento, corLuz, corBase,
            especularPadrao, atenuacao * intensidade);
    }

    // Tecla 6: Multiple Lights (uma direcional e quatro pontuais).
    else if (modoIluminacao == 6)
    {
        resultado = 0.10 * corBase;

        // Luz direcional.
        resultado += calcularLuzDireta(
            normal, -direcaoLuz, vec3(0.65, 0.65, 0.70),
            corBase, especularPadrao, 1.0);

        // Quatro luzes pontuais distribuídas ao redor dos cubos.
        vec3 luzes[4] = vec3[](
            vec3( 2.0,  1.0,  2.0),
            vec3(-2.0,  1.0, -2.0),
            vec3( 2.0, -1.0, -2.0),
            vec3(-2.0, -1.0,  2.0)
        );

        vec3 cores[4] = vec3[](
            vec3(1.0, 0.35, 0.30),
            vec3(0.30, 1.0, 0.35),
            vec3(0.35, 0.45, 1.0),
            vec3(1.0, 0.85, 0.35)
        );

        for (int i = 0; i < 4; i++)
        {
            vec3 deslocamento = luzes[i] - posicaoMundo;
            float distancia = length(deslocamento);
            float atenuacao = 1.0 / (1.0 + 0.09 * distancia +
                                          0.032 * distancia * distancia);

            resultado += calcularLuzDireta(
                normal, deslocamento, cores[i], corBase,
                especularPadrao, atenuacao);
        }
    }

    fragColor = vec4(clamp(resultado, 0.0, 1.0), amostraTextura.a);
}
