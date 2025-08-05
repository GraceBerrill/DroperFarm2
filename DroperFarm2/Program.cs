using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroperFarm2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SheepPen pen = new SheepPen();

            // Sample sheep added
            pen.Add(new Sheep
            {
                Id = 1,
                Name = "Razdi",
                Gender = Sheep.SheepGender.EWE,
                OverallScore = 87,
                BirthDate = new DateTime(2018, 3, 15),
                BirthWeight = 4,
                WeanWeight = 22
            });

            pen.Add(new Sheep
            {
                Id = 3,
                Name = "Chesti",
                Gender = Sheep.SheepGender.EWE,
                OverallScore = 84,
                BirthDate = new DateTime(2023, 5, 5),
                BirthWeight = 4,
                WeanWeight = 20
            });

            // Display all sheep
            Console.WriteLine("All Sheep in Pen:");
            foreach (var sheep in pen.GetAllSheep())
            {
                Console.WriteLine(sheep.ToString());
            }

            Console.WriteLine("\nSearch for a sheep by ID or Name:");
            string input = Console.ReadLine();

            Sheep foundSheep = null;

            if (int.TryParse(input, out int id))
            {
                foundSheep = pen.FindById(id);
            }
            else
            {
                foundSheep = pen[input];
            }

            if (foundSheep != null)
            {
                Console.WriteLine(foundSheep.GetDetails());
            }
            else
            {
                Console.WriteLine("Sheep not found.");
            }
        }
    }
}
