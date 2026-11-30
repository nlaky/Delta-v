using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.TerrorSpider.Events;

[Serializable, NetSerializable]
public sealed class EggTypeSelectMessage(EntProtoId spiderProto) : BoundUserInterfaceMessage
{
    public EntProtoId SpiderId = spiderProto;
}

[Serializable, NetSerializable]
public enum EggTypeSelectUiKey : byte
{
    Key,
}
