using Training.Generation.Binary_Space_Partitioning.Model;

namespace Training.Generation.Binary_Space_Partitioning.Interface
{
    public interface IBSPGenerator
    {
        void Initialize(int minPartitionSize, int maxDepth);
        BSPNode Generate(int width, int height, int seed = 0);
    }
}