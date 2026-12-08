#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec2 aTexCoord;
layout(location = 2) in vec3 aNormal;

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;

out vec2 texCoord;
out vec3 posicaoMundo;
out vec3 normalMundo;

void main()
{
    // O projeto utiliza vetores-linha: posição * model * view * projection.
    vec4 posicao = vec4(aPosition, 1.0) * model;
    posicaoMundo = posicao.xyz;

    // Corrige a normal quando o objeto sofre escala ou outras transformações.
    normalMundo = normalize(aNormal * mat3(transpose(inverse(model))));

    texCoord = aTexCoord;
    gl_Position = posicao * view * projection;
}
