using Content.Server._DV.TerrorSpider.Components;
using Content.Shared._DV.TerrorSpider.Components;
using Content.Shared._DV.TerrorSpider.EntitySystems;
using Robust.Shared.Timing;

namespace Content.Server._DV.TerrorSpider.EntitySystems;

public sealed partial class TerrorSpiderGroundEggSystem : SharedTerrorSpiderGroundEggSystem
{
    [Dependency] private readonly IGameTiming _timing = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TerrorSpiderGroundEggLayerComponent, TerrorSpiderLayEggsOnGroundActionEvent>(OnLayEggsOnGroundAction);
    }

    public override void Update(float frameTime)
    {
        var curTime = _timing.CurTime;
        var eggQuery = EntityQueryEnumerator<TerrorSpiderGroundEggComponent>();

        while (eggQuery.MoveNext(out var uid, out var comp))
        {
            if (curTime < comp.HatchTime)
                continue;

            HatchEgg(uid, comp);
        }
    }

    private void OnLayEggsOnGroundAction(Entity<TerrorSpiderGroundEggLayerComponent> ent, ref TerrorSpiderLayEggsOnGroundActionEvent args)
    {
        // TODO check that you should actually be able to

        // TODO doafter

        LayEgg(ent);
    }

    private void LayEgg(Entity<TerrorSpiderGroundEggLayerComponent> layer)
    {
        if (layer.Comp.SelectedSpiderType is not { } type)
            return;

        var egg = SpawnNextToOrDrop(layer.Comp.EggPrototype, layer); // TODO probably does weird shit in lockers
        var eggComp = EnsureComp<TerrorSpiderGroundEggComponent>(egg);

        eggComp.SpiderType = type;
        eggComp.HatchTime = _timing.CurTime + layer.Comp.HatchTime;
    }

    private void HatchEgg(EntityUid uid, TerrorSpiderGroundEggComponent comp)
    {
        // TODO play sound
        SpawnNextToOrDrop(comp.SpiderType, uid);
        QueueDel(uid);
    }
}
