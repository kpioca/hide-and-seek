using Training.Generation.Model;

namespace Training.Generation.Interface
{
    public interface IMapGenerator
    {
        void GenerateRoom(int width, int height);
        void GenerateMap(MapGenerationSettings settings);
        void Clear();
    }
}