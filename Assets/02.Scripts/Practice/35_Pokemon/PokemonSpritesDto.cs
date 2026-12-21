using System;

// PokéAPI의 sprites 안의 그림 주소. JSON 키 front_default에 맞춰 이름을 짓는다.
[Serializable]
public class PokemonSpritesDto
{
    // 정면 그림 PNG 주소. 그림이 없는 포켓몬은 null이다.
    public string front_default;
}
