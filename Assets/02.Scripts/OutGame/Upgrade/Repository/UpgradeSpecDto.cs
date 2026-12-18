using System;

// 서버가 /tables/upgrade_specs로 보낸 업그레이드 기획 값 한 줄. 필드 이름을 JSON 키(테이블 열 이름)와 같게 짓는다.
[Serializable]
public class UpgradeSpecDto
{
    public string type;
    public string display_name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;
}
