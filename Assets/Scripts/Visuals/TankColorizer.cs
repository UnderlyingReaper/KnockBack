using Kickback.Core.Data;
using UnityEngine;

namespace Kickback.Visuals
{
    /// <summary>
    /// Applies the chosen tank color material across a list of target renderers.
    /// </summary>
    public class TankColorizer : MonoBehaviour
    {
        [SerializeField] private TankColor selectedColor = TankColor.Red;

        [Header("Color Materials (R, G, B, Y)")]
        [SerializeField] private Material redMaterial;
        [SerializeField] private Material greenMaterial;
        [SerializeField] private Material blueMaterial;
        [SerializeField] private Material yellowMaterial;

        [Header("Targets")]
        [SerializeField] private Renderer[] targetRenderers;

        public TankColor SelectedColor => selectedColor;

        private void Awake()
        {
            ApplyColor();
        }

        private void OnValidate()
        {
            ApplyColor();
        }

        /// <summary>
        /// Changes the active tank color and updates all target renderers.
        /// </summary>
        public void SetColor(TankColor color)
        {
            selectedColor = color;
            ApplyColor();
        }

        /// <summary>
        /// Applies the material matching <see cref="SelectedColor"/> to each target renderer.
        /// </summary>
        public void ApplyColor()
        {
            Material mat = ResolveMaterial(selectedColor);
            if (mat == null || targetRenderers == null)
                return;

            for (int i = 0; i < targetRenderers.Length; i++)
            {
                Renderer target = targetRenderers[i];
                if (target != null)
                    target.sharedMaterial = mat;
            }
        }

        private Material ResolveMaterial(TankColor color)
        {
            switch (color)
            {
                case TankColor.Red:
                    return redMaterial;
                case TankColor.Green:
                    return greenMaterial;
                case TankColor.Blue:
                    return blueMaterial;
                case TankColor.Yellow:
                    return yellowMaterial;
                default:
                    return redMaterial;
            }
        }
    }
}
