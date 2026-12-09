using System.Collections.Generic;
using Training.Generation.Binary_Space_Partitioning.Interface;
using Training.Generation.Binary_Space_Partitioning.Model;
using Training.Generation.Connection_Generator;
using Training.Generation.Model;
using UnityEngine;
using Zenject;

namespace Training.Generation.Binary_Space_Partitioning
{
    /// <summary>
    /// Генерирует первичные корридоры между листьями с общим родителем в BSP дереве
    /// </summary>
    public class BSPConnectionGenerator: IBSPConnectionGenerator
    {
        [Inject] private IConnectionPointSelector _connectionPointSelector;
        public List<ConnectionRoom> Generate(BSPNode root)
        {
            var connections = new List<ConnectionRoom>();
            GenerateRecursive(root, connections);
            return connections;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="connections"></param>
        /// <returns>Список листьев</returns>
        private List<BSPNode> GenerateRecursive(BSPNode node, List<ConnectionRoom> connections)
        {
            // Leaf содержит одну комнату
            if (node.IsLeaf) return new List<BSPNode> { node };

            var leftLeaves = GenerateRecursive(node.Left, connections);
            var rightLeaves = GenerateRecursive(node.Right, connections);
            
            var connection = FindClosestConnection(leftLeaves, rightLeaves);
            connections.Add(connection);

            leftLeaves.AddRange(rightLeaves);

            return leftLeaves;
        }

        private ConnectionRoom FindClosestConnection(
            List<BSPNode> leftLeaves,
            List<BSPNode> rightLeaves)
        {
            BSPNode closestLeft = null;
            BSPNode closestRight = null;

            ConnectionPoint closestLeftPoint = default;
            ConnectionPoint closestRightPoint = default;

            int closestDistanceSqr = int.MaxValue;

            foreach (var left in leftLeaves)
            {
                foreach (var right in rightLeaves)
                {
                    var points = _connectionPointSelector.FindClosestExternalPoints(left.Room, right.Room);

                    int distanceSqr = (points.First - points.Second).sqrMagnitude;

                    if (distanceSqr >= closestDistanceSqr)
                        continue;

                    closestDistanceSqr = distanceSqr;

                    closestLeft = left;
                    closestRight = right;

                    closestLeftPoint = new ConnectionPoint(points.First);
                    closestRightPoint = new ConnectionPoint(points.Second);
                }
            }

            if (closestLeft == null)
                return default;

            return new ConnectionRoom(closestLeft.Room, closestRight.Room, 
                closestLeftPoint, closestRightPoint);
        }
    }
}