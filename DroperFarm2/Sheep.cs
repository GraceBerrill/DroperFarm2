using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroperFarm2
{
    internal class Sheep
    {
        public enum SheepGender { EWE, RAM };

        public int Id { get; set; }
        public string Name { get; set; }
        public SheepGender Gender { get; set; }
        public int OverallScore { get; set; }
        public DateTime BirthDate { get; set; }
        public int BirthWeight { get; set; }
        public int WeanWeight { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Score: {OverallScore}";
        }

        public string GetDetails()
        {
            return $@"
                ID: {Id}
                Name: {Name}
                Gender: {Gender}
                Overall Score: {OverallScore}
                Birth Date: {BirthDate.ToShortDateString()}
                Birth Weight: {BirthWeight} kg
                Wean Weight: {WeanWeight} kg
                ";
        }
    }

}
}
