using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared.Actions;
using Content.Shared.DoAfter;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Content.Shared.SurveillanceCamera;
using Content.Shared.SurveillanceCamera.Components;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.TerrorSpider.EntitySystems;

public sealed partial class TerrorSpiderWebSystem : EntitySystem
{
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly SharedActionsSystem _actions = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, ComponentRemove>(OnComponentRemove);

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderWebWrapActionEvent>(OnWrapAction);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderWebDoAfterEvent>(OnWebWrapDoAfter);
    }

    private void OnComponentInit(Entity<TerrorSpiderWebWrapperComponent> ent, ref ComponentInit args)
    {
        _actions.AddAction(ent, ent.Comp.ActionProto);
    }

    private void OnComponentRemove(Entity<TerrorSpiderWebWrapperComponent> ent, ref ComponentRemove args)
    {
        // TODO
    }

    private void OnWrapAction(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderWebWrapActionEvent args)
    {
        if (!CanWrapTarget(ent, args.Target))
            return;

        var success = _doAfter.TryStartDoAfter(
            new DoAfterArgs(EntityManager, ent, ent.Comp.WrapTime, new TerrorSpiderWebDoAfterEvent(), ent, args.Target)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            BreakOnWeightlessMove = true,
            BlockDuplicate = true,
        });

        if (!success)
        {
            _popup.PopupClient("terror-spider-web-already-wrapping-target", args.Target, ent);
            return;
        }

        _popup.PopupPredicted("terror-spider-web-begin-wrap-target", args.Target, ent, PopupType.LargeCaution);
        args.Handled = true;
    }

    private void OnWebWrapDoAfter(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderWebDoAfterEvent args)
    {
        // check if someone else has wrapped them
        if (args.Target is not { } target
            || !TryComp(target, out TerrorSpiderWebWrappableComponent? wrappable)
            || !CanWrapTarget(ent, target, wrappable))
            return;

        wrappable.Wrapped = true;
        ent.Comp.VictimsWrapped++; // TODO move this to when you drink their organs

        _popup.PopupPredicted("terror-spider-web-finish-wrap-target", target, ent, PopupType.LargeCaution);

        // TODO wrap visuals
        var ev = new TerrorSpiderWebbedEvent(GetNetEntity(ent));
        RaiseLocalEvent(target, ev);

        Dirty(ent);
    }

    private bool CanWrapTarget(Entity<TerrorSpiderWebWrapperComponent> wrapper, EntityUid target, TerrorSpiderWebWrappableComponent? wrappable = null)
    {
        if (!Resolve(target, ref wrappable, false)
            || wrappable.Wrapped)
        {
            _popup.PopupClient("terror-spider-web-cannot-wrap-target", target, wrapper);
            return false;
        }

        if (_mobState.IsAlive(target)) // Can wrap crit too
        {
            _popup.PopupClient("terror-spider-web-must-be-dead", target, wrapper);
            return false;
        }

        return true;
    }
}

[Serializable, NetSerializable]
public sealed partial class TerrorSpiderWebDoAfterEvent : DoAfterEvent
{
    public override DoAfterEvent Clone()
    {
        return this;
    }
}

// TODO move this to somewhere where events can be
[Serializable, NetSerializable]
public sealed class TerrorSpiderWebbedEvent(NetEntity webber) : EntityEventArgs
{
    public NetEntity Webber = webber;
}
