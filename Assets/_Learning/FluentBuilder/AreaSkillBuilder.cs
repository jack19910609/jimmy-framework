using UnityEngine;

public class AreaSkillBuilder
{
    private readonly GameObject prefab;

    private float Radius = 1f;
    private float Power = 1f;
    private float Duration = 1f;

    public AreaSkillBuilder(GameObject prefab)
    {
        this.prefab = prefab;
    }

    public AreaSkillBuilder WithRadius(float radius)
    {
        Radius = radius;
        return this;
    }

    public AreaSkillBuilder WithPower(float power)
    {
        Power = power;
        return this;
    }

    public AreaSkillBuilder WithDuration(float duration)
    {
        Duration = duration;
        return this;
    }

    public AreaSkill Build()
    {
        var skill = GameObject.Instantiate(prefab).GetComponent<AreaSkill>();
        skill.Initialize(Radius, Power, Duration);
        return skill;
    }
}