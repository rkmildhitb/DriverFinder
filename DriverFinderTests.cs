using System;
using System.Collections.Generic;
using System.Text;

namespace DriverFinder
{
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class DriverFinderTests
    {
        private IDriverService _driverService;
        private List<IDriverFinder> _finders;

        [SetUp]
        public void Setup()
        {
            _driverService = new DriverService();
            _finders = new List<IDriverFinder>
        {
            new LinearSearchDriverFinder(_driverService),
            new PriorityQueueDriverFinder(_driverService),
            new SpatialPartitionDriverFinder(_driverService),
            new KDTreeDriverFinder(_driverService)
        };
        }

        [Test]
        public void FindNearestDrivers_WithMultipleDrivers_ReturnsCorrectResults()
        {
            // Arrange - водители расположены по возрастанию расстояния от точки (5,5)
            _driverService.AddOrUpdateDriver(new Driver("d1", 5, 5));     // Расстояние 0
            _driverService.AddOrUpdateDriver(new Driver("d2", 10, 10));   // Расстояние ~7.07
            _driverService.AddOrUpdateDriver(new Driver("d3", 15, 15));   // Расстояние ~14.14
            _driverService.AddOrUpdateDriver(new Driver("d4", 20, 20));
            _driverService.AddOrUpdateDriver(new Driver("d5", 25, 25));

            int targetX = 5, targetY = 5;  // Ищем от точки где находится d1

            foreach (var finder in _finders)
            {
                // Act
                var results = finder.FindNearestDrivers(targetX, targetY, 3);

                // Assert
                Assert.That(results.Count, Is.EqualTo(3));
                Assert.That(results[0].Driver.Id, Is.EqualTo("d1")); // Ближайший
                Assert.That(results[1].Driver.Id, Is.EqualTo("d2")); // Второй
                Assert.That(results[2].Driver.Id, Is.EqualTo("d3")); // Третий
            }
        }

        [Test]
        public void FindNearestDrivers_WithFewerDriversThanRequested_ReturnsAllDrivers()
        {
            _driverService.AddOrUpdateDriver(new Driver("d1", 0, 0));
            _driverService.AddOrUpdateDriver(new Driver("d2", 10, 10));

            foreach (var finder in _finders)
            {
                var results = finder.FindNearestDrivers(0, 0, 5);
                Assert.That(results.Count, Is.EqualTo(2));
            }
        }

        [Test]
        public void FindNearestDrivers_WithNoDrivers_ReturnsEmptyList()
        {
            foreach (var finder in _finders)
            {
                var results = finder.FindNearestDrivers(0, 0, 5);
                Assert.That(results, Is.Empty);
            }
        }

        [Test]
        public void FindNearestDrivers_DistanceCalculation_IsCorrect()
        {
            _driverService.AddOrUpdateDriver(new Driver("d1", 0, 0));
            _driverService.AddOrUpdateDriver(new Driver("d2", 3, 4));

            foreach (var finder in _finders)
            {
                var results = finder.FindNearestDrivers(0, 0, 2);
                Assert.That(results[0].Distance, Is.EqualTo(0));
                Assert.That(results[1].Distance, Is.EqualTo(5));
            }
        }
    }
}
