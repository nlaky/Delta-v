using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared.Actions;
using Content.Shared.Body.Systems;
using Content.Shared.Damage.Systems;
using Content.Shared.Destructible;
using Content.Shared.DoAfter;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using JetBrains.Annotations;
using Robust.Shared.Containers;
using Robust.Shared.Network;
using Robust.Shared.Random;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared._DV.TerrorSpider.EntitySystems;

// TODO break this into multiple files
public sealed partial class TerrorSpiderWebWrappingSystem : EntitySystem
{
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly SharedActionsSystem _actions = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly SharedContainerSystem _container = default!;
    [Dependency] private readonly INetManager _net = default!;
    [Dependency] private readonly DamageableSystem _damage = default!;
    [Dependency] private readonly SharedBloodstreamSystem _bloodstream = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TerrorSpiderCocoonComponent, DestructionEventArgs>(OnCocoonDestruction);

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, ComponentShutdown>(OnComponentShutdown);

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderWebWrapActionEvent>(OnWrapAction);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderWebWrapDoAfterEvent>(OnWebWrapDoAfter);

        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderConsumeBodyActionEvent>(OnConsumeBodyAction);
        SubscribeLocalEvent<TerrorSpiderWebWrapperComponent, TerrorSpiderConsumeBodyDoAfterEvent>(OnConsumeDoAfter);
    }

    [PublicAPI]
    public bool IsWrapped(EntityUid ent)
    {
        // TODO check that this actually works
        return HasComp<TerrorSpiderCocoonComponent>(ent)
               || HasComp<TerrorSpiderCocoonComponent>(Transform(ent).ParentUid);
    }

    [PublicAPI]
    public EntityUid? GetCocoonVictim(Entity<TerrorSpiderCocoonComponent?> ent)
    {
        if (!Resolve(ent, ref ent.Comp, false))
            return null;

        if (!_container.TryGetContainer(ent, ent.Comp.VictimContainerName, out var victimContainer))
            return null;

        victimContainer.ContainedEntities.TryFirstOrNull(out var victim);
        return victim;
    }

    private void OnCocoonDestruction(Entity<TerrorSpiderCocoonComponent> ent, ref DestructionEventArgs args)
    {
        if (!_container.TryGetContainer(ent, ent.Comp.VictimContainerName, out var victimContainer))
            return;

        foreach (var contained in victimContainer.ContainedEntities.ToArray())
        {
            _container.Remove(contained, victimContainer);
        }
    }

    private void OnComponentInit(Entity<TerrorSpiderWebWrapperComponent> ent, ref ComponentInit args)
    {
        ent.Comp.WrapAction = _actions.AddAction(ent, ent.Comp.WrapActionPrototype);
        ent.Comp.ConsumeBodyAction = _actions.AddAction(ent, ent.Comp.ConsumeBodyActionPrototype);
    }

    private void OnComponentShutdown(Entity<TerrorSpiderWebWrapperComponent> ent, ref ComponentShutdown args)
    {
        _actions.RemoveAction(ent.Owner, ent.Comp.WrapAction);
        _actions.RemoveAction(ent.Owner, ent.Comp.ConsumeBodyAction);
    }

    private void OnWrapAction(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderWebWrapActionEvent args)
    {
        if (!CanWrapTarget(ent, args.Target))
            return;

        args.Handled = true;

        var success = _doAfter.TryStartDoAfter(
            new DoAfterArgs(EntityManager, ent, ent.Comp.WrapTime, new TerrorSpiderWebWrapDoAfterEvent(), ent, args.Target)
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
    }

    private void OnWebWrapDoAfter(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderWebWrapDoAfterEvent args)
    {
        if (args.Cancelled)
            return;

        // check if someone else has wrapped them
        if (args.Target is not { } target
            || !TryComp(target, out TerrorSpiderWebWrappableComponent? wrappable)
            || !CanWrapTarget(ent, target, wrappable))
            return;

        _popup.PopupPredicted(
            Loc.GetString("terror-spider-web-finish-wrap-target-user", ("target", target)),
            Loc.GetString("terror-spider-web-finish-wrap-target-others", ("spider", ent), ("target", target)),
            target,
            ent,
            PopupType.LargeCaution);

        var ev = new TerrorSpiderWebbedEvent(GetNetEntity(ent));
        RaiseLocalEvent(target, ev);

        // don't predict spawning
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

    private void OnConsumeBodyAction(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderConsumeBodyActionEvent args)
    {
        if (!IsWrapped(args.Target))
            return;

        args.Handled = true;

        if (!CheckVictimConsumeCondition(ent, args.Target, out var victim))
            return;

        var success = _doAfter.TryStartDoAfter(
            new DoAfterArgs(EntityManager, ent, ent.Comp.ConsumeTime, new TerrorSpiderConsumeBodyDoAfterEvent(), ent, args.Target)
            {
                BreakOnDamage = true,
                BreakOnMove = true,
                BreakOnWeightlessMove = true,
                BlockDuplicate = true,
                DuplicateCondition = DuplicateConditions.SameEvent,
            });

        if (!success)
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-already-consuming-target"), args.Target, ent);
            return;
        }

        _popup.PopupPredicted(
            Loc.GetString("terror-spider-web-begin-consume-target-user", ("target", victim)),
            Loc.GetString("terror-spider-web-begin-consume-target-others", ("spider", ent), ("target", args.Target)),
            args.Target,
            ent,
            PopupType.LargeCaution);
    }

    private void OnConsumeDoAfter(Entity<TerrorSpiderWebWrapperComponent> ent, ref TerrorSpiderConsumeBodyDoAfterEvent args)
    {
        if (args.Cancelled || args.Target is not { } cocoon)
            return;

        if (!CheckVictimConsumeCondition(ent, cocoon, out var victim))
            return;

        _popup.PopupPredicted(
            Loc.GetString("terror-spider-web-finish-consume-target-user", ("target", victim)),
            Loc.GetString("terror-spider-web-finish-consume-target-others", ("spider", ent), ("target", cocoon)),
            cocoon,
            ent,
            PopupType.LargeCaution);

        // steal their blood and deal damage
        _bloodstream.TryModifyBloodLevel(victim.Value, -ent.Comp.MaxBloodDrinkUnits);
        if (ent.Comp.ConsumeDamageDealt is { } damage)
            _damage.TryChangeDamage(victim.Value, damage);

        ent.Comp.VictimsConsumed++;

        Dirty(ent);
    }

    private bool CheckVictimConsumeCondition(Entity<TerrorSpiderWebWrapperComponent> spider, EntityUid cocoon, [NotNullWhen(true)] out EntityUid? victim)
    {
        victim = GetCocoonVictim(cocoon);
        if (victim is null)
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-cocoon-empty", ("cocoon", cocoon)), cocoon, spider);
            return false;
        }

        if (_bloodstream.GetBloodLevel(victim.Value) < spider.Comp.BloodLevelPercentRequired)
        {
            _popup.PopupClient(Loc.GetString("terror-spider-web-already-consumed-target", ("target", victim)), cocoon, spider);
            return false;
        }

        return true;
    }
}

[Serializable, NetSerializable]
public sealed partial class TerrorSpiderWebWrapDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class TerrorSpiderConsumeBodyDoAfterEvent : SimpleDoAfterEvent;

// TODO move this to somewhere where events can be
[Serializable, NetSerializable]
public sealed class TerrorSpiderWebbedEvent(NetEntity webber) : EntityEventArgs
{
    public NetEntity Webber = webber;
}
