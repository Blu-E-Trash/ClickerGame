using System;

// PokéAPI가 /pokemon/{입력값}으로 돌려주는 JSON 가운데 도감에 쓸 값만 담는다. 필드 이름을 JSON 키와 같게 짓는다.
[Serializable]
public class PokemonDto
{
    // 도감 번호.
    public int id;

    // 영문 이름(예: pikachu).
    public string name;

    // 키. 10cm 단위라서 10을 곱하면 cm다.
    public int height;

    // 그림 주소 묶음.
    public PokemonSpritesDto sprites;
}
