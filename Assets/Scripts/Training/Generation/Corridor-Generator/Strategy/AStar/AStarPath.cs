using System.Collections.Generic;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Corridor_Generator.Strategy.AStar
{
    public class AStarPath: IAStar
    {
        private sealed class Node
        {
            public Vector2Int Position { get; }
            public Node Parent { get; }

            /// <summary>
            /// Стоимость пути от старта до текущей клетки
            /// </summary>
            public int G { get; }
            
            /// <summary>
            /// Предполагаемая стоимость пути от текущей клетки до цели
            /// </summary>
            public int H { get; }

            /// <summary>
            /// Общая оценка перспективности клетки
            /// </summary>
            public int F => G + H;
            
            public Node(Vector2Int position, Node parent, int g, int h)
            {
                Position = position;
                Parent = parent;
                G = g;
                H = h;
            }
        }

        public IReadOnlyList<Vector2Int> Find(Vector2Int start, Vector2Int end, 
            GridRect gridRect, IGridPathValidator validator, AStarSettings settings)
        {
            //Точки открытые для рассмотрения
            var open = new List<Node>();
            //Уже рассмотренные точки
            var closed = new HashSet<Vector2Int>();

            var bestG = new Dictionary<Vector2Int, int>();
            var nodes = new Dictionary<Vector2Int, Node>();
            
            var startNode = new Node(start, null, 0, Heuristic(start, end));
            
            open.Add(startNode);
            bestG[start] = 0;
            nodes[start] = startNode;

            while (open.Count > 0)
            {
                var current = GetBestNode(open);

                open.Remove(current);
                closed.Add(current.Position);

                if (current.Position == end)
                    return ReconstructPath(current);

                foreach (var direction in GetDirections())
                {
                    var nextPosition = current.Position + direction;
                    
                    if(nextPosition.x >= gridRect.MaxX + settings.SearchAreaIncrease ||
                       nextPosition.y >= gridRect.MaxY + settings.SearchAreaIncrease ||
                       nextPosition.x < gridRect.X - settings.SearchAreaIncrease ||
                       nextPosition.y < gridRect.Y - settings.SearchAreaIncrease)
                        continue;
                    
                    if(closed.Contains(nextPosition))
                        continue;
                    
                    if(nextPosition != end &&
                       !validator.CanEnter(nextPosition))
                        continue;

                    int newG = current.G + 1;
                    
                    if (direction != Vector2Int.zero &&
                        current.Parent != null &&
                        current.Position - current.Parent.Position != direction)
                        newG += settings.TurnPenalty;
                    
                    // Если в новую позицию уже есть более лучший путь, пропускаем
                    if(bestG.TryGetValue(nextPosition, out int oldG) &&
                       newG >= oldG)
                        continue;
                    
                    var node = new Node(nextPosition, current, newG, Heuristic(nextPosition, end));
                    
                    bestG[nextPosition] = newG;
                    nodes[nextPosition] = node;

                    open.Add(node);
                }
            }

            return null;
        }

        private Node GetBestNode(List<Node> open)
        {
            Node best = open[0];

            for (int i = 1; i < open.Count; i++)
            {
                var candidate = open[i];

                if (candidate.F < best.F)
                {
                    best = candidate;
                    continue;
                }
                
                if(candidate.F == best.F && candidate.H < best.H)
                    best = candidate;
            }
            return best;
        }
        
        private int Heuristic(Vector2Int a, Vector2Int b) => 
            Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

        private IEnumerable<Vector2Int> GetDirections()
        {
            yield return Vector2Int.right;
            yield return Vector2Int.left;
            yield return Vector2Int.up;
            yield return Vector2Int.down;
        }

        private IReadOnlyList<Vector2Int> ReconstructPath(Node node)
        {
            var result = new List<Vector2Int>();

            while (node != null)
            {
                result.Add(node.Position);
                node = node.Parent;
            }

            result.Reverse();
            return result;
        }
    }
}