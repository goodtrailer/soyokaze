// Copyright (c) Alden Wu <aldenwu0@gmail.com>. Licensed under the MIT Licence.
// See the LICENSE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Skinning;

namespace osu.Game.Rulesets.Soyokaze.Skinning.Defaults
{
    public abstract partial class AbstractDefaultComponent : CompositeDrawable
    {
        public virtual bool UseLegacyLookup { get; init; } = false;

        public AbstractDefaultComponent()
        {
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
        }

        protected abstract SoyokazeSkinComponents Component { get; }

        [Resolved]
        private ISkinSource skin { get; set; } = null;

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            string storeName = $"Gameplay/{SoyokazeRuleset.SHORT_NAME}/{Component.ToString().ToLower()}";
            string prefix = SoyokazeRuleset.SHORT_NAME;
            string name = Component.ToString().ToLower();

            var texture = UseLegacyLookup
                ? skin.GetTexture(name) ?? skin.GetTexture($"{prefix}/{name}") ?? textures.Get(storeName)
                : textures.Get(storeName);

            AddInternal(new Sprite
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Texture = texture,
            });
        }
    }
}
