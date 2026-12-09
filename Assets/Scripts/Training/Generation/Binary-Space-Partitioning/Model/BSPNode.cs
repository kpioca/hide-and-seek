using Training.Generation.Model;

namespace Training.Generation.Binary_Space_Partitioning.Model
{
    public class BSPNode
    {
        public GridRect Bounds { get; }
        public BSPNode Parent { get; }
        public BSPNode Left { get; private set; }
        public BSPNode Right { get; private set; }
        public Room Room { get; private set; }
        public bool IsLeaf => Left == null && Right == null;
        
        public BSPNode(GridRect bounds, BSPNode parent = null)
        {
            Bounds = bounds;
            Parent = parent;
        }

        public void SetChildren(BSPNode left, BSPNode right)
        {
            Left = left;
            Right = right;
        }
        
        public void SetRoom(Room room)
        {
            Room = room;
        }
    }
}