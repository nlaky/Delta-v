using System.Linq;
using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared.Actions;
using Content.Shared.Destructible;
using Content.Shared.DoAfter;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Robust.Shared.Containers;
using Robust.Shared.Network;
using Robust.Shared.Random;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.TerrorSpider.EntitySystems;

public sealed partial class TerrorSpiderWebSystem : EntitySystem
{
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly SharedActionsSystem _actions = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly SharedContainerSystem _container = default!;
    [Dependency] private readonly INetManager _net = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, ComponentShutdown>(OnComponentShutdown);

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderWebWrapActionEvent>(OnWrapAction);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderWebDoAfterEvent>(OnWebWrapDoAfter);

        SubscribeLocalEvent<TerrorSpiderCocoonComponent, DestructionEventArgs>(OnCocoonDestruction);
    }

    private void OnCocoonDestruction(Entity<TerrorSpiderCocoonComponent> ent, ref DestructionEventArgs args)
    {
        var victimContainer = _container.GetContainer(ent, ent.Comp.VictimContainerName);

        foreach (var contained in victimContainer.ContainedEntities.ToArray())
        {
            _container.Remove(contained, victimContainer);
        }
    }

    private void OnComponentInit(Entity<TerrorSpiderWebWrapperComponent> ent, ref ComponentInit args)
    {
        ent.Comp.WrapAction = _actions.AddAction(ent, ent.Comp.ActionPrototype);
    }

    private void OnComponentShutdown(Entity<TerrorSpiderWebWrapperComponent> ent, ref ComponentShutdown args)
    {
        _actions.RemoveAction(ent.Owner, ent.Comp.WrapAction);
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
            DuplicateCondition = DuplicateConditions.SameEvent,
        });

        if (!success)
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-already-wrapping-target"), args.Target, ent);
            return;
        }

        _popup.PopupPredicted(
            Loc.GetString("terror-spider-web-begin-wrap-target-user", ("target", args.Target)),
            Loc.GetString("terror-spider-web-begin-wrap-target-others", ("spider", ent), ("target", args.Target)),
            args.Target,
            ent,
            PopupType.LargeCaution);

        args.Handled = true;
    }

    private void OnWebWrapDoAfter(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderWebDoAfterEvent args)
    {
        if (args.Cancelled)
            return;

        // check if someone else has wrapped them
        if (args.Target is not { } target
            || !TryComp(target, out TerrorSpiderWebWrappableComponent? wrappable)
            || !CanWrapTarget(ent, target, wrappable))
            return;

        ent.Comp.VictimsWrapped++; // TODO move this to when you drink their organs

        _popup.PopupPredicted(
            Loc.GetString("terror-spider-web-finish-wrap-target-user", ("target", target)),
            Loc.GetString("terror-spider-web-finish-wrap-target-others", ("spider", ent), ("target", target)),
            target,
            ent,
            PopupType.LargeCaution);

        var ev = new TerrorSpiderWebbedEvent(GetNetEntity(ent));
        RaiseLocalEvent(target, ev);

        // spawning prediction is jank
        if (_net.IsClient)
            return;

        var targetTransform = Transform(target);
        var cocoon = SpawnAtPosition(_random.Pick(ent.Comp.CocoonPrototypes), targetTransform.Coordinates);
        _transform.SetLocalRotation(cocoon, targetTransform.LocalRotation);

        var cocconComp = EnsureComp<TerrorSpiderCocoonComponent>(cocoon);

        var victimContainer = _container.EnsureContainer<Container>(cocoon, cocconComp.VictimContainerName);
        _container.Insert(target, victimContainer);

        Dirty(ent);
    }

    private bool CanWrapTarget(Entity<TerrorSpiderWebWrapperComponent> wrapper, EntityUid target, TerrorSpiderWebWrappableComponent? wrappable = null)
    {
        if (!Resolve(target, ref wrappable, false)
            || IsWrapped(target))
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-cannot-wrap-target", ("target", target)), target, wrapper);
            return false;
        }

        if (_mobState.IsAlive(target)) // Can wrap crit too
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-must-be-dead", ("target", target)), target, wrapper);
            return false;
        }

        return true;
    }

    private bool IsWrapped(EntityUid ent)
    {
        // TODO check that this actually works
        return HasComp<TerrorSpiderCocoonComponent>(Transform(ent).ParentUid);
    }
}

[Serializable, NetSerializable]
public sealed partial class TerrorSpiderWebDoAfterEvent : SimpleDoAfterEvent;

// TODO move this to somewhere where events can be
[Serializable, NetSerializable]
public sealed class TerrorSpiderWebbedEvent(NetEntity webber) : EntityEventArgs
{
    public NetEntity Webber = webber;
}
