internal class Program
{
    public static Dictionary<char, int> WayPoints = new() { {'r', 0}, { 'o', 1 }, {'y', 2 }, {'g', 3}, {'b', 4 }, { 'v', 5 } };

    public static int CalcDistance(char from, char to)
    { 
        var p1 = WayPoints[from];
        var p2 = WayPoints[to];
        if (p1 < p2) return p2 - p1;
        return p2 - p1 + 6;
    }

    public static char GetNext(char current, int advance)
    { 
        var newPos = (advance + WayPoints[current]) % WayPoints.Count;
        return WayPoints.Keys.ElementAt(newPos);
    }

    private static void Main(string[] args)
    {
        string[] programs = ["obbvb", "roygbv" ,"vbgyor", "vvvvvv", "brrgoooogrovgvrovoobovrrorogbbvbovrvvoobgvobrvorgbvorgbvooorrbbvbboorvrbrbbgoogorvogrgvvobvbovogvrogooobbgoggroorrobrvobvbborbboovobvgvgvobovrrovvgggrorobvrggorgoggrrovobgrborrorggrgvoborrbggvorgvgooobooogbrrgvvvgbovvbgrgobrvvogbrvvoggvgogbogbogvbrvorbvorvoobobvgobvgbvrgorbobrogggrgogovrobbrgrgrgogbgogvovbvboorgbvgbvvbogvrgggvorvoggvbrrrrgbvbgbboobborbovgogvoobgbgrborgooogvvrrbvovobbvgvgvbovovgbrvbggvrogrovvbgbvbgobobbrbrorrbobvbbgorogggoggggovrbbobvvrvvbbrogobgvrvrbrvgvvggoorrbbogbvrrrbbogrggoborgrobvoobbgvbgbgogvvbvbvbvrrvorbrbbbggvgbggggbvobobogrvvbrgrobvvgoggbbvrgbbrogrooobvoogoovbvovbvobovbgoobvogvovborvrvrorgooorbogggoooggogbrvvgovrbbvborovbbvrrbvvgoggrgvoggbrbobgoggorgbgvgggooovooroorobgooggbobogvoooggogorggorgovgovgoboooggbgoggbgogobrggrovgbrovrgvovvvorogoobgovbrvvogbvbrgborooogrbbovgrbborvorgvgbbooogrvgborvbgvvvrrboorggoggrorogbvroggobovvgbgvvbgrvrobovvrggbovvvrobboogovvgbgogvgbbgobbbbgbg"];

        foreach (var program in programs)
        {
            var pos = 'r';      // starting point
            var distance = 0;

            foreach (var instruction in program)
            {
               var d = CalcDistance(pos, instruction);
               distance += d;
               pos = GetNext(pos, d);
            }

            Console.WriteLine($"Distance for program '{program}' is {distance}");
        }
    }
}