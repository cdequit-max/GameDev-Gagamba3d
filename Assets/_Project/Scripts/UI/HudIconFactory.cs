using UnityEngine;

namespace Project.UI
{
    public static class HudIconFactory
    {
        private static Sprite _heartSprite;
        private static Sprite _playerSprite;
        private static Sprite _compassSprite;
        private static Sprite _backpackSprite;
        private static Sprite _stickSprite;
        private static Sprite _potionSprite;
        private static Sprite _chatSprite;
        private static Sprite _spiderSprite;
        private static Sprite _staminaSprite;
        private static Sprite _coinSprite;
        private static Sprite _starSprite;
        private static Sprite _lockSprite;
        private static Sprite _emptySlotSprite;
        private static Sprite _glowRingSprite;
        private static Sprite _trophySprite;

        public static Sprite GetHeartIcon() => GetOrBuild(ref _heartSprite, CreateHeart);
        public static Sprite GetPlayerIcon() => GetOrBuild(ref _playerSprite, CreatePlayer);
        public static Sprite GetCompassIcon() => GetOrBuild(ref _compassSprite, CreateCompass);
        public static Sprite GetBackpackIcon() => GetOrBuild(ref _backpackSprite, CreateBackpack);
        public static Sprite GetStickIcon() => GetOrBuild(ref _stickSprite, CreateStick);
        public static Sprite GetPotionIcon() => GetOrBuild(ref _potionSprite, CreatePotion);
        public static Sprite GetChatIcon() => GetOrBuild(ref _chatSprite, CreateChat);
        public static Sprite GetSpiderIcon() => GetOrBuild(ref _spiderSprite, CreateSpider);
        public static Sprite GetStaminaIcon() => GetOrBuild(ref _staminaSprite, CreateStamina);
        public static Sprite GetCoinIcon() => GetOrBuild(ref _coinSprite, CreateCoin);
        public static Sprite GetStarIcon() => GetOrBuild(ref _starSprite, CreateStar);
        public static Sprite GetLockIcon() => GetOrBuild(ref _lockSprite, CreateLock);
        public static Sprite GetEmptySlotIcon() => GetOrBuild(ref _emptySlotSprite, CreateEmptySlot);
        public static Sprite GetGlowRingSprite() => GetOrBuild(ref _glowRingSprite, CreateGlowRing);
        public static Sprite GetTrophyIcon() => GetOrBuild(ref _trophySprite, CreateTrophy);

        public static Sprite GetItemIcon(string itemName)
        {
            if (string.IsNullOrEmpty(itemName)) return null;
            if (itemName.IndexOf("Lambat", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Net", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Panghuli", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Stick", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Patpat", System.StringComparison.OrdinalIgnoreCase) >= 0) return GetStickIcon();
            if (itemName.IndexOf("Potion", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Tonic", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Gamot", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Inumin", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                itemName.IndexOf("Lunas", System.StringComparison.OrdinalIgnoreCase) >= 0) return GetPotionIcon();
            return GetBackpackIcon();
        }

        public static Sprite CreateColoredSpiderSprite(Color bodyCol, Color stripeCol, Color auraCol, bool isKing)
        {
            const int texSize = 128;
            Texture2D tex = BuildIconTexture((p, s) =>
            {
                float c = (s - 1) * 0.5f;
                Color shadow = new Color(0.03f, 0.04f, 0.06f, 0.55f);
                Color legCol = Color.Lerp(bodyCol, Color.white, 0.18f);
                Color legTip = Color.Lerp(bodyCol, stripeCol, 0.45f);

                // Soft aura rim inside icon
                if (isKing)
                {
                    DrawRingAA(p, s, c, c, 57f, 52.5f, new Color(auraCol.r, auraCol.g, auraCol.b, 0.72f));
                }

                // Soft drop shadow beneath spider
                DrawCircleAA(p, s, c + 2f, c - 3f, 22f, shadow);

                // 8 articulated legs with subtle joint shading & tips
                for (int side = -1; side <= 1; side += 2)
                {
                    // Front pair
                    DrawCapsuleAA(p, s, c + side * 11f, c + 14f, c + side * 34f, c + 36f, 3.6f, legCol);
                    DrawCapsuleAA(p, s, c + side * 34f, c + 36f, c + side * 44f, c + 23f, 2.8f, legTip);

                    // Upper-mid pair
                    DrawCapsuleAA(p, s, c + side * 13f, c + 6f, c + side * 40f, c + 14f, 3.6f, legCol);
                    DrawCapsuleAA(p, s, c + side * 40f, c + 14f, c + side * 49f, c - 2f, 2.8f, legTip);

                    // Lower-mid pair
                    DrawCapsuleAA(p, s, c + side * 13f, c - 4f, c + side * 41f, c - 13f, 3.6f, legCol);
                    DrawCapsuleAA(p, s, c + side * 41f, c - 13f, c + side * 47f, c - 30f, 2.8f, legTip);

                    // Rear pair
                    DrawCapsuleAA(p, s, c + side * 11f, c - 13f, c + side * 32f, c - 34f, 3.6f, legCol);
                    DrawCapsuleAA(p, s, c + side * 32f, c - 34f, c + side * 36f, c - 49f, 2.8f, legTip);
                }

                // Abdomen (shaded + twin pattern stripes + specular shine)
                Color abDark = Color.Lerp(bodyCol, Color.black, 0.28f);
                Color shine = new Color(1f, 1f, 1f, 0.24f);
                DrawCircleAA(p, s, c, c - 17f, 19.5f, abDark);
                DrawCircleAA(p, s, c, c - 15.5f, 17.5f, bodyCol);
                DrawCapsuleAA(p, s, c - 5.5f, c - 24f, c - 5.5f, c - 8f, 3.2f, stripeCol);
                DrawCapsuleAA(p, s, c + 5.5f, c - 24f, c + 5.5f, c - 8f, 3.2f, stripeCol);
                DrawCircleAA(p, s, c, c - 16f, 6.2f, stripeCol);
                DrawCircleAA(p, s, c - 5f, c - 9f, 4.5f, shine);

                // Cephalothorax + fangs + bright eyes
                DrawCircleAA(p, s, c, c + 10.5f, 12.2f, abDark);
                DrawCircleAA(p, s, c, c + 11.5f, 10.8f, bodyCol);
                DrawCapsuleAA(p, s, c - 4.5f, c + 20f, c - 2.5f, c + 26f, 2.2f, stripeCol);
                DrawCapsuleAA(p, s, c + 4.5f, c + 20f, c + 2.5f, c + 26f, 2.2f, stripeCol);

                Color eyeCol = isKing ? auraCol : new Color(0.98f, 0.96f, 0.88f, 1f);
                DrawCircleAA(p, s, c - 4.2f, c + 16.5f, 2.6f, eyeCol);
                DrawCircleAA(p, s, c + 4.2f, c + 16.5f, 2.6f, eyeCol);
                DrawCircleAA(p, s, c - 8.0f, c + 14.0f, 1.5f, eyeCol);
                DrawCircleAA(p, s, c + 8.0f, c + 14.0f, 1.5f, eyeCol);

                if (isKing)
                {
                    Color gold = new Color(1f, 0.84f, 0.22f, 1f);
                    DrawCapsuleAA(p, s, c - 12f, c + 26f, c + 12f, c + 26f, 2.5f, gold);
                    DrawCapsuleAA(p, s, c - 11f, c + 26f, c - 14f, c + 39f, 2.6f, gold);
                    DrawCapsuleAA(p, s, c, c + 26f, c, c + 43f, 2.8f, gold);
                    DrawCapsuleAA(p, s, c + 11f, c + 26f, c + 14f, c + 39f, 2.6f, gold);
                    DrawCircleAA(p, s, c, c + 44f, 3.0f, auraCol);
                }
            }, texSize);

            Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return sp;
        }

        private static void CreateGlowRing(Color[] p, int s)
        {
            float c = (s - 1) * 0.5f;
            float maxR = s * 0.48f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float t = Mathf.Clamp01(1f - d / maxR);
                    float a = t * t * 0.85f;
                    if (a > 0.002f)
                    {
                        p[y * s + x] = new Color(1f, 1f, 1f, a);
                    }
                }
            }
        }

        private static void CreateLock(Color[] p, int s)
        {
            Color shackle = new Color(0.68f, 0.62f, 0.50f, 0.92f);
            Color body = new Color(0.55f, 0.44f, 0.26f, 0.96f);
            Color rim = new Color(0.76f, 0.62f, 0.36f, 0.96f);
            Color keyhole = new Color(0.16f, 0.14f, 0.12f, 0.95f);

            DrawRingAA(p, s, 31.5f, 40f, 14f, 9f, shackle);
            DrawRoundedRectAA(p, s, 31.5f, 22f, 17f, 14f, 4f, rim);
            DrawRoundedRectAA(p, s, 31.5f, 22f, 14.5f, 11.5f, 3f, body);
            DrawCircleAA(p, s, 31.5f, 24.5f, 3.6f, keyhole);
            DrawCapsuleAA(p, s, 31.5f, 23f, 31.5f, 15.5f, 2.0f, keyhole);
        }

        private static void CreateEmptySlot(Color[] p, int s)
        {
            Color ring = new Color(0.55f, 0.52f, 0.46f, 0.45f);
            Color plus = new Color(0.62f, 0.58f, 0.50f, 0.52f);
            DrawRingAA(p, s, 31.5f, 31.5f, 24f, 20.5f, ring);
            DrawCapsuleAA(p, s, 31.5f, 21f, 31.5f, 42f, 2.5f, plus);
            DrawCapsuleAA(p, s, 21f, 31.5f, 42f, 31.5f, 2.5f, plus);
        }

        public delegate void PixelPainter(Color[] pixels, int size);

        private static Sprite GetOrBuild(ref Sprite cached, PixelPainter painter)
        {
            if (cached == null || cached.texture == null)
            {
                Texture2D tex = BuildIconTexture(painter);
                cached = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                cached.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }
            return cached;
        }

        public static Texture2D BuildIconTexture(PixelPainter painter, int size = 64)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontUnloadUnusedAsset
            };

            Color[] pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            painter(pixels, size);
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            return tex;
        }

        private static void BlendPx(Color[] p, int size, int x, int y, Color c)
        {
            if (x < 0 || x >= size || y < 0 || y >= size || c.a <= 0f) return;
            int idx = y * size + x;
            Color dst = p[idx];
            float a = c.a + dst.a * (1f - c.a);
            if (a <= 0.0001f)
            {
                p[idx] = Color.clear;
                return;
            }

            float r = (c.r * c.a + dst.r * dst.a * (1f - c.a)) / a;
            float g = (c.g * c.a + dst.g * dst.a * (1f - c.a)) / a;
            float b = (c.b * c.a + dst.b * dst.a * (1f - c.a)) / a;
            p[idx] = new Color(r, g, b, a);
        }

        private static void DrawCircleAA(Color[] p, int size, float cx, float cy, float r, Color c)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - 1.5f));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(cx + r + 1.5f));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - 1.5f));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(cy + r + 1.5f));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    float alpha = Mathf.Clamp01(r + 0.5f - d);
                    if (alpha > 0f)
                    {
                        BlendPx(p, size, x, y, new Color(c.r, c.g, c.b, c.a * alpha));
                    }
                }
            }
        }

        private static void DrawRingAA(Color[] p, int size, float cx, float cy, float outerR, float innerR, Color c)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - outerR - 1.5f));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(cx + outerR + 1.5f));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - outerR - 1.5f));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(cy + outerR + 1.5f));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    float outerAlpha = Mathf.Clamp01(outerR + 0.5f - d);
                    float innerAlpha = Mathf.Clamp01(d - (innerR - 0.5f));
                    float alpha = outerAlpha * innerAlpha;
                    if (alpha > 0f)
                    {
                        BlendPx(p, size, x, y, new Color(c.r, c.g, c.b, c.a * alpha));
                    }
                }
            }
        }

        private static void DrawRoundedRectAA(Color[] p, int size, float cx, float cy, float halfW, float halfH, float radius, Color c)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - halfW - 1.5f));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(cx + halfW + 1.5f));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - halfH - 1.5f));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(cy + halfH + 1.5f));

            float innerW = Mathf.Max(0f, halfW - radius);
            float innerH = Mathf.Max(0f, halfH - radius);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - cx) - innerW);
                    float dy = Mathf.Max(0f, Mathf.Abs(y - cy) - innerH);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius + 0.5f - d);
                    if (alpha > 0f)
                    {
                        BlendPx(p, size, x, y, new Color(c.r, c.g, c.b, c.a * alpha));
                    }
                }
            }
        }

        private static void DrawCapsuleAA(Color[] p, int size, float ax, float ay, float bx, float by, float r, Color c)
        {
            float abx = bx - ax;
            float aby = by - ay;
            float len2 = abx * abx + aby * aby;
            int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ax, bx) - r - 1.5f));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(Mathf.Max(ax, bx) + r + 1.5f));
            int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ay, by) - r - 1.5f));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(Mathf.Max(ay, by) + r + 1.5f));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float t = len2 > 0.0001f ? Mathf.Clamp01(((x - ax) * abx + (y - ay) * aby) / len2) : 0f;
                    float px = ax + abx * t;
                    float py = ay + aby * t;
                    float d = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                    float alpha = Mathf.Clamp01(r + 0.5f - d);
                    if (alpha > 0f)
                    {
                        BlendPx(p, size, x, y, new Color(c.r, c.g, c.b, c.a * alpha));
                    }
                }
            }
        }

        public static void CreateHeart(Color[] p, int s)
        {
            Color heart = new Color(0.82f, 0.20f, 0.26f, 1f);
            Color hi = new Color(1f, 0.78f, 0.80f, 0.85f);

            for (int y = 6; y <= 58; y++)
            {
                for (int x = 6; x <= 57; x++)
                {
                    float nx = (x - 31.5f) / 21f;
                    float ny = (y - 29.0f) / 21f;
                    float eq = Mathf.Pow(nx * nx + ny * ny - 1f, 3f) - nx * nx * ny * ny * ny;
                    if (eq <= 0.04f)
                    {
                        float alpha = Mathf.Clamp01((0.04f - eq) * 12f);
                        BlendPx(p, s, x, y, new Color(heart.r, heart.g, heart.b, alpha));
                    }
                }
            }

            DrawCircleAA(p, s, 21f, 40f, 3.8f, hi);
        }

        public static void CreatePlayer(Color[] p, int s)
        {
            Color cloak = new Color(0.16f, 0.24f, 0.38f, 1f);
            Color head = new Color(0.22f, 0.26f, 0.34f, 1f);
            Color gold = new Color(0.76f, 0.46f, 0.06f, 1f);

            DrawRoundedRectAA(p, s, 31.5f, 16f, 19f, 11.5f, 10f, cloak);
            DrawCircleAA(p, s, 31.5f, 42f, 11f, head);
            DrawRoundedRectAA(p, s, 31.5f, 16f, 5f, 8f, 2f, gold);
        }

        public static void CreateCompass(Color[] p, int s)
        {
            Color ring = new Color(0.20f, 0.24f, 0.32f, 1f);
            Color north = new Color(0.82f, 0.22f, 0.26f, 1f);
            Color south = new Color(0.38f, 0.44f, 0.54f, 1f);
            Color pin = new Color(0.76f, 0.46f, 0.06f, 1f);

            DrawRingAA(p, s, 31.5f, 31.5f, 27.5f, 23.0f, ring);
            DrawCapsuleAA(p, s, 31.5f, 31.5f, 31.5f, 49.5f, 4f, north);
            DrawCapsuleAA(p, s, 31.5f, 31.5f, 31.5f, 13.5f, 4f, south);
            DrawCircleAA(p, s, 31.5f, 31.5f, 4.5f, pin);
        }

        public static void CreateBackpack(Color[] p, int s)
        {
            Color body = new Color(0.46f, 0.28f, 0.14f, 1f);
            Color flap = new Color(0.26f, 0.16f, 0.08f, 1f);
            Color gold = new Color(0.85f, 0.60f, 0.12f, 1f);

            DrawRoundedRectAA(p, s, 31.5f, 52f, 8.5f, 4.5f, 2.5f, flap);
            DrawRoundedRectAA(p, s, 31.5f, 29.5f, 19.5f, 19.5f, 6f, body);
            DrawRoundedRectAA(p, s, 31.5f, 39f, 19.5f, 8.5f, 4.5f, flap);
            DrawRoundedRectAA(p, s, 31.5f, 20f, 13.5f, 7f, 3f, flap);
            DrawRoundedRectAA(p, s, 31.5f, 30.5f, 4.5f, 4.5f, 1.2f, gold);
        }

        public static void CreateStick(Color[] p, int s)
        {
            CreateCatchNet(p, s);
        }

        public static void CreateCatchNet(Color[] p, int s)
        {
            Color wood = new Color(0.76f, 0.56f, 0.30f, 1f);
            Color woodHi = new Color(0.95f, 0.80f, 0.52f, 1f);
            Color grip = new Color(0.18f, 0.22f, 0.28f, 1f);
            Color collar = new Color(0.92f, 0.72f, 0.20f, 1f);
            Color hoopDark = new Color(0.28f, 0.34f, 0.44f, 1f);
            Color hoopRim = new Color(0.86f, 0.92f, 0.98f, 1f);
            Color netFill = new Color(0.74f, 0.92f, 0.98f, 0.34f);
            Color meshLine = new Color(0.94f, 0.98f, 1.0f, 0.85f);

            // Soft mesh pocket interior & criss-cross strands
            DrawCircleAA(p, s, 42f, 41f, 15.5f, netFill);
            DrawCapsuleAA(p, s, 30f, 46f, 54f, 36f, 0.9f, meshLine);
            DrawCapsuleAA(p, s, 30f, 36f, 54f, 46f, 0.9f, meshLine);
            DrawCapsuleAA(p, s, 36f, 53f, 48f, 29f, 0.9f, meshLine);
            DrawCapsuleAA(p, s, 48f, 53f, 36f, 29f, 0.9f, meshLine);

            // Net rim hoop
            DrawRingAA(p, s, 42f, 41f, 18.2f, 13.8f, hoopDark);
            DrawRingAA(p, s, 42f, 41f, 17.2f, 14.8f, hoopRim);

            // Diagonal wooden handle, dark grip & gold collar ferrule
            DrawCapsuleAA(p, s, 9f, 9f, 30f, 30f, 3.4f, wood);
            DrawCapsuleAA(p, s, 10f, 11f, 29f, 30f, 1.3f, woodHi);
            DrawCapsuleAA(p, s, 8f, 8f, 15f, 15f, 3.8f, grip);
            DrawCapsuleAA(p, s, 27f, 27f, 31f, 31f, 4.1f, collar);
        }

        public static void CreatePotion(Color[] p, int s)
        {
            Color glass = new Color(0.86f, 0.92f, 0.98f, 0.92f);
            Color cork = new Color(0.95f, 0.78f, 0.32f, 1f);
            Color liquid = new Color(0.92f, 0.34f, 0.40f, 1f);
            Color hi = new Color(1f, 0.92f, 0.94f, 0.88f);

            DrawRoundedRectAA(p, s, 31.5f, 53f, 6f, 4.5f, 2f, cork);
            DrawRoundedRectAA(p, s, 31.5f, 44f, 7f, 6f, 2f, glass);
            DrawCircleAA(p, s, 31.5f, 24.5f, 17.5f, glass);
            DrawCircleAA(p, s, 31.5f, 22.5f, 13.5f, liquid);
            DrawCircleAA(p, s, 24.5f, 28f, 3.4f, hi);
        }

        public static void CreateChat(Color[] p, int s)
        {
            Color bubble = new Color(0.95f, 0.78f, 0.32f, 1f);
            Color dot = new Color(0.02f, 0.025f, 0.035f, 1f);

            DrawRoundedRectAA(p, s, 31.5f, 34f, 21f, 14.5f, 6.5f, bubble);
            DrawCapsuleAA(p, s, 18f, 20f, 13f, 11f, 3.5f, bubble);
            DrawCircleAA(p, s, 20f, 34f, 3f, dot);
            DrawCircleAA(p, s, 31.5f, 34f, 3f, dot);
            DrawCircleAA(p, s, 43f, 34f, 3f, dot);
        }

        public static void CreateSpider(Color[] p, int s)
        {
            Color gold = new Color(0.76f, 0.44f, 0.04f, 1f);
            Color body = new Color(0.16f, 0.18f, 0.24f, 1f);
            Color legCol = new Color(0.22f, 0.25f, 0.32f, 1f);

            // 8 articulated legs
            for (int side = -1; side <= 1; side += 2)
            {
                DrawCapsuleAA(p, s, 31.5f + side * 6f, 38f, 31.5f + side * 19f, 50f, 2.0f, legCol);
                DrawCapsuleAA(p, s, 31.5f + side * 19f, 50f, 31.5f + side * 24f, 44f, 1.8f, legCol);

                DrawCapsuleAA(p, s, 31.5f + side * 7f, 34f, 31.5f + side * 22f, 38f, 2.0f, legCol);
                DrawCapsuleAA(p, s, 31.5f + side * 22f, 38f, 31.5f + side * 26f, 30f, 1.8f, legCol);

                DrawCapsuleAA(p, s, 31.5f + side * 7f, 29f, 31.5f + side * 22f, 25f, 2.0f, legCol);
                DrawCapsuleAA(p, s, 31.5f + side * 22f, 25f, 31.5f + side * 25f, 16f, 1.8f, legCol);

                DrawCapsuleAA(p, s, 31.5f + side * 6f, 24f, 31.5f + side * 17f, 14f, 2.0f, legCol);
                DrawCapsuleAA(p, s, 31.5f + side * 17f, 14f, 31.5f + side * 19f, 7f, 1.8f, legCol);
            }

            // Abdomen & head
            DrawCircleAA(p, s, 31.5f, 24f, 9.5f, body);
            DrawCircleAA(p, s, 31.5f, 24f, 4.5f, gold);
            DrawCircleAA(p, s, 31.5f, 37f, 6.5f, gold);
        }

        public static void CreateStamina(Color[] p, int s)
        {
            Color amber = new Color(0.84f, 0.56f, 0.08f, 1f);
            Color hi = new Color(1f, 0.88f, 0.40f, 1f);

            DrawCapsuleAA(p, s, 36f, 54f, 20f, 31f, 4.8f, amber);
            DrawCapsuleAA(p, s, 20f, 31f, 39f, 31f, 4.2f, amber);
            DrawCapsuleAA(p, s, 39f, 31f, 25f, 10f, 4.8f, amber);
            DrawCapsuleAA(p, s, 34f, 50f, 23f, 33f, 1.8f, hi);
            DrawCapsuleAA(p, s, 36f, 29f, 27f, 14f, 1.8f, hi);
        }

        public static void CreateCoin(Color[] p, int s)
        {
            Color rimDark = new Color(0.66f, 0.40f, 0.04f, 1f);
            Color coinGold = new Color(0.98f, 0.78f, 0.20f, 1f);
            Color innerRing = new Color(0.84f, 0.56f, 0.08f, 1f);
            Color emblem = new Color(0.56f, 0.30f, 0.02f, 1f);
            Color shine = new Color(1f, 0.96f, 0.72f, 0.92f);

            DrawCircleAA(p, s, 31.5f, 31.5f, 26f, rimDark);
            DrawCircleAA(p, s, 31.5f, 31.5f, 22.5f, coinGold);
            DrawRingAA(p, s, 31.5f, 31.5f, 18.0f, 15.2f, innerRing);

            // Crisp Peso / Barya emblem (vertical bar + P-loop + twin crossbars)
            DrawCapsuleAA(p, s, 27.5f, 19f, 27.5f, 44f, 2.5f, emblem);
            DrawCapsuleAA(p, s, 27.5f, 44f, 37.5f, 41f, 2.3f, emblem);
            DrawCapsuleAA(p, s, 37.5f, 41f, 37.5f, 34f, 2.3f, emblem);
            DrawCapsuleAA(p, s, 37.5f, 34f, 27.5f, 31.5f, 2.3f, emblem);
            DrawCapsuleAA(p, s, 23f, 39.5f, 39.5f, 39.5f, 1.6f, emblem);
            DrawCapsuleAA(p, s, 23f, 35.5f, 39.5f, 35.5f, 1.6f, emblem);

            DrawCircleAA(p, s, 22.5f, 43.5f, 3.2f, shine);
        }

        public static void CreateStar(Color[] p, int s)
        {
            Color fill = Color.white;
            DrawCapsuleAA(p, s, 31.5f, 54f, 31.5f, 9f, 4.6f, fill);
            DrawCapsuleAA(p, s, 9f, 31.5f, 54f, 31.5f, 4.6f, fill);
            DrawCapsuleAA(p, s, 16.5f, 46.5f, 46.5f, 16.5f, 3.4f, fill);
            DrawCapsuleAA(p, s, 16.5f, 16.5f, 46.5f, 46.5f, 3.4f, fill);
            DrawCircleAA(p, s, 31.5f, 31.5f, 10.5f, fill);
        }

        public static void CreateTrophy(Color[] p, int s)
        {
            Color goldDark = new Color(0.72f, 0.44f, 0.04f, 1f);
            Color gold = new Color(0.98f, 0.78f, 0.20f, 1f);
            Color hi = new Color(1f, 0.95f, 0.68f, 0.94f);
            Color baseWood = new Color(0.28f, 0.18f, 0.10f, 1f);

            // Side trophy handles
            DrawRingAA(p, s, 16.5f, 41f, 8.2f, 5.2f, goldDark);
            DrawRingAA(p, s, 46.5f, 41f, 8.2f, 5.2f, goldDark);
            DrawRingAA(p, s, 16.5f, 41f, 7.4f, 5.8f, gold);
            DrawRingAA(p, s, 46.5f, 41f, 7.4f, 5.8f, gold);

            // Pedestal base & stem
            DrawRoundedRectAA(p, s, 31.5f, 12f, 13.5f, 4.2f, 2f, baseWood);
            DrawRoundedRectAA(p, s, 31.5f, 17f, 10f, 2.5f, 1.5f, goldDark);
            DrawCapsuleAA(p, s, 31.5f, 18f, 31.5f, 29f, 3.8f, goldDark);
            DrawCapsuleAA(p, s, 31.5f, 18f, 31.5f, 29f, 2.5f, gold);

            // Cup bowl & rim
            DrawRoundedRectAA(p, s, 31.5f, 43f, 14f, 10f, 5f, goldDark);
            DrawCircleAA(p, s, 31.5f, 36f, 12.2f, goldDark);
            DrawRoundedRectAA(p, s, 31.5f, 43.5f, 12.4f, 9f, 4.5f, gold);
            DrawCircleAA(p, s, 31.5f, 36.5f, 10.6f, gold);
            DrawRoundedRectAA(p, s, 31.5f, 52.5f, 15.5f, 2.6f, 1.5f, hi);
            DrawCapsuleAA(p, s, 23.5f, 49f, 23.5f, 36f, 1.8f, hi);
        }

        public static void CreateSkillStrike(Color[] p, int s)
        {
            Color rim = new Color(0.95f, 1f, 0.96f, 1f);
            Color core = new Color(1f, 0.90f, 0.34f, 1f);
            DrawCapsuleAA(p, s, 13f, 15f, 50f, 50f, 4.2f, rim);
            DrawCapsuleAA(p, s, 50f, 15f, 13f, 50f, 4.2f, rim);
            DrawCircleAA(p, s, 31.5f, 32f, 9.5f, core);
            DrawCapsuleAA(p, s, 31.5f, 12f, 31.5f, 52f, 2.2f, core);
            DrawCapsuleAA(p, s, 12f, 32f, 51f, 32f, 2.2f, core);
        }

        public static void CreateSkillWeb(Color[] p, int s)
        {
            Color silk = new Color(0.92f, 0.98f, 1f, 0.96f);
            Color node = new Color(0.60f, 0.92f, 1f, 1f);
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f;
                DrawCapsuleAA(p, s, 31.5f, 31.5f, 31.5f + Mathf.Cos(a) * 23f, 31.5f + Mathf.Sin(a) * 23f, 1.4f, silk);
            }
            DrawRingAA(p, s, 31.5f, 31.5f, 23.5f, 20.5f, silk);
            DrawRingAA(p, s, 31.5f, 31.5f, 15.2f, 12.6f, silk);
            DrawRingAA(p, s, 31.5f, 31.5f, 8.2f, 6.0f, node);
            DrawCircleAA(p, s, 31.5f, 31.5f, 3.8f, Color.white);
        }

        public static void CreateSkillShield(Color[] p, int s)
        {
            Color edge = new Color(0.96f, 0.88f, 1f, 1f);
            Color body = new Color(0.76f, 0.42f, 0.96f, 0.94f);
            Color gem = new Color(1f, 0.92f, 0.46f, 1f);
            DrawRoundedRectAA(p, s, 31.5f, 35f, 16.5f, 15.5f, 6f, edge);
            DrawCircleAA(p, s, 31.5f, 22f, 12.8f, edge);
            DrawRoundedRectAA(p, s, 31.5f, 35.5f, 13.5f, 12.5f, 4.5f, body);
            DrawCircleAA(p, s, 31.5f, 23f, 9.8f, body);
            DrawCircleAA(p, s, 31.5f, 33f, 6.2f, gem);
        }

        public static void CreateSkillBalance(Color[] p, int s)
        {
            Color gold = new Color(1f, 0.86f, 0.32f, 1f);
            Color arc = new Color(0.98f, 0.96f, 0.88f, 0.95f);
            DrawRingAA(p, s, 31.5f, 31.5f, 24.5f, 20.5f, arc);
            DrawCapsuleAA(p, s, 11f, 31.5f, 52f, 31.5f, 3.2f, gold);
            DrawCapsuleAA(p, s, 31.5f, 16f, 31.5f, 47f, 2.4f, arc);
            DrawCircleAA(p, s, 31.5f, 31.5f, 6.5f, gold);
            DrawCircleAA(p, s, 14f, 31.5f, 4.2f, arc);
            DrawCircleAA(p, s, 49f, 31.5f, 4.2f, arc);
        }
    }
}
