#include <iostream>
const std::string waypoints = "roygbv";

static int CalcDistance(char const from, char const to)
{
    auto p1 = waypoints.find(from);
    auto p2 = waypoints.find(to);
    if (p1 < p2) return p2 - p1;
    return p2 - p1 + waypoints.size();
}

static char GetNext(char const current, int const advance)
{
    auto newPos = (advance + waypoints.find(current)) % waypoints.size();
    return waypoints[newPos];
}

int main() 
{
    std::string const programs[] = {"obbvb", "roygbv" ,"vbgyor", "vvvvvv", "brrgoooogrovgvrovoobovrrorogbbvbovrvvoobgvobrvorgbvorgbvooorrbbvbboorvrbrbbgoogorvogrgvvobvbovogvrogooobbgoggroorrobrvobvbborbboovobvgvgvobovrrovvgggrorobvrggorgoggrrovobgrborrorggrgvoborrbggvorgvgooobooogbrrgvvvgbovvbgrgobrvvogbrvvoggvgogbogbogvbrvorbvorvoobobvgobvgbvrgorbobrogggrgogovrobbrgrgrgogbgogvovbvboorgbvgbvvbogvrgggvorvoggvbrrrrgbvbgbboobborbovgogvoobgbgrborgooogvvrrbvovobbvgvgvbovovgbrvbggvrogrovvbgbvbgobobbrbrorrbobvbbgorogggoggggovrbbobvvrvvbbrogobgvrvrbrvgvvggoorrbbogbvrrrbbogrggoborgrobvoobbgvbgbgogvvbvbvbvrrvorbrbbbggvgbggggbvobobogrvvbrgrobvvgoggbbvrgbbrogrooobvoogoovbvovbvobovbgoobvogvovborvrvrorgooorbogggoooggogbrvvgovrbbvborovbbvrrbvvgoggrgvoggbrbobgoggorgbgvgggooovooroorobgooggbobogvoooggogorggorgovgovgoboooggbgoggbgogobrggrovgbrovrgvovvvorogoobgovbrvvogbvbrgborooogrbbovgrbborvorgvgbbooogrvgborvbgvvvrrboorggoggrorogbvroggobovvgbgvvbgrvrobovvrggbovvvrobboogovvgbgogvgbbgobbbbgbg"};

    for (auto const &program : programs)
    {
        // starting position
        auto pos = 'r';
        auto distance = 0;

        for (auto const instruction : program)
        {
            auto d = CalcDistance(pos, instruction);
            distance += d;
            pos = GetNext(pos, d);
        }

        std::cout << "Distance for program '" << program << "' is " << distance << std::endl;
    }
}