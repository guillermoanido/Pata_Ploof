using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FallingWizard.EditorTools
{
    [CustomEditor(typeof(RoofBrush))]
    public class RoofBrushEditor : GridBrushEditor
    {
        Tile clearedCell;
        Tilemap previewedTilemap;

        RoofBrush TargetBrush => (RoofBrush)target;

        protected override void OnEnable()
        {
            base.OnEnable();
            clearedCell = CreateInstance<Tile>();
            clearedCell.hideFlags = HideFlags.HideAndDontSave;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            DestroyImmediate(clearedCell);
        }

        public override void BoxFillPreview(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
        {
            Tilemap tilemap = RoofBrush.TilemapOf(brushTarget);

            if (tilemap == null)
                return;

            List<RoofBrush.PlacedRoof> roofs = TargetBrush.PlanRoofs(tilemap.cellSize.x, position);

            if (roofs.Count == 0)
                return;

            foreach (Vector3Int cell in position.allPositionsWithin)
                tilemap.SetEditorPreviewTile(cell, clearedCell);

            foreach (RoofBrush.PlacedRoof roof in roofs)
                tilemap.SetEditorPreviewTile(roof.cell, roof.tile);

            previewedTilemap = tilemap;
        }

        public override void ClearPreview()
        {
            if (previewedTilemap != null)
                previewedTilemap.ClearAllEditorPreviewTiles();

            previewedTilemap = null;
            base.ClearPreview();
        }
    }
}
