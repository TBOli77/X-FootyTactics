using System.Collections.Generic;
using UnityEngine;
using XFootyTactics.Core;

namespace XFootyTactics.Field
{
    /// <summary>
    /// Procedurally spawns the 2.5D pitch using procedurally generated meshes.
    /// The builder also exposes selection events for the input controller.
    /// </summary>
    public class HexPitchBuilder : MonoBehaviour
    {
        [SerializeField] private FieldConfig fieldConfig;
        [SerializeField] private Material neutralMaterial;
        [SerializeField] private Material homeZoneMaterial;
        [SerializeField] private Material awayZoneMaterial;
        [SerializeField] private Material goalMaterial;

        private readonly Dictionary<HexCoordinate, HexCellView> cellLookup = new();

        public FieldConfig ActiveConfig { get; private set; }

        public IReadOnlyDictionary<HexCoordinate, HexCellView> Cells => cellLookup;

        public void Build(FieldConfig runtimeConfig = null)
        {
            Clear();
            ActiveConfig = runtimeConfig ?? fieldConfig ?? FieldConfig.CreateRuntimeInstance();

            EnsureMaterials();

            foreach (var coordinate in ActiveConfig.EnumeratePitch())
            {
                var go = new GameObject($"Hex {coordinate}");
                go.transform.SetParent(transform, false);
                var view = go.AddComponent<HexCellView>();
                view.Initialise(coordinate, ActiveConfig.HexSize, ActiveConfig.CellElevation, SelectMaterialFor(coordinate));
                cellLookup.Add(coordinate, view);
            }
        }

        public void Clear()
        {
            foreach (Transform child in transform)
            {
                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
            cellLookup.Clear();
        }

        private Material SelectMaterialFor(HexCoordinate coordinate)
        {
            if (coordinate.Q == ActiveConfig.HomeGoalLine || coordinate.Q == ActiveConfig.AwayGoalLine)
            {
                return goalMaterial ?? neutralMaterial;
            }

            if (coordinate.Q < 0)
            {
                return homeZoneMaterial ?? neutralMaterial;
            }

            if (coordinate.Q > 0)
            {
                return awayZoneMaterial ?? neutralMaterial;
            }

            return neutralMaterial;
        }

        private void EnsureMaterials()
        {
            if (neutralMaterial == null)
            {
                neutralMaterial = CreateMaterial(new Color(0.18f, 0.5f, 0.21f));
            }

            if (homeZoneMaterial == null)
            {
                homeZoneMaterial = CreateMaterial(new Color(0.14f, 0.45f, 0.2f));
            }

            if (awayZoneMaterial == null)
            {
                awayZoneMaterial = CreateMaterial(new Color(0.12f, 0.4f, 0.18f));
            }

            if (goalMaterial == null)
            {
                goalMaterial = CreateMaterial(new Color(0.85f, 0.85f, 0.85f));
            }
        }

        private static Material CreateMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                color = color
            };
            return material;
        }
    }
}
