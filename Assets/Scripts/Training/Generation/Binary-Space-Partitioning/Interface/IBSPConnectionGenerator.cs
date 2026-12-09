using System.Collections.Generic;
using Training.Generation.Binary_Space_Partitioning.Model;
using Training.Generation.Model;

namespace Training.Generation.Binary_Space_Partitioning.Interface
{
    public interface IBSPConnectionGenerator
    {
        List<ConnectionRoom> Generate(BSPNode root);
    }
}