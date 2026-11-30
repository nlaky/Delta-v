using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared._DV.TerrorSpider.Events;
using Content.Shared.Actions;
using Content.Shared.DoAfter;
using Content.Shared.Popups;
using Robust.Shared.Network;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.TerrorSpider.EntitySystems;

public sealed partial class TerrorSpiderEggSystem : EntitySystem
{
    [Dependency] private readonly TerrorSpiderWebSystem _web = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly SharedUserInterfaceSystem _ui = default!;
    [Dependency] private readonly SharedActionsSystem _actions = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly INetManager _net = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TerrorSpiderEggLayerComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<TerrorSpiderEggLayerComponent, ComponentShutdown>(OnComponentShutdown);

        SubscribeLocalEvent<TerrorSpiderEggLayerComponent, TerrorSpiderLayEggsActionEvent>(OnLayEggsAction);
        SubscribeLocalEvent<TerrorSpiderEggLayerComponent, EggTypeSelectMessage>(OnSelectMessage);
    }

    private void OnComponentInit(Entity<TerrorSpiderEggLayerComponent> ent, ref ComponentInit args)
    {
        ent.Comp.LayEggsAction = _actions.AddAction(ent, ent.Comp.LayEggsActionPrototype);
    }

    private void OnComponentShutdown(Entity<TerrorSpiderEggLayerComponent> ent, ref ComponentShutdown args)
    {
        _actions.RemoveAction(ent.Owner, ent.Comp.LayEggsAction);
    }

    private void OnLayEggsAction(Entity<TerrorSpiderEggLayerComponent> ent, ref TerrorSpiderLayEggsActionEvent args)
    {
        if (_web.GetCocoonVictim(args.Target) is null)
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-cocoon-empty", ("cocoon", args.Target)), args.Target, ent);
            return;
        }

        // TODO check if already eggs

        args.Handled = _ui.TryOpenUi(ent.Owner, EggTypeSelectUiKey.Key, ent);
    }

    private void OnSelectMessage(Entity<TerrorSpiderEggLayerComponent> ent, ref EggTypeSelectMessage args)
    {
        // TODO lazy
        if (_net.IsClient)
            return;

        SpawnNextToOrDrop(args.SpiderId, ent);
    }
}

[Serializable, NetSerializable]
public sealed partial class TerrorSpiderEggDoAfterEvent : SimpleDoAfterEvent;
