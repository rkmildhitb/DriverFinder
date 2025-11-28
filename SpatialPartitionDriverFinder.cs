using System;
using System.Collections.Generic;
using System.Text;

namespace DriverFinder
{
    using System.Collections.Generic;
    using System.Linq;

    public class SpatialPartitionDriverFinder : IDriverFinder
    {
        private readonly IDriverService _driverService;
        private readonly int _gridSize;
        private Dictionary<(int, int), List<Driver>> _grid;

        public string AlgorithmName => "Spatial Partitioning";

        public SpatialPartitionDriverFinder(IDriverService driverService, int gridSize = 50)
        {
            _driverService = driverService;
            _gridSize = gridSize;
            _grid = new Dictionary<(int, int), List<Driver>>();
            BuildGrid();
        }

        private void BuildGrid()
        {
            _grid.Clear();
            foreach (var driver in _driverService.GetAllDrivers())
            {
                var gridKey = (driver.X / _gridSize, driver.Y / _gridSize);
                if (!_grid.ContainsKey(gridKey))
                {
                    _grid[gridKey] = new List<Driver>();
                }
                _grid[gridKey].Add(driver);
            }
        }

        public List<DriverSearchResult> FindNearestDrivers(int targetX, int targetY, int count = 5)
        {
            BuildGrid();

            var targetGridKey = (targetX / _gridSize, targetY / _gridSize);
            var candidates = new List<Driver>();

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    var searchKey = (targetGridKey.Item1 + dx, targetGridKey.Item2 + dy);
                    if (_grid.ContainsKey(searchKey))
                    {
                        candidates.AddRange(_grid[searchKey]);
                    }
                }
            }

            if (candidates.Count < count)
            {
                candidates = _driverService.GetAllDrivers().ToList();
            }

            return candidates
                .Select(d => new DriverSearchResult(d, d.DistanceTo(targetX, targetY)))
                .OrderBy(r => r.Distance)
                .Take(count)
                .ToList();
        }
    }
}
