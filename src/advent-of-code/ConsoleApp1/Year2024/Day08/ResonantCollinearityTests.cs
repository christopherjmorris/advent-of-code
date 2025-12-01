using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day08
{
    internal class ResonantCollinearityTests
    {
        private static string[] Example1 = new[]
        {
            "............",
            "........0...",
            ".....0......",
            ".......0....",
            "....0.......",
            "......A.....",
            "............",
            "............",
            "........A...",
            ".........A..",
            "............",
            "............",
        };
        private static string[] Example2 = new[]
        {
            "..........",
            "...#......",
            "..........",
            "....a.....",
            "..........",
            ".....a....",
            "..........",
            "......#...",
            "..........",
            "..........",
        };

        private static string[] Example3 = new[]
        {
            "..........",
            "...#......",
            "#.........",
            "....a.....",
            "........a.",
            ".....a....",
            "..#.......",
            "......#...",
            "..........",
            "..........",
        };

        [Test]
        public static void Example1Has14Antinodes()
        {
            var (width, height, locations) = ResonantCollinearity.ParseInput(Example1);
            Assert.That(ResonantCollinearity.CountUniqueAntinodes(width, height, locations), Is.EqualTo(14));
        }

        [Test]
        public static void Example2Has2Antinodes()
        {
            var (width, height, locations) = ResonantCollinearity.ParseInput(Example2);
            Assert.That(ResonantCollinearity.CountUniqueAntinodes(width, height, locations), Is.EqualTo(2));
        }

        [Test]
        public static void Example3Has4Antinodes()
        {
            var (width, height, locations) = ResonantCollinearity.ParseInput(Example3);
            Assert.That(ResonantCollinearity.CountUniqueAntinodes(width, height, locations), Is.EqualTo(4));
        }

        [TestCase(0,4)]
        [TestCase(4, 0)]
        [TestCase(11, 4)]
        [TestCase(4, 11)]
        public static void LocationOnEdgeOfAreaIsMarkedAsWithin(int x, int y)
        {
            var location = new Location(x, y);
            Assert.That(location.WithinArea(12, 12), Is.True);
        }

        [Test]
        public static void GetPairsGetsAllPairs()
        {
            var locations = new Location[]
            {
                new Location(0, 0),
                new Location(1, 0),
                new Location(2, 0),
                new Location(3, 0)
            };

            var pairs = ResonantCollinearity.GetLocationPairs(locations).ToArray();

            Assert.That(pairs, Is.EquivalentTo(new[]
            {
                (locations[0], locations[1]),
                (locations[0], locations[2]),
                (locations[0], locations[3]),
                (locations[1], locations[2]),
                (locations[1], locations[3]),
                (locations[2], locations[3]),
            }));
        }

        
    }
}
