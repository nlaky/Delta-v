using Content.Shared._DV.TerrorSpider.EntitySystems;
using Content.Shared.Actions;
using Content.Shared.Damage;
using Content.Shared.FixedPoint;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype;

namespace Content.Shared._DV.TerrorSpider.Components;

/// <summary>
/// Allows an entity to wrap victims with the <see cref="TerrorSpiderWebWrappableComponent"/> in a web cocoon and consume them.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(TerrorSpiderWebWrappingSystem))]
public sealed partial class TerrorSpiderWebWrapperComponent : Component
{
    /// <summary>
    /// The amount of time taken to use the web wrap action.
    /// </summary>
    [DataField]
    public TimeSpan WrapTime = TimeSpan.FromSeconds(20);

    /// <summary>
    /// The amount of time taken to use the consume action on a cocooned victim.
    /// </summary>
    [DataField]
    public TimeSpan ConsumeTime = TimeSpan.FromSeconds(20);

    /// <summary>
    /// The action to use for the wrap action.
    /// </summary>
    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string WrapActionPrototype = "ActionTerrorSpiderWrap";

    /// <summary>
    /// The action to use for the consume action.
    /// </summary>
    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string ConsumeBodyActionPrototype = "ActionTerrorSpiderConsume";

    /// <summary>
    /// A list of entities that can be used as a cocoon.
    /// </summary>
    [DataField]
    public List<ProtoId<EntityPrototype>> CocoonPrototypes = new() {"TerrorSpiderCocoon1"};

    /// <summary>
    /// The amount of blood to take from an entity that has been wrapped and consumed
    /// </summary>
    [DataField]
    public FixedPoint2 MaxBloodDrinkUnits= 300.0f; // steals ALL of your blood

    /// <summary>
    /// The amount of blood in an entity's bloodstream must be higher than this percent for them to be consumable
    /// </summary>
    [DataField]
    public FixedPoint2 BloodLevelPercentRequired = 0.25f;

    /// <summary>
    /// Damage dealt to an entity that has been consumed.
    /// Can be null for no damage.
    /// </summary>
    [DataField]
    public DamageSpecifier? ConsumeDamageDealt;

    /// <summary>
    /// The amount of victims that this spider has consumed.
    /// TODO move this to the egg component?
    /// </summary>
    [DataField, AutoNetworkedField]
    public int VictimsConsumed = 0;

    [DataField]
    public EntityUid? WrapAction;

    [DataField]
    public EntityUid? ConsumeBodyAction;
}

public sealed partial class TerrorSpiderWebWrapActionEvent : EntityTargetActionEvent;

public sealed partial class TerrorSpiderConsumeBodyActionEvent : EntityTargetActionEvent;
