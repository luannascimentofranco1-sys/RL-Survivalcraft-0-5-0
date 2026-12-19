using Engine;
using GameEntitySystem;

namespace Game {
    public class RealisticTerrainModLoader : ModLoader {
        public override void __ModInitialize() {
            // Pede ao jogo para chamar estes ganchos neste loader
            ModsManager.RegisterHook("OnProjectLoaded", this);
            ModsManager.RegisterHook("BlocksInitalized", this);
            ModsManager.RegisterHook("TerrainChangeCell", this);
        }

        // Os blocos acabaram de ser carregados: guarda os índices das plantas novas e a textura
        public override void BlocksInitalized() {
            RTPlants.Initialize();
        }

        // Antes de qualquer célula do terreno mudar: mantém as 2 metades da grama alta juntas
        public override void TerrainChangeCell(SubsystemTerrain subsystemTerrain, int x, int y, int z, int value, out bool skip) {
            skip = false;
            RTPlants.OnCellChanging(subsystemTerrain, x, y, z, value);
        }

        public override void OnProjectLoaded(Project project) {
            SubsystemTerrain subsystemTerrain = project.FindSubsystem<SubsystemTerrain>(false);
            if (subsystemTerrain == null) {
                return;
            }
            // Só troca se for o gerador padrão 2.4 (ignora mundos planos, versões antigas e outros mods)
            if (subsystemTerrain.TerrainContentsGenerator != null
                && subsystemTerrain.TerrainContentsGenerator.GetType() == typeof(TerrainContentsGenerator24)) {
                subsystemTerrain.TerrainContentsGenerator = new RealisticTerrainGenerator(subsystemTerrain);
                Log.Information("RealisticTerrain: gerador de terreno substituído.");
            }
        }
    }
}
