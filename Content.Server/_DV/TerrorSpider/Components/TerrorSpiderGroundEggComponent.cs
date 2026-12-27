using Content.Shared._DV.TerrorSpider.EntitySystems;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._DV.TerrorSpider.Components;

[RegisterComponent, AutoGenerateComponentPause]
[Access(typeof(SharedTerrorSpiderGroundEggSystem))]
public sealed partial class TerrorSpiderGroundEggComponent : Component
{
    /// <summary>
    /// What type of spider the egg will hatch into
    /// </summary>
    [DataField]
    public EntProtoId SpiderType;

    /// <summary>
    /// When the egg will hatch
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer))]
    [AutoPausedField]
    public TimeSpan HatchTime;

    /// <summary>
    /// The hatchling that will be used
    /// </summary>
    [DataField]
    public EntProtoId HatchlingProto;
}
