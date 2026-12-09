using System;
using Training.Generation.Binary_Space_Partitioning.Interface;
using Training.Generation.Binary_Space_Partitioning.Model;
using Training.Generation.Model;
using Random = UnityEngine.Random;

namespace Training.Generation.Binary_Space_Partitioning
{
    public class BSPGenerator: IBSPGenerator
    {
        private enum SplitDirection
        {
            None,
            Vertical,
            Horizontal
        }
        
        private int _minPartitionSize;
        private int _maxDepth;

        public void Initialize(int minPartitionSize, int maxDepth)
        {
            _minPartitionSize = minPartitionSize;
            _maxDepth = maxDepth;
        }

        public BSPNode Generate(int width, int height, int seed = 0)
        {
            if(seed != 0)
                Random.InitState(seed);
            
            var root = new BSPNode(new GridRect(0, 0, width, height));
            SplitNode(root, 0);
            return root;
        }

        private void SplitNode(BSPNode node, int depth)
        {
            if(depth >= _maxDepth)
                return;
            
            if(!TrySplit(node, out var left, out var right ))
                return;

            node.SetChildren(left, right);
            SplitNode(left, depth + 1);
            SplitNode(right, depth + 1);
        }

        private bool TrySplit(BSPNode node, out BSPNode left, out BSPNode right)
        {
            left = null;
            right = null;

            GridRect bounds = node.Bounds;

            bool canSplitVertically = bounds.Width >= _minPartitionSize * 2;
            bool canSplitHorizontally = bounds.Height >= _minPartitionSize * 2;
            if (!canSplitVertically && !canSplitHorizontally)
                return false;

            SplitDirection splitDirection = SplitDirection.None;
            if (canSplitVertically && canSplitHorizontally)
                splitDirection = ChooseSplitDirection(bounds);
            else if (canSplitVertically)
                splitDirection = SplitDirection.Vertical;
            else splitDirection = SplitDirection.Horizontal;
            
            (left, right) = SplitByDirection(node, splitDirection);
            return true;
        }
        
        private SplitDirection ChooseSplitDirection(GridRect bounds)
        {
            float ratio = (float)bounds.Width / bounds.Height;
            if (ratio > 1.25f)
                return SplitDirection.Vertical;
            if (ratio < 0.8f)
                return SplitDirection.Horizontal;
            
            return Random.value < 0.5 ? SplitDirection.Vertical :  SplitDirection.Horizontal;
        }

        private (BSPNode left, BSPNode right) SplitByDirection(BSPNode node, SplitDirection direction)
        {
            GridRect bounds = node.Bounds;
            if (direction == SplitDirection.Vertical)
            {
                int splitX = Random.Range(_minPartitionSize, bounds.Width - _minPartitionSize);

                var left = new GridRect(bounds.X, bounds.Y, splitX, bounds.Height);
                var right = new GridRect(bounds.X + splitX, bounds.Y, bounds.Width - splitX, bounds.Height);

                return (new BSPNode(left, node), new BSPNode(right, node));
            }
            if(direction == SplitDirection.Horizontal)
            {
                int splitY = Random.Range(_minPartitionSize, bounds.Height - _minPartitionSize);
                
                var bottom = new GridRect(bounds.X, bounds.Y, bounds.Width, splitY);
                var top = new GridRect(bounds.X, bounds.Y + splitY, bounds.Width, bounds.Height - splitY);
                
                return (new BSPNode(bottom, node), new BSPNode(top, node));
            }

            return (null, null);
        }
    }
}