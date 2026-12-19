using Engine;
using Engine.Graphics;

namespace Game {
    /// <summary>
    /// Plantas novas (grama alta de 2 blocos e arbusto), pintadas pela cor da grama da região.
    /// Guarda a textura própria, os índices dos blocos e a lógica que mantém as duas metades
    /// da grama alta juntas.
    /// </summary>
    public static class RTPlants {
        public const string TextureName = "Textures/RealisticTerrainPlants";

        public static int TallGrassIndex = -1;
        public static int BushIndex = -1;

        static Texture2D m_texture;
        static bool m_busy;

        public static Texture2D Texture => m_texture ??= ContentManager.Get<Texture2D>(TextureName);

        // Chamado quando os blocos terminam de ser carregados (a cada mundo)
        public static void Initialize() {
            m_texture = null;
            _ = Texture; // carrega agora, na thread principal, para a geração não precisar carregar
            TallGrassIndex = BlocksManager.GetBlockIndex<RTTallGrassBlock>(false);
            BushIndex = BlocksManager.GetBlockIndex<RTBushBlock>(false);
        }

        public static bool IsTallBottom(int value) =>
            TallGrassIndex > 0
            && Terrain.ExtractContents(value) == TallGrassIndex
            && !RTTallGrassBlock.GetIsTop(Terrain.ExtractData(value));

        public static bool IsTallTop(int value) =>
            TallGrassIndex > 0
            && Terrain.ExtractContents(value) == TallGrassIndex
            && RTTallGrassBlock.GetIsTop(Terrain.ExtractData(value));

        public static bool IsBush(int value) => BushIndex > 0 && Terrain.ExtractContents(value) == BushIndex;

        /// <summary>
        /// Chamado ANTES de qualquer célula do terreno mudar (gancho TerrainChangeCell).
        /// Mantém as duas metades da grama alta juntas e derruba as plantas quando o chão some.
        /// </summary>
        public static void OnCellChanging(SubsystemTerrain subsystemTerrain, int x, int y, int z, int newValue) {
            if (m_busy
                || (TallGrassIndex <= 0 && BushIndex <= 0)
                || y < 0
                || y > 254) {
                return;
            }
            Terrain terrain = subsystemTerrain.Terrain;
            int oldValue = terrain.GetCellValue(x, y, z);
            int newContents = Terrain.ExtractContents(newValue);

            m_busy = true;
            try {
                // 1) Mexeram na metade de CIMA (quebrada ou trocada): a de baixo vai junto
                if (IsTallTop(oldValue)
                    && !IsTallTop(newValue)
                    && y > 0
                    && IsTallBottom(terrain.GetCellValue(x, y - 1, z))) {
                    subsystemTerrain.DestroyCell(0, x, y - 1, z, 0, false, false);
                }

                // 2) Mexeram na metade de BAIXO (quebrada ou trocada): a de cima cai junto
                if (IsTallBottom(oldValue)
                    && !IsTallBottom(newValue)
                    && IsTallTop(terrain.GetCellValue(x, y + 1, z))) {
                    subsystemTerrain.DestroyCell(0, x, y + 1, z, 0, true, false);
                }

                // 3) Mexeram no CHÃO de uma planta nossa: se não serve mais, a planta cai
                int above = terrain.GetCellValue(x, y + 1, z);
                bool tallAbove = IsTallBottom(above);
                if (tallAbove || IsBush(above)) {
                    Block ground = BlocksManager.Blocks[newContents];
                    if (!ground.IsSuitableForPlants(newValue, above)) {
                        if (tallAbove
                            && y < 253
                            && IsTallTop(terrain.GetCellValue(x, y + 2, z))) {
                            subsystemTerrain.DestroyCell(0, x, y + 2, z, 0, true, true);
                        }
                        subsystemTerrain.DestroyCell(0, x, y + 1, z, 0, false, false);
                    }
                }
            }
            finally {
                m_busy = false;
            }
        }
    }
}
