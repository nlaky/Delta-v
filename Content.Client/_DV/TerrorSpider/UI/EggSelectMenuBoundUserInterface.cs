using Content.Client.UserInterface.Controls;
using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared._DV.TerrorSpider.Events;
using JetBrains.Annotations;
using Robust.Client.UserInterface;
using Robust.Shared.Prototypes;

namespace Content.Client._DV.TerrorSpider.UI;

[UsedImplicitly]
public sealed class EggSelectMenuBoundUserInterface : BoundUserInterface
{
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;

    private SimpleRadialMenu? _menu;

    public EggSelectMenuBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        IoCManager.InjectDependencies(this);
    }

    protected override void Open()
    {
        base.Open();

        if (!EntMan.TryGetComponent<TerrorSpiderGroundEggLayerComponent>(Owner, out var comp))
            return;

        _menu = this.CreateWindow<SimpleRadialMenu>();

        // TODO hide spiders ent can't lay due to population
        _menu.SetButtons(GetButtons(comp));
    }

    private List<RadialMenuOptionBase> GetButtons(TerrorSpiderGroundEggLayerComponent comp)
    {
        List<RadialMenuOptionBase> list = new();

        foreach (var spider in comp.AllowedEggTypes)
        {
            if (!_prototypeManager.Resolve(spider.Id, out var prototype))
                continue;

            list.Add(new RadialMenuActionOption<EntProtoId>(SendEggTypeSelectMessage, spider.Id)
            {
                ToolTip = prototype.Name,
                // IconSpecifier = prototype
            });
        }

        return list;
    }

    private void SendEggTypeSelectMessage(EntProtoId spiderProtoId)
    {
        SendMessage(new EggTypeSelectMessage(spiderProtoId));
    }
}
