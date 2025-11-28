using System;
using System.Collections.Generic;
using System.Text;
#nullable enable

namespace DriverFinder
{
    using System.Collections.Generic;
    using System.Linq;

    public class KDTreeDriverFinder : IDriverFinder
    {
        private readonly IDriverService _driverService;
        private KDTreeNode _root;

        public string AlgorithmName => "K-D Tree";

        public KDTreeDriverFinder(IDriverService driverService)
        {
            _driverService = driverService;
            BuildTree();
        }

        private void BuildTree()
        {
            var drivers = _driverService.GetAllDrivers().ToList();
            _root = BuildTreeRecursive(drivers, 0);
        }

        private KDTreeNode BuildTreeRecursive(List<Driver> drivers, int depth)
        {
            if (drivers == null || drivers.Count == 0)
                return null;

            int axis = depth % 2;

            drivers.Sort((a, b) => axis == 0 ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));

            int mid = drivers.Count / 2;
            var node = new KDTreeNode(drivers[mid]);

            node.Left = BuildTreeRecursive(drivers.Take(mid).ToList(), depth + 1);
            node.Right = BuildTreeRecursive(drivers.Skip(mid + 1).ToList(), depth + 1);

            return node;
        }

        public List<DriverSearchResult> FindNearestDrivers(int targetX, int targetY, int count = 5)
        {
            BuildTree();
            var nearest = new List<DriverSearchResult>();
            FindNearestRecursive(_root, targetX, targetY, count, 0, nearest);
            return nearest.OrderBy(r => r.Distance).Take(count).ToList();
        }

        private void FindNearestRecursive(KDTreeNode node, int targetX, int targetY, int count, int depth, List<DriverSearchResult> nearest)
        {
            if (node == null) return;

            double distance = node.Driver.DistanceTo(targetX, targetY);
            nearest.Add(new DriverSearchResult(node.Driver, distance));

            if (nearest.Count > count * 2)
            {
                nearest.Sort((a, b) => a.Distance.CompareTo(b.Distance));
                nearest.RemoveRange(count, nearest.Count - count);
            }

            int axis = depth % 2;
            KDTreeNode nextBranch, otherBranch;

            if ((axis == 0 && targetX < node.Driver.X) || (axis == 1 && targetY < node.Driver.Y))
            {
                nextBranch = node.Left;
                otherBranch = node.Right;
            }
            else
            {
                nextBranch = node.Right;
                otherBranch = node.Left;
            }

            FindNearestRecursive(nextBranch, targetX, targetY, count, depth + 1, nearest);

            double axisDistance = axis == 0 ? Math.Abs(targetX - node.Driver.X) : Math.Abs(targetY - node.Driver.Y);
            if (nearest.Count < count || axisDistance < nearest.Last().Distance)
            {
                FindNearestRecursive(otherBranch, targetX, targetY, count, depth + 1, nearest);
            }
        }

        private class KDTreeNode
        {
            public Driver Driver { get; set; }
            public KDTreeNode? Left { get; set; }
            public KDTreeNode? Right { get; set; }

            public KDTreeNode(Driver driver)
            {
                Driver = driver;
            }
        }
    }
}
