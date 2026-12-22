using UnityEngine;

namespace FallingWizard.Core
{
    public static class Layers
    {
        public const int Ground = 6;

        public const int GroundMask = 1 << Ground;

        public static ContactFilter2D MakeSolidOnlyFilter(LayerMask mask) => new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = mask,
            useTriggers = false,
        };
    }
}
