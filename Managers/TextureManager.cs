using Microsoft.Xna.Framework.Content;

namespace Boids.Managers
{
    public static class TextureManager
    {

        private static Dictionary<string, Texture2D> textures { get; set; } = [];

        private static ContentManager Content { get; set; } = null!;
        public static void Init(ContentManager content)
        {
            Content = content;
        }
        public static void LoadTexture(string name, Texture2D texture)
        {
            textures[name] = texture;
        }
        public static Texture2D GetTexture(string id)
        {
            if (textures.TryGetValue(id, out var texture)) return texture;
            else
                throw new KeyNotFoundException($"Texture {id} not found");
        }
        public static void DrawTexture(SpriteBatch batch, string id, Point pos, Rectangle? source = null, Color color = default, float rotation = 0f, Vector2 origin = default, Vector2 scale = default, SpriteEffects effects = SpriteEffects.None, float layerDepth = .5f)
        {
            Texture2D tex = GetTexture(id);
            if (color == default) color = Color.White;
            if (origin == default) origin = Vector2.Zero;
            // If scale is not set, default to 1, unless its missing then stretch to texture size
            if (scale == default) scale = Vector2.One;

            batch.Draw(tex, pos.ToVector2(), source, color, rotation, origin, scale, effects, layerDepth);
        }
        public static void UnloadTexture(string id)
        {
            if (!textures.Remove(id))
                LogManager.Error($"Texture with name '{id}' not found.");
        }
    }
}