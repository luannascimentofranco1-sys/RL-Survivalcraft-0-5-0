using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game {
    /// <summary>
    /// Grama alta de 2 blocos de altura. O sprite é cinza e recebe a cor da grama da região,
    /// igual à grama do jogo base. data bit 0: 0 = metade de baixo (slot 16), 1 = metade de cima (slot 0).
    /// </summary>
    public class RTTallGrassBlock : CrossBlock {
        public const int SlotBottom = 16;
        public const int SlotTop = 0;

        public static bool GetIsTop(int data) => (data & 1) != 0;

        public override Texture2D GetDefaultTexture(int value) => RTPlants.Texture;

        public override int GetFaceTextureSlot(int face, int value) => GetIsTop(Terrain.ExtractData(value)) ? SlotTop : SlotBottom;

        public override void GetDropValues(SubsystemTerrain subsystemTerrain,
            int oldValue,
            int newValue,
            int toolLevel,
            List<BlockDropValue> dropValues,
            out bool showDebris) {
            // Só a metade de baixo dá item: uma grama alta comum do jogo base
            if (!GetIsTop(Terrain.ExtractData(oldValue))) {
                dropValues.Add(new BlockDropValue { Value = Terrain.MakeBlockValue(TallGrassBlock.Index, 0, 0), Count = 1 });
            }
            showDebris = true;
        }

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z) {
            Texture2D texture = GetDefaultTexture(value);
            generator.GenerateCrossfaceVertices(
                this,
                value,
                x,
                y,
                z,
                BlockColorsMap.Grass.Lookup(generator.Terrain, x, y, z),
                GetFaceTextureSlot(0, value),
                texture == null ? geometry.SubsetAlphaTest : geometry.GetGeometry(texture).SubsetAlphaTest
            );
        }

        public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer,
            int value,
            Color color,
            float size,
            ref Matrix matrix,
            DrawBlockEnvironmentData environmentData) {
            BlocksManager.DrawFlatOrImageExtrusionBlock(
                primitivesRenderer,
                value,
                size,
                ref matrix,
                GetDefaultTexture(value),
                color * BlockColorsMap.Grass.Lookup(environmentData.Temperature, environmentData.Humidity),
                false,
                environmentData
            );
        }

        public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain,
            Vector3 position,
            int value,
            float strength) {
            Color color = BlockColorsMap.Grass.Lookup(
                subsystemTerrain.Terrain,
                Terrain.ToCell(position.X),
                Terrain.ToCell(position.Y),
                Terrain.ToCell(position.Z)
            );
            return new BlockDebrisParticleSystem(
                subsystemTerrain,
                position,
                strength,
                DestructionDebrisScale,
                color,
                GetFaceTextureSlot(4, value),
                GetDefaultTexture(value)
            );
        }
    }
}
