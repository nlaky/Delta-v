using Content.Shared._DV.TerrorSpider.EntitySystems;
using Content.Shared.Actions;
using Content.Shared.Damage;
using Content.Shared.FixedPoint;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype;

namespace Content.Shared._DV.TerrorSpider.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(TerrorSpiderWebSystem))]
public sealed partial class TerrorSpiderWebWrapperComponent : Component
{
    [DataField]
    public TimeSpan WrapTime = TimeSpan.FromSeconds(20);

    [DataField]
    public TimeSpan ConsumeTime = TimeSpan.FromSeconds(20);

    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string WrapActionPrototype = "ActionTerrorSpiderWrap";

    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string ConsumeBodyActionPrototype = "ActionTerrorSpiderConsume";

    [DataField]
    public List<ProtoId<EntityPrototype>> CocoonPrototypes = new() {"TerrorSpiderCocoon1"};

    [DataField]
    public FixedPoint2 MaxBloodDrinkUnits= 300.0f; // steals ALL of your blood

    [DataField]
    public FixedPoint2 BloodLevelPercentRequired = 0.25f;

    [DataField]
    public DamageSpecifier? ConsumeDamageDealt;

    [DataField, AutoNetworkedField]
    public int VictimsConsumed = 0;

    [DataField]
    public EntityUid? WrapAction;

    [DataField]
    public EntityUid? ConsumeBodyAction;
}

public sealed partial class TerrorSpiderWebWrapActionEvent : EntityTargetActionEvent;

public sealed partial class TerrorSpiderConsumeBodyActionEvent : EntityTargetActionEvent;
