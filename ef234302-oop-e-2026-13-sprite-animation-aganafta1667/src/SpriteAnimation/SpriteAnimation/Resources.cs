using System.IO;
using System.Reflection;

namespace SpriteAnimation
{
    internal static class Resource
    {
        public static byte[] rpg_sprite_walk
        {
            get
            {
                var assembly = Assembly.GetExecutingAssembly();
                using Stream stream = assembly.GetManifestResourceStream("SpriteAnimation.Resources.rpg_sprite_walk.png")
                    ?? throw new FileNotFoundException("Resource rpg_sprite_walk.png tidak ditemukan.");
                using MemoryStream ms = new MemoryStream();
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }
    }
}