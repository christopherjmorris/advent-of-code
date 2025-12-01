//using ConsoleApp1.Structures;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Diagnostics;
//using System.Linq;
//using System.Runtime.CompilerServices;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1.Day10
//{
//    internal class HoofIt
//    {
//        public static void GetScoreAndRating()
//        {
//            var map = Grid.ParseFromFile(@"Day10\input.txt");

//            var result = FindTotalScoreAndRating(map);
//            Console.WriteLine("Score: {0}", result.score);
//            Console.WriteLine("Rating: {0}", result.rating);
//        }


//        public static (int score, int rating) FindTotalScoreAndRating(Grid map)
//        {
//            Dictionary<int, int[]> trailendsAccessible = new ();
//            string trail = "0123456789";
//            // First off mark all the trail ends as accessible from themselves
//            map.ForEachCell((x, y, elevation) =>
//            {
//                if (elevation.SequenceEqual(trail.AsSpan(9, 1)))
//                {
//                    var index = map.IndexFromCoord(x, y);
//                    trailendsAccessible.Add(index, [index]);
//                }
//            });

//            for (var targetElevation = 8; targetElevation > 0; targetElevation--)
//            {
//                map.ForEachCell((x, y, currentElevation) =>
//                {
//                    if (currentElevation.SequenceEqual(trail.AsSpan(targetElevation, 1)))
//                    {
//                        var accessibleFromHere = map
//                            .SelectManyFromAdjacentsTo(x, y, (neighbourX, neighbourY, neighbourElevation) =>
//                            {
//                                if (neighbourElevation.SequenceEqual(trail.AsSpan(targetElevation + 1, 1))
//                                    && trailendsAccessible.TryGetValue(map.IndexFromCoord(neighbourX, neighbourY),
//                                        out var trailendsAccessibleFromNeighbour))
//                                {
//                                    return trailendsAccessibleFromNeighbour;
//                                }

//                                return Enumerable.Empty<int>();
//                            })
//                            .ToArray();  // Keep all copies of the trail ends, as these will count the distinct routes for the rating, and we can de-dupe them later to get score
//                        if (accessibleFromHere.Length > 0)
//                        {
//                            trailendsAccessible.Add(map.IndexFromCoord(x, y), accessibleFromHere);
//                        }
//                    }
//                });
//            }

//            var runningTotalScore = 0;
//            var runningTotalRating = 0;
//            map.ForEachCell((x, y, elevation) =>
//            {
//                if (elevation.SequenceEqual(trail.AsSpan(0, 1)))
//                {
//                    var reachableTrailends = map
//                        .SelectManyFromAdjacentsTo(x, y, (neighbourX, neighbourY, neighbourElevation) =>
//                        {
//                            if (neighbourElevation.SequenceEqual(trail.AsSpan(1, 1))
//                                && trailendsAccessible.TryGetValue(map.IndexFromCoord(neighbourX, neighbourY),
//                                    out var trailendsAccessibleFromNeighbour))
//                            {
//                                return trailendsAccessibleFromNeighbour;
//                            }

//                            return Enumerable.Empty<int>();
//                        }).ToArray();

//                    runningTotalScore += reachableTrailends
//                        .Distinct()
//                        .Count();
//                    runningTotalRating += reachableTrailends.Length;
//                }
//            });

//            return (runningTotalScore, runningTotalRating);
//        }
//    }
//}
