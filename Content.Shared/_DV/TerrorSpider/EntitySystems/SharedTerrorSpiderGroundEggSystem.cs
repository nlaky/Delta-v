using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared._DV.TerrorSpider.Events;
using Content.Shared.Actions;
using Content.Shared.DoAfter;
using Content.Shared.Popups;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.TerrorSpider.EntitySystems;

public abstract partial class SharedTerrorSpiderGroundEggSystem : EntitySystem
{
    [Dependency] protected SharedDoAfterSystem DoAfter = default!;
    [Dependency] protected SharedPopupSystem Popup = default!;
    [Dependency] private SharedUserInterfaceSystem _ui = default!;
    [Dependency] private SharedActionsSystem _actions = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TerrorSpiderGroundEggLayerComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<TerrorSpiderGroundEggLayerComponent, ComponentShutdown>(OnComponentShutdown);

        SubscribeLocalEvent<TerrorSpiderGroundEggLayerComponent, TerrorSpiderSelectEggTypeActionEvent>(OnSelectEggTypeAction);
        SubscribeLocalEvent<TerrorSpiderGroundEggLayerComponent, EggTypeSelectMessage>(OnSelectMessage);
    }

    private void OnComponentInit(Entity<TerrorSpiderGroundEggLayerComponent> ent, ref ComponentInit args)
    {
        ent.Comp.LayEggsAction = _actions.AddAction(ent, ent.Comp.LayEggsActionPrototype);
        ent.Comp.SelectEggTypeAction = _actions.AddAction(ent, ent.Comp.SelectEggTypeActionPrototype);
    }

    private void OnComponentShutdown(Entity<TerrorSpiderGroundEggLayerComponent> ent, ref ComponentShutdown args)
    {
        _actions.RemoveAction(ent.Owner, ent.Comp.LayEggsAction);
        _actions.RemoveAction(ent.Owner, ent.Comp.SelectEggTypeAction);
    }

    private void OnSelectEggTypeAction(Entity<TerrorSpiderGroundEggLayerComponent> ent, ref TerrorSpiderSelectEggTypeActionEvent args)
    {
        // TODO move to server to check populations
        args.Handled = _ui.TryOpenUi(ent.Owner, EggTypeSelectUiKey.Key, ent);
    }

    private void OnSelectMessage(Entity<TerrorSpiderGroundEggLayerComponent> ent, ref EggTypeSelectMessage args)
    {
        ent.Comp.SelectedSpiderType = args.SpiderId;
        Dirty(ent);
    }
}

[Serializable, NetSerializable]
public sealed partial class TerrorSpiderEggDoAfterEvent : SimpleDoAfterEvent;
