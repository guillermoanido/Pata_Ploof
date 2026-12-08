using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FallingWizard.EditorTools
{
    [CustomGridBrush(false, true, false, "Roof Brush")]
    public class RoofBrush : GridBrush
    {
        const int SharedCellsPerJoin = 1;
        const int Halves = 2;

        [Header("Roofs")]
        [Tooltip("Roofs laid left to right by the Box Fill tool, in this order, repeating until the " +
                 "box is full. Each one starts on the last cell of the one before, so their end " +
                 "slopes cross into a valley. A roof's width comes from its own sprite, and the " +
                 "sprite's pivot must sit in its left-hand tile.")]
        public Tile[] roofPattern;

        [Tooltip("Roof put in the middle when the pattern cannot fill the box exactly, like the " +
                 "two-wide roof between three-wide ones.")]
        public Tile fillerRoof;

        public override void Paint(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
        {
            base.BoxFill(gridLayout, brushTarget, new BoundsInt(position - pivot, size));
        }

        public override void BoxFill(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
        {
            Tilemap tilemap = TilemapOf(brushTarget);

            if (tilemap == null)
                return;

            List<PlacedRoof> roofs = PlanRoofs(tilemap.cellSize.x, position);

            if (roofs.Count == 0)
                return;

            ClearBox(tilemap, position);

            foreach (PlacedRoof roof in roofs)
                tilemap.SetTile(roof.cell, roof.tile);
        }

        public List<PlacedRoof> PlanRoofs(float cellWidth, BoundsInt box)
        {
            var placed = new List<PlacedRoof>();
            List<Tile> roofs = RoofsAcross(box.size.x, cellWidth);

            for (int y = box.yMin; y < box.yMax; y++)
                PlaceRow(placed, roofs, new Vector3Int(box.xMin, y, box.zMin), cellWidth);

            return placed;
        }

        public static Tilemap TilemapOf(GameObject brushTarget)
        {
            return brushTarget != null ? brushTarget.GetComponent<Tilemap>() : null;
        }

        List<Tile> RoofsAcross(int widthInCells, float cellWidth)
        {
            var roofs = new List<Tile>();
            int distanceLeft = widthInCells - SharedCellsPerJoin;

            distanceLeft = AddPatternRoofs(roofs, distanceLeft, cellWidth);
            AddFillerRoofs(roofs, distanceLeft, cellWidth);
            return roofs;
        }

        int AddPatternRoofs(List<Tile> roofs, int distanceLeft, float cellWidth)
        {
            if (roofPattern == null || roofPattern.Length == 0)
                return distanceLeft;

            int next = 0;
            int reach = ReachOf(roofPattern[next], cellWidth);

            while (reach > 0 && reach <= distanceLeft)
            {
                roofs.Add(roofPattern[next]);
                distanceLeft -= reach;
                next = (next + 1) % roofPattern.Length;
                reach = ReachOf(roofPattern[next], cellWidth);
            }

            return distanceLeft;
        }

        static int ReachOf(Tile roof, float cellWidth)
        {
            if (roof == null || roof.sprite == null)
                return 0;

            return WidthInCells(roof.sprite, cellWidth) - SharedCellsPerJoin;
        }

        static int WidthInCells(Sprite sprite, float cellWidth)
        {
            return Mathf.RoundToInt(sprite.rect.width / sprite.pixelsPerUnit / cellWidth);
        }

        void AddFillerRoofs(List<Tile> roofs, int distanceLeft, float cellWidth)
        {
            int reach = ReachOf(fillerRoof, cellWidth);

            while (reach > 0 && reach <= distanceLeft)
            {
                roofs.Insert(roofs.Count / Halves, fillerRoof);
                distanceLeft -= reach;
            }
        }

        static void PlaceRow(List<PlacedRoof> placed, List<Tile> roofs, Vector3Int firstCell, float cellWidth)
        {
            Vector3Int cell = firstCell;

            foreach (Tile roof in roofs)
            {
                placed.Add(new PlacedRoof { cell = cell, tile = roof });
                cell.x += ReachOf(roof, cellWidth);
            }
        }

        static void ClearBox(Tilemap tilemap, BoundsInt box)
        {
            foreach (Vector3Int cell in box.allPositionsWithin)
                tilemap.SetTile(cell, null);
        }

        public struct PlacedRoof
        {
            public Vector3Int cell;
            public Tile tile;
        }
    }
}
