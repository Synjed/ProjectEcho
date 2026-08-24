#ifndef WAVE_REVEAL_INCLUDED
#define WAVE_REVEAL_INCLUDED

#define MAX_WAVES 32

int _WaveCount;

float4 _WavePositions[MAX_WAVES];

float _WaveRadii[MAX_WAVES];

void WaveReveal_float(
    float3 WorldPos,
    float RevealWidth,
    out float Visibility
)
{
    Visibility = 0;

    for (int i = 0; i < _WaveCount; i++)
    {
        float distanceToWave =
            distance(
                WorldPos,
                _WavePositions[i].xyz
            );

        float reveal =
            smoothstep(
                RevealWidth,
                0,
                abs(
                    distanceToWave
                    -
                    _WaveRadii[i]
                )
            );

        Visibility =
            max(
                Visibility,
                reveal
            );
    }
}

#endif