using UnityEngine;

namespace TCG.View
{
    public static class CardArtwork
    {
        private static readonly int MainTexture = Shader.PropertyToID("_MainTex");
        private static readonly int TextureTransform = Shader.PropertyToID("_MainTex_ST");

        public static Texture2D Load(CardSnapshot card, bool detailed)
        {
            if (card.IsHidden || string.IsNullOrEmpty(card.CardId)) return null;
            if (detailed)
            {
                var detail = Resources.Load<Texture2D>("CardArt/Details/" + card.CardId);
                if (detail) return detail;
            }
            return Resources.Load<Texture2D>("CardArt/" + card.CardId);
        }

        public static void Bind(MeshRenderer slot, CardSnapshot card, bool detailed)
        {
            if (!slot) return;
            var texture = Load(card, detailed);
            slot.enabled = texture != null;
            if (!texture)
            {
                slot.SetPropertyBlock(null);
                return;
            }

            // Center-crop using the prefab quad's dimensions, even for non-square art.
            Vector3 size = slot.transform.localScale;
            float ratio = (size.x / size.y) / ((float)texture.width / texture.height);
            float u = Mathf.Min(1f, ratio);
            float v = Mathf.Min(1f, 1f / ratio);
            var properties = new MaterialPropertyBlock();
            properties.SetTexture(MainTexture, texture);
            properties.SetVector(TextureTransform, new Vector4(u, v, (1 - u) / 2, (1 - v) / 2));
            slot.SetPropertyBlock(properties);
        }
    }
}
