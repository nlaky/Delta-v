using Content.Shared._DV.TerrorSpider.EntitySystems;
using Content.Shared.Actions;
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

    [DataField, AutoNetworkedField]
    public int VictimsWrapped = 0;

    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string ActionPrototype = "ActionTerrorSpiderWrap";

    [DataField]
    public List<ProtoId<EntityPrototype>> CocoonPrototypes = new() {"TerrorSpiderCocoon1"};

    [DataField]
    public EntityUid? WrapAction;
}

public sealed partial class TerrorSpiderWebWrapActionEvent : EntityTargetActionEvent;
