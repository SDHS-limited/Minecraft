using UnityEngine;

public class NoiseGenerator : MonoBehaviour
{
    [Header("Noise Settings")]
    public int width = 256;
    public int height = 256;
    public float scale = 20f;      // 노이즈의 줌 인/아웃

    [Header("fBM Settings")]
    public int octaves = 4;        // 겹치는 노이즈의 수
    [Range(0, 1)] 
    public float persistence = 0.5f; // 진폭 감소율
    public float lacunarity = 2f;    // 주파수 증가율

    [Header("Seed")]
    public float offsetX = 0f;
    public float offsetY = 0f;

    public Texture2D GenerateNoiseTexture()
    {
        Texture2D texture = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float amplitude = 1f;
                float frequency = 1f;
                float noiseHeight = 0f;

                // 옥타브 수만큼 노이즈를 겹쳐서 누적
                for (int i = 0; i < octaves; i++)
                {
                    float sampleX = (x / scale) * frequency + offsetX;
                    float sampleY = (y / scale) * frequency + offsetY;

                    // Mathf.PerlinNoise는 0~1 사이의 값을 반환합니다.
                    // 더 극적인 지형을 원하면 -1~1 범위로 변환하여 누적하기도 합니다.
                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY);
                    
                    noiseHeight += perlinValue * amplitude;

                    amplitude *= persistence;
                    frequency *= lacunarity;
                }

                // 누적된 값을 0~1 사이로 정규화 (필요시 추가 보정)
                // 단순히 시각화하기 위해 흑백 색상으로 변환합니다.
                pixels[y * width + x] = new Color(noiseHeight, noiseHeight, noiseHeight);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }
}